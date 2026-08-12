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
public class frmCustPointsEarnedRedeemdRpt : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("OptDetailed")]
	private RadioButton _OptDetailed;

	[AccessedThroughProperty("OptSummary")]
	private RadioButton _OptSummary;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("UiCtrlCustomerCode1")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode1;

	[AccessedThroughProperty("btnGenerateReportNew")]
	private Button _btnGenerateReportNew;

	private NameValueCollection mobjControlList;

	private DataTable ObjDtRpt;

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

	internal virtual RadioButton OptDetailed
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptDetailed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptDetailed = value;
		}
	}

	internal virtual RadioButton OptSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptSummary = value;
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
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
			_UiCtrlReportTemplate1 = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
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

	internal virtual Button btnGenerateReportNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReportNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnGenerateReportNew != null)
			{
				_btnGenerateReportNew.Click -= value2;
			}
			_btnGenerateReportNew = value;
			if (_btnGenerateReportNew != null)
			{
				_btnGenerateReportNew.Click += value2;
			}
		}
	}

	public frmCustPointsEarnedRedeemdRpt()
	{
		base.Load += frmCustPointsEarnedRedeemdRpt_Load;
		base.KeyDown += frmCustPointsEarnedRedeemdRpt_KeyDown;
		__ENCAddToList(this);
		ObjDtRpt = new DataTable();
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
		this.btnExit = new System.Windows.Forms.Button();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.OptDetailed = new System.Windows.Forms.RadioButton();
		this.OptSummary = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.Label6 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlCustomerCode1 = new Candela.uiCtrlCustomerCode();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.btnGenerateReportNew = new System.Windows.Forms.Button();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 497);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnGenerateReportNew);
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1009, 491);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox5.Controls.Add(this.OptDetailed);
		this.GroupBox5.Controls.Add(this.OptSummary);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(6, 147);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(316, 57);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 15;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Report View";
		this.OptDetailed.AutoSize = true;
		System.Windows.Forms.RadioButton optDetailed = this.OptDetailed;
		location = new System.Drawing.Point(130, 24);
		optDetailed.Location = location;
		this.OptDetailed.Name = "OptDetailed";
		System.Windows.Forms.RadioButton optDetailed2 = this.OptDetailed;
		size = new System.Drawing.Size(64, 17);
		optDetailed2.Size = size;
		this.OptDetailed.TabIndex = 11;
		this.OptDetailed.Text = "&Detailed";
		this.OptDetailed.UseVisualStyleBackColor = true;
		this.OptSummary.AutoSize = true;
		this.OptSummary.Checked = true;
		System.Windows.Forms.RadioButton optSummary = this.OptSummary;
		location = new System.Drawing.Point(42, 24);
		optSummary.Location = location;
		this.OptSummary.Name = "OptSummary";
		System.Windows.Forms.RadioButton optSummary2 = this.OptSummary;
		size = new System.Drawing.Size(68, 17);
		optSummary2.Size = size;
		this.OptSummary.TabIndex = 10;
		this.OptSummary.TabStop = true;
		this.OptSummary.Text = "&Summary";
		this.OptSummary.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.UiCtrlCustomerCode1);
		this.GroupBox3.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 32);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(316, 57);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 13;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Select Customer";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(6, 24);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(51, 13);
		label2.Size = size;
		this.Label3.TabIndex = 12;
		this.Label3.Text = "Customer";
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.dtpTo);
		this.GroupBox2.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(6, 90);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(316, 57);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Date Range";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(171, 26);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(10, 13);
		label4.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "-";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(6, 25);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Date";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(187, 22);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 10;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(71, 22);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 8;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 446);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 18;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 30);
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
		size = new System.Drawing.Size(1028, 523);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 17;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(4, 2);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(699, 24);
		label8.Size = size;
		this.Label6.TabIndex = 14;
		this.Label6.Text = "Customer Points Earned / Redeemed Report";
		this.Panel2.Controls.Add(this.Label6);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1026, 27);
		panel5.Size = size;
		this.Panel2.TabIndex = 20;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(334, 25);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 274);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 17;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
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
		location = new System.Drawing.Point(69, 22);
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
		size = new System.Drawing.Size(178, 20);
		uiCtrlCustomerCode5.Size = size;
		this.UiCtrlCustomerCode1.TabIndex = 19;
		this.UiCtrlCustomerCode1.Tag = "IsRequired";
		this.UiCtrlCustomerCode1.ValidateByIds = false;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpTo;
		this.UiCtrlReportTemplate1.Form = null;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(785, 31);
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
		size = new System.Drawing.Size(237, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFrom;
		this.UiCtrlReportTemplate1.TabIndex = 19;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		System.Windows.Forms.Button button23 = this.btnGenerateReportNew;
		location = new System.Drawing.Point(534, 446);
		button23.Location = location;
		this.btnGenerateReportNew.Name = "btnGenerateReportNew";
		System.Windows.Forms.Button button24 = this.btnGenerateReportNew;
		size = new System.Drawing.Size(233, 39);
		button24.Size = size;
		this.btnGenerateReportNew.TabIndex = 18;
		this.btnGenerateReportNew.Text = "Generate New Report >>>>>>";
		this.btnGenerateReportNew.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustPointsEarnedRedeemdRpt";
		this.Text = "Customer Points Earned / Redeemed Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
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
			DataTable dataTable = new DataTable();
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
		try
		{
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			string text = "";
			string text2 = string.Empty;
			string text3 = string.Empty;
			string customerName = UiCtrlCustomerCode1.CustomerName;
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length > 0)
			{
				text3 = " and dbo.tblMemberInfo.member_id in (" + Conversions.ToString(UiCtrlCustomerCode1.CustomerID) + ") and dbo.tblMemberInfo.Shop_id in (" + Conversions.ToString(UiCtrlCustomerCode1.SelectedCustomerShopID) + ")  ";
			}
			if (lstShopInfo.ListItem.SelectedIndex >= 0)
			{
				text = "AND dbo.tblMemberPointsEarnings.shop_id in (" + lstShopInfo.SelectedIDs + ")";
				text2 = "AND dbo.tblMemberPointsRedeemed.shop_id in (" + lstShopInfo.SelectedIDs + ")";
			}
			if (OptDetailed.Checked)
			{
				empty = "SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, ISNULL(tblMemberPointsEarnings.earned_points, 0) AS earned_points,  tblMemberPointsEarnings.earned_points_value,  0 AS Redeemed_points, 0 as Redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance,0 AS Opening_value,  isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblSales INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id INNER JOIN  tblMemberPointsEarnings ON tblSales.sale_id = tblMemberPointsEarnings.sale_id AND   tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id And tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id And  tblSales.shop_id = tblMemberPointsEarnings.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + " " + text + " ) union all SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value, 0 AS redeemed_points,     0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, tblMemberPointsEarnings.earned_points AS Opening_balance,ISNULL(tblMemberPointsEarnings.earned_points, 0)*isnull(tbldefgroupPolicy.one_point_equal,0) AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND  tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN    tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (tblMemberPointsEarnings.sale_id = 0) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + "  )";
				empty = empty + " union all SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, tblMemberPointsEarnings.earned_points AS earned_points, ISNULL(tblMemberPointsEarnings.earned_points, 0)*isnull(tbldefgroupPolicy.one_point_equal,0)  AS earned_points_value, 0 AS redeemed_points,     0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance,0 AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND  tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN    tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (tblMemberPointsEarnings.sale_id = -1 or (tblMemberPointsEarnings.shop_id = -1 and tblMemberPointsEarnings.sale_id>0) ) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + "  )";
				empty += " union all SELECT     tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value,  tblMemberPointsRedeemed.Redeemed_points, tblMemberPointsRedeemed.Redeemed_points_value,  tblMemberPointsRedeemed.Redeemed_DateTime AS earning_DateTime, 0 AS Opening_balance,0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price  FROM         tblMemberPointsRedeemed INNER JOIN  tblMemberInfo ON tblMemberInfo.member_id = tblMemberPointsRedeemed.member_id AND  tblMemberInfo.shop_id = tblMemberPointsRedeemed.Member_Shop_Id  INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id where 1=1 ";
				if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
				{
					empty += text3;
				}
				empty = empty + " AND (CONVERT(varchar(10),  tblmemberPOintsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "') " + text3 + " " + text2 + " ";
			}
			else
			{
				empty = " select member_id,member_name,sum(earned_points) as earned_points,sum(earned_points_value) as earned_points_value,sum(Redeemed_points) as redeemed_points,sum(Redeemed_points_value) as redeemed_points_value,sum(Opening_Balance) as Opening_balance, sum(Opening_value) as Opening_value,isnull(One_point_Price,0) as One_point_price from (SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, ISNULL(tblMemberPointsEarnings.earned_points, 0) AS earned_points,  tblMemberPointsEarnings.earned_points_value,";
				empty += " 0 AS Redeemed_points, 0 as Redeemed_points_value,";
				empty = empty + "tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance,0 AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblSales INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id INNER JOIN  tblMemberPointsEarnings ON tblSales.sale_id = tblMemberPointsEarnings.sale_id AND   tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id And tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id And  tblSales.shop_id = tblMemberPointsEarnings.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id    WHERE     (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + " " + text + " ) union all SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value, 0 AS redeemed_points,  0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, tblMemberPointsEarnings.earned_points AS Opening_balance,ISNULL(tblMemberPointsEarnings.earned_points, 0)*isnull(tbldefgroupPolicy.one_point_equal,0) AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblMemberInfo INNER JOIN tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (tblMemberPointsEarnings.sale_id = 0) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + "  )  union all SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, tblMemberPointsEarnings.earned_points AS earned_points, ISNULL(tblMemberPointsEarnings.earned_points, 0)*isnull(tbldefgroupPolicy.one_point_equal,0)  AS earned_points_value, 0 AS redeemed_points,     0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance,0 AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND  tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN    tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (tblMemberPointsEarnings.sale_id = -1 or (tblMemberPointsEarnings.shop_id = -1 and tblMemberPointsEarnings.sale_id>0)) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + "  ) ";
				empty += " union all SELECT     tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value,  tblMemberPointsRedeemed.Redeemed_points, tblMemberPointsRedeemed.Redeemed_points_value,  tblMemberPointsRedeemed.Redeemed_DateTime AS earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value,ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price  FROM         tblMemberPointsRedeemed INNER JOIN  tblMemberInfo ON tblMemberInfo.member_id = tblMemberPointsRedeemed.member_id AND  tblMemberInfo.shop_id = tblMemberPointsRedeemed.Member_Shop_Id  INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id where 1=1 ";
				if (Operators.CompareString(text3, string.Empty, TextCompare: false) != 0)
				{
					empty += text3;
				}
				empty = empty + " AND (CONVERT(varchar(10),  tblmemberPOintsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "') " + text3 + " " + text2 + " ";
				empty += " ) as a  group by member_id,member_name,One_point_Price ";
			}
			DALReports dALReports2 = new DALReports();
			string strSql = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwCustomerPointsDetailed]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwCustomerPointsDetailed]";
			dALReports2.ExecuteQuery(strSql);
			string strSql2 = "CREATE VIEW vwCustomerPointsDetailed AS " + empty;
			dALReports2.ExecuteQuery(strSql2);
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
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

	public void GetAllRecordsNew()
	{
		try
		{
			DAL.DALReports dALReports = new DAL.DALReports();
			string empty = string.Empty;
			string text = "";
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			if (UiCtrlCustomerCode1.txtCustomerCode.Text.Length > 0)
			{
				text3 = " and dbo.tblMemberInfo.member_id in (" + Conversions.ToString(UiCtrlCustomerCode1.CustomerID) + ") and dbo.tblMemberInfo.Shop_id in (" + Conversions.ToString(UiCtrlCustomerCode1.SelectedCustomerShopID) + ")  ";
				text4 = "where Member_Id in (" + Conversions.ToString(UiCtrlCustomerCode1.CustomerID) + ") and member_name like '" + UiCtrlCustomerCode1.CustomerName + "'";
			}
			if (lstShopInfo.ListItem.SelectedIndex >= 0)
			{
				text = "AND dbo.tblMemberPointsEarnings.shop_id in (" + lstShopInfo.SelectedIDs + ")";
				text2 = ((!OptDetailed.Checked) ? ("AND dbo.tblMemberPointsRedeemed.shop_id in (0, " + lstShopInfo.SelectedIDs + ")") : ("AND dbo.tblMemberPointsRedeemed.shop_id in (" + lstShopInfo.SelectedIDs + ")"));
			}
			if (OptDetailed.Checked)
			{
				empty = " SELECT        tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, ISNULL(tblMemberPointsEarnings.earned_points, 0) AS earned_points, ISNULL(tblMemberPointsEarnings.earned_points, 0)   * ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS earned_points_value, ISNULL(tblMemberPointsRedeemed.Redeemed_points, 0) AS Redeemed_points, ISNULL(tblMemberPointsRedeemed.Redeemed_points, 0)  * ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS Redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0)  AS One_point_price, 'Loyalty' as Points_Type, Case when isnull(tblMemberPointsEarnings.earned_points,0) <> 0 And isnull(tblMemberPointsRedeemed.Redeemed_points,0) <> 0  then 'Earned/Redeemed' else 'Earned' end as Points_Status  FROM            tblSales INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id INNER JOIN  tblMemberPointsEarnings ON tblSales.sale_id = tblMemberPointsEarnings.sale_id AND tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND   tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id AND tblSales.shop_id = tblMemberPointsEarnings.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id LEFT OUTER JOIN  tblMemberPointsRedeemed ON tblSales.sale_id = tblMemberPointsRedeemed.sale_id AND tblMemberInfo.member_id = tblMemberPointsRedeemed.member_id AND tblmemberinfo.shop_id = tblMemberPointsRedeemed.member_shop_id  WHERE        (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  " + text3 + " " + text + "  Union  SELECT        tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value, 0 AS redeemed_points, 0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime,   tblMemberPointsEarnings.earned_points AS Opening_balance, ISNULL(tblMemberPointsEarnings.earned_points, 0) * ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS Opening_value,  ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price, 'Loyalty' as Points_type, 'Opening' as Points_Status  FROM            tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE        (tblMemberPointsEarnings.sale_id = 0 and isnull(tblMemberPointsEarnings.Points_Type,0) <> 3) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  " + text3 + " " + text + "  Union   SELECT        tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, tblMemberPointsEarnings.earned_points AS earned_points,ISNULL(tblMemberPointsEarnings.earned_points, 0) * ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS earned_points_value, 0 AS redeemed_points, 0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime,   0 AS Opening_balance, 0 AS Opening_value,  ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price,case when Isnull(tblmemberpointsearnings.points_type, 0) = 3 then  'Birthday' else 'Loyalty' end AS Points_type, 'Earned' as Points_Status  FROM            tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE        tblmemberpointsearnings.sale_id = 0 and tblmemberpointsearnings.shop_id = 0  AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  " + text3 + "   Union  SELECT       tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name,0 as earned_points,0 as earned_points_value, tblMemberPointsRedeemed.Redeemed_points, tblMemberPointsRedeemed.Redeemed_points_value,  tblMemberPointsRedeemed.Redeemed_DateTime as earning_DateTime, 0 as Opening_balnce, 0 as Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_Point_price,  case when Isnull(tblmemberpointsredeemed.points_type, 0) = 3 then  'Birthday' else 'Loyalty' end AS Points_type, Case when isnull(tblMemberPointsRedeemed.comments,'') = 'Expired' then tblmemberpointsredeemed.Comments else 'Redeemed' end as Points_Status  from tblMemberPointsRedeemed inner join tblmemberinfo on tblMemberPointsRedeemed.member_id = tblMemberInfo.member_id and tblMemberPointsRedeemed.Member_Shop_Id = tblMemberInfo.shop_id  inner join tbldefMemberTypes on tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id left outer join  tblDefGroupPolicy on tblDefGroupPolicy.member_type_id = tblMemberInfo.member_type_id  where tblMemberPointsRedeemed.sale_id=0 and tblmemberpointsredeemed.shop_id = 0  " + text3 + "   and tblMemberPointsRedeemed.Redeemed_points <> 0 AND (CONVERT(varchar(10), tblMemberPointsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  UNION  Select EarningTable.Member_Id, EarningTable.member_name, 0 as earned_points, 0 as earned_points_value, 0 as redeemed_points, 0 as redeemed_points_value, Getdate() AS earning_DateTime,  isnull(EarningTable.earned_points,0) - isnull(RedeemptionTable.redeemed_points,0) as Opening_balance, isnull(EarningTable.earned_points_value,0) - isnull(RedeemptionTable.Redeemed_points_value,0) as Opening_value ,  ISNULL(EarningTable.One_point_price, 0) AS One_point_price, 'Opening' AS Points_type, 'Earned' AS Points_Status  from ( SELECT        tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, Isnull(sum(tblmemberpointsearnings.earned_points), 0) AS earned_points, ISNULL(Sum(tblMemberPointsEarnings.earned_points), 0)   * ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS earned_points_value, 0 AS Redeemed_points, 0 AS Redeemed_points_value, Getdate() as earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0)  AS One_point_price, 'Loyalty' AS Points_Type, 'Earned' AS Points_Status  FROM   tblmemberpointsearnings INNER JOIN tblmemberinfo  ON tblmemberpointsearnings.member_id = tblmemberinfo.member_id and tblmemberpointsearnings.Member_Shop_Id = tblmemberinfo.shop_id   inner Join tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id   LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE        (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) < '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "') " + text3 + "  group by tblmemberpointsearnings.member_id, tblmemberinfo.member_name,tbldefgrouppolicy.one_point_equal) as EarningTable  left outer join (  SELECT        tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value,isnull(sum( tblmemberpointsredeemed.redeemed_points),0) as redeemed_points, isnull(sum(  tblmemberpointsredeemed.redeemed_points_value),0) as redeemed_points_value,   Getdate() AS earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price, 'Loyalty' AS Points_type,    'Redeemed'  AS Points_Status  FROM             tblmemberpointsredeemed INNER JOIN tblmemberinfo ON tblmemberinfo.member_id = tblmemberpointsredeemed.member_id AND tblmemberinfo.shop_id =  tblmemberpointsredeemed.member_shop_id INNER JOIN tbldefmembertypes ON tblmemberinfo.member_type_id = tbldefmembertypes.member_type_id  LEFT OUTER JOIN tbldefgrouppolicy ON tbldefmembertypes.member_type_id = tbldefgrouppolicy.member_type_id  WHERE        (1 = 1) AND (CONVERT(varchar(10), tblMemberPointsRedeemed.Redeemed_DateTime, 111) < '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "') " + text3 + "  group by tblmemberpointsredeemed.member_id,tblmemberinfo.member_name,tbldefgrouppolicy.one_point_equal) as RedeemptionTable  on EarningTable.member_id = RedeemptionTable.member_id  Union  SELECT        tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, tblMemberPointsEarnings.earned_points, ISNULL(tblMemberPointsEarnings.earned_points, 0) * ISNULL(tblDefGroupPolicy.One_point_equal, 0)   AS earned_points_value, 0 AS redeemed_points, 0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0)  AS One_point_price, 'Loyalty' as Points_type, 'Adjustment' as Points_Status  FROM            tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE        (tblMemberPointsEarnings.sale_id = - 1) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  " + text3 + "  OR  (tblMemberPointsEarnings.sale_id > 0) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  " + text3 + "  AND (tblMemberPointsEarnings.shop_id = - 1)  UNION  SELECT        tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value, tblMemberPointsRedeemed.Redeemed_points, tblMemberPointsRedeemed.Redeemed_points_value,  tblMemberPointsRedeemed.Redeemed_DateTime AS earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price,  'Loyalty' as Points_type, Case when isnull(tblMemberPointsRedeemed.Comments,'') = 'Expired' then tblMemberPointsRedeemed.Comments else 'Redeemed' end as Points_Status  FROM            tblMemberPointsRedeemed INNER JOIN  tblMemberInfo ON tblMemberInfo.member_id = tblMemberPointsRedeemed.member_id AND tblMemberInfo.shop_id = tblMemberPointsRedeemed.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN   tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE    (CONVERT(varchar(10), tblMemberPointsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "') AND (tblMemberPointsRedeemed.sale_id NOT IN      (SELECT        tblMemberPointsEarnings.sale_id FROM tblMemberPointsEarnings INNER JOIN  tblMemberInfo ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id   WHERE        (1 = 1)  " + text3 + " " + text + "  AND (CONVERT(varchar(10), tblMemberPointsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  " + text3 + " " + text + " " + text2 + " ))  " + text2 + " " + text3 + "  Union  SELECT        tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value, tblMemberPointsRedeemed.Redeemed_points, tblMemberPointsRedeemed.Redeemed_points_value,   tblMemberPointsRedeemed.Redeemed_DateTime AS earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value, ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price, 'Loyalty' AS Points_type,  CASE WHEN isnull(tblMemberPointsRedeemed.Comments, '') = 'Expired' THEN tblMemberPointsRedeemed.Comments ELSE 'Redeemed' END AS Points_Status  FROM            tblMemberPointsRedeemed INNER JOIN tblMemberInfo ON tblMemberInfo.member_id = tblMemberPointsRedeemed.member_id AND tblMemberInfo.shop_id = tblMemberPointsRedeemed.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE        (1 = 1)  AND (CONVERT(varchar(10), tblMemberPointsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "')  And (tblMemberPointsRedeemed.sale_id= 0 And isnull(Points_Type,0) <> 3 " + text3 + " )";
			}
			else
			{
				empty = " select member_id,member_name,sum(earned_points) as earned_points,sum(earned_points_value) as earned_points_value,sum(Redeemed_points) as redeemed_points,sum(Redeemed_points_value) as redeemed_points_value,sum(Opening_Balance) as Opening_balance, sum(Opening_value) as Opening_value,isnull(One_point_Price,0) as One_point_price from (SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, ISNULL(tblMemberPointsEarnings.earned_points, 0) AS earned_points,  tblMemberPointsEarnings.earned_points_value, 0  AS Redeemed_points, 0 AS Redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance,0 AS Opening_value,   isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblSales INNER JOIN  tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id INNER JOIN  tblMemberPointsEarnings ON tblSales.sale_id = tblMemberPointsEarnings.sale_id AND   tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id And tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id And  tblSales.shop_id = tblMemberPointsEarnings.shop_id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id    WHERE     (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + " " + text + " ) union All SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value, 0 AS redeemed_points,  0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, tblMemberPointsEarnings.earned_points AS Opening_balance,ISNULL(tblMemberPointsEarnings.earned_points, 0)*isnull(tbldefgroupPolicy.one_point_equal,0) AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblMemberInfo INNER JOIN tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (tblMemberPointsEarnings.sale_id = 0) AND (tblMemberPointsEarnings.earned_points <> 0 ) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + "  )  union All SELECT     tblMemberPointsEarnings.Member_Id, tblMemberInfo.member_name, tblMemberPointsEarnings.earned_points AS earned_points, ISNULL(tblMemberPointsEarnings.earned_points, 0)*isnull(tbldefgroupPolicy.one_point_equal,0)  AS earned_points_value, 0 AS redeemed_points,     0 AS redeemed_points_value, tblMemberPointsEarnings.earning_DateTime, 0 AS Opening_balance,0 AS Opening_value, isnull(tblDefGroupPolicy.One_point_equal,0) as One_point_price  FROM         tblMemberInfo INNER JOIN  tblMemberPointsEarnings ON tblMemberInfo.member_id = tblMemberPointsEarnings.Member_Id AND  tblMemberInfo.shop_id = tblMemberPointsEarnings.Member_Shop_Id INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN    tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id  WHERE     (tblMemberPointsEarnings.sale_id = -1 or (tblMemberPointsEarnings.shop_id = -1 and tblMemberPointsEarnings.sale_id>0)) AND (tblMemberPointsEarnings.earned_points <> 0) AND (CONVERT(varchar(10), tblMemberPointsEarnings.earning_DateTime, 111) between '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' and '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "' " + text3 + "  ) ";
				empty += "union All";
				empty += " SELECT     tblMemberPointsRedeemed.member_id, tblMemberInfo.member_name, 0 AS earned_points, 0 AS earned_points_value,  tblMemberPointsRedeemed.Redeemed_points, tblMemberPointsRedeemed.Redeemed_points_value,  tblMemberPointsRedeemed.Redeemed_DateTime AS earning_DateTime, 0 AS Opening_balance, 0 AS Opening_value,ISNULL(tblDefGroupPolicy.One_point_equal, 0) AS One_point_price  FROM         tblMemberPointsRedeemed INNER JOIN  tblMemberInfo ON tblMemberInfo.member_id = tblMemberPointsRedeemed.member_id AND  tblMemberInfo.shop_id = tblMemberPointsRedeemed.Member_Shop_Id  INNER JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id LEFT OUTER JOIN  tblDefGroupPolicy ON tblDefMemberTypes.member_type_id = tblDefGroupPolicy.member_type_id where 1=1 ";
				empty = empty + " AND (CONVERT(varchar(10),  tblmemberPOintsRedeemed.Redeemed_DateTime, 111) BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy/MM/dd") + "' AND '" + dtpTo.Value.Date.ToString("yyyy/MM/dd") + "') " + text3 + " " + text2 + " ";
				empty = empty + " ) as a  " + text4 + " group by member_id,member_name,One_point_Price ";
			}
			DALReports dALReports2 = new DALReports();
			string strSql = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwCustomerPointsDetailed]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwCustomerPointsDetailed]";
			dALReports2.ExecuteQuery(strSql);
			string strSql2 = "CREATE VIEW vwCustomerPointsDetailed AS " + empty;
			dALReports2.ExecuteQuery(strSql2);
			FunAddReportPramatersNew();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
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
			if (OptDetailed.Checked)
			{
				hashtable.Add("ReportPath", "\\Loyalty Club Reports\\rptCustomerPointsDetailed.rpt");
			}
			else if (OptSummary.Checked)
			{
				hashtable.Add("ReportPath", "\\Loyalty Club Reports\\rptCustomerPointsSummary.rpt");
			}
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
			hashtable.Add("FromDate", dtpFrom.Value.Date);
			hashtable.Add("ToDate", dtpTo.Value.Date);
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

	public void FunAddReportPramatersNew()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			if (OptDetailed.Checked)
			{
				hashtable.Add("ReportPath", "\\Loyalty Club Reports\\rptCustomerPointsDetailed(Maxis).rpt");
			}
			else if (OptSummary.Checked)
			{
				hashtable.Add("ReportPath", "\\Loyalty Club Reports\\rptCustomerPointsSummary.rpt");
			}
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
			hashtable.Add("FromDate", dtpFrom.Value.Date);
			hashtable.Add("ToDate", dtpTo.Value.Date);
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

	private void frmCustPointsEarnedRedeemdRpt_KeyDown(object sender, KeyEventArgs e)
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

	private void frmCustPointsEarnedRedeemdRpt_Load(object sender, EventArgs e)
	{
		try
		{
			Label6.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold);
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsMaxisIntegrationEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				btnGenerateReportNew.Visible = false;
				return;
			}
			btnGenerateReport.Visible = false;
			OptSummary.Checked = false;
			OptDetailed.Checked = true;
			Button button = btnGenerateReportNew;
			Point location = new Point(770, 446);
			button.Location = location;
			btnGenerateReportNew.Text = "Generate Report >>>>>>";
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private DataTable GetCustomers(string strCondition = "")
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
		DataTable result = default(DataTable);
		return result;
	}

	private void cmbShop_SelectedIndexChanged(object sender, EventArgs e)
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				GetAllRecordsNew();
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
