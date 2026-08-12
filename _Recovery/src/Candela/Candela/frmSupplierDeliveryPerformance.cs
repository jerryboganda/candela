using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSupplierDeliveryPerformance : Form, IGeneral
{
	public enum EnumGridAllRecords
	{
		SupplierId,
		SupplierName,
		Early,
		InTime,
		Late
	}

	public enum EnumGridDetail
	{
		SupplierId,
		PONo,
		UserType,
		PODeliveryDate,
		GRNNo,
		GRNDeliveryDate,
		Difference
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSupplierDeliveryPerformanceReport")]
	private TabControl _TabSupplierDeliveryPerformanceReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkLate")]
	private CheckBox _chkLate;

	[AccessedThroughProperty("chkEarly")]
	private CheckBox _chkEarly;

	[AccessedThroughProperty("TableLayoutPanel3")]
	private TableLayoutPanel _TableLayoutPanel3;

	[AccessedThroughProperty("lblCount")]
	private Label _lblCount;

	[AccessedThroughProperty("uichkNot")]
	private CheckBox _uichkNot;

	[AccessedThroughProperty("lstVendor")]
	private uiListControl _lstVendor;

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

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("PgResult")]
	private TabPage _PgResult;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("ChkOnTime")]
	private CheckBox _ChkOnTime;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strVendorID;

	internal virtual TabControl TabSupplierDeliveryPerformanceReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSupplierDeliveryPerformanceReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSupplierDeliveryPerformanceReport = value;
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

	internal virtual CheckBox chkLate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkLate = value;
		}
	}

	internal virtual CheckBox chkEarly
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEarly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEarly = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel3 = value;
		}
	}

	internal virtual Label lblCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCount = value;
		}
	}

	internal virtual CheckBox uichkNot
	{
		[DebuggerNonUserCode]
		get
		{
			return _uichkNot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uichkNot = value;
		}
	}

	internal virtual uiListControl lstVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstVendor != null)
			{
				_lstVendor.SelectedIndexChaned -= obj;
			}
			_lstVendor = value;
			if (_lstVendor != null)
			{
				_lstVendor.SelectedIndexChaned += obj;
			}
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

	internal virtual TabPage PgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _PgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PgResult = value;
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

	internal virtual CheckBox ChkOnTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkOnTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkOnTime = value;
		}
	}

	public frmSupplierDeliveryPerformance()
	{
		base.FormClosing += frmSupplierDeliveryPerformance_FormClosing;
		base.KeyDown += frmSupplierDeliveryPerformance_KeyDown;
		base.Load += frmSupplierDeliveryPerformance_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		strVendorID = string.Empty;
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
		this.TabSupplierDeliveryPerformanceReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ChkOnTime = new System.Windows.Forms.CheckBox();
		this.chkLate = new System.Windows.Forms.CheckBox();
		this.chkEarly = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.PgResult = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Label2 = new System.Windows.Forms.Label();
		this.TableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.lblCount = new System.Windows.Forms.Label();
		this.uichkNot = new System.Windows.Forms.CheckBox();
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
		this.lstShopInfo = new Candela.uiListControl();
		this.lstVendor = new Candela.uiListControl();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabSupplierDeliveryPerformanceReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.PgResult.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TableLayoutPanel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabSupplierDeliveryPerformanceReport.Controls.Add(this.TabPgCriteria);
		this.TabSupplierDeliveryPerformanceReport.Controls.Add(this.PgResult);
		System.Windows.Forms.TabControl tabSupplierDeliveryPerformanceReport = this.TabSupplierDeliveryPerformanceReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 33);
		tabSupplierDeliveryPerformanceReport.Location = location;
		System.Windows.Forms.TabControl tabSupplierDeliveryPerformanceReport2 = this.TabSupplierDeliveryPerformanceReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSupplierDeliveryPerformanceReport2.Margin = margin;
		this.TabSupplierDeliveryPerformanceReport.Name = "TabSupplierDeliveryPerformanceReport";
		System.Windows.Forms.TabControl tabSupplierDeliveryPerformanceReport3 = this.TabSupplierDeliveryPerformanceReport;
		location = new System.Drawing.Point(0, 0);
		tabSupplierDeliveryPerformanceReport3.Padding = location;
		this.TabSupplierDeliveryPerformanceReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSupplierDeliveryPerformanceReport4 = this.TabSupplierDeliveryPerformanceReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 525);
		tabSupplierDeliveryPerformanceReport4.Size = size;
		this.TabSupplierDeliveryPerformanceReport.TabIndex = 16;
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.lstShopInfo);
		this.GroupBox3.Controls.Add(this.btnGenerateReport);
		this.GroupBox3.Controls.Add(this.lstVendor);
		this.GroupBox3.Controls.Add(this.GroupBox2);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 492);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(830, 440);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(156, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox2.Controls.Add(this.ChkOnTime);
		this.GroupBox2.Controls.Add(this.chkLate);
		this.GroupBox2.Controls.Add(this.chkEarly);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(6, 105);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(303, 68);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Delivery Status";
		this.ChkOnTime.AutoSize = true;
		System.Windows.Forms.CheckBox chkOnTime = this.ChkOnTime;
		location = new System.Drawing.Point(114, 30);
		chkOnTime.Location = location;
		this.ChkOnTime.Name = "ChkOnTime";
		System.Windows.Forms.CheckBox chkOnTime2 = this.ChkOnTime;
		size = new System.Drawing.Size(61, 17);
		chkOnTime2.Size = size;
		this.ChkOnTime.TabIndex = 2;
		this.ChkOnTime.Text = "In Time";
		this.ChkOnTime.UseVisualStyleBackColor = true;
		this.chkLate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkLate;
		location = new System.Drawing.Point(205, 30);
		checkBox.Location = location;
		this.chkLate.Name = "chkLate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkLate;
		size = new System.Drawing.Size(47, 17);
		checkBox2.Size = size;
		this.chkLate.TabIndex = 1;
		this.chkLate.Text = "Late";
		this.chkLate.UseVisualStyleBackColor = true;
		this.chkEarly.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkEarly;
		location = new System.Drawing.Point(38, 30);
		checkBox3.Location = location;
		this.chkEarly.Name = "chkEarly";
		System.Windows.Forms.CheckBox checkBox4 = this.chkEarly;
		size = new System.Drawing.Size(49, 17);
		checkBox4.Size = size;
		this.chkEarly.TabIndex = 0;
		this.chkEarly.Text = "Early";
		this.chkEarly.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.Label3);
		this.GroupBox5.Controls.Add(this.Label1);
		this.GroupBox5.Controls.Add(this.dtpFromDate);
		this.GroupBox5.Controls.Add(this.dtpToDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(6, 19);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(303, 79);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Date Range";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(142, 36);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(20, 13);
		label2.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "To";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(7, 35);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label4.Size = size;
		this.Label1.TabIndex = 4;
		this.Label1.Text = "From";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(42, 32);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		location = new System.Drawing.Point(174, 32);
		dateTimePicker3.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker4.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.PgResult.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage pgResult = this.PgResult;
		location = new System.Drawing.Point(4, 22);
		pgResult.Location = location;
		this.PgResult.Name = "PgResult";
		System.Windows.Forms.TabPage pgResult2 = this.PgResult;
		margin = new System.Windows.Forms.Padding(3);
		pgResult2.Padding = margin;
		System.Windows.Forms.TabPage pgResult3 = this.PgResult;
		size = new System.Drawing.Size(1020, 499);
		pgResult3.Size = size;
		this.PgResult.TabIndex = 1;
		this.PgResult.Text = "Result";
		this.PgResult.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.grdAllRecords);
		this.GroupBox4.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox4.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(8, 3);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(1001, 490);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 1;
		this.GroupBox4.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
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
		size = new System.Drawing.Size(989, 417);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(5, 3);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(469, 24);
		label6.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "F-15 Supplier Delivery Performance Report";
		this.TableLayoutPanel3.ColumnCount = 2;
		this.TableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.TableLayoutPanel3.Controls.Add(this.lblCount, 0, 1);
		this.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel3;
		location = new System.Drawing.Point(0, 0);
		tableLayoutPanel.Location = location;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel3;
		margin = new System.Windows.Forms.Padding(0);
		tableLayoutPanel2.Margin = margin;
		this.TableLayoutPanel3.Name = "TableLayoutPanel3";
		this.TableLayoutPanel3.RowCount = 2;
		this.TableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.TableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel3 = this.TableLayoutPanel3;
		size = new System.Drawing.Size(200, 100);
		tableLayoutPanel3.Size = size;
		this.TableLayoutPanel3.TabIndex = 0;
		this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblCount.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblCount;
		location = new System.Drawing.Point(3, 20);
		label7.Location = location;
		this.lblCount.Name = "lblCount";
		System.Windows.Forms.Label label8 = this.lblCount;
		size = new System.Drawing.Size(194, 80);
		label8.Size = size;
		this.lblCount.TabIndex = 72;
		this.lblCount.Text = "Lable Text";
		this.lblCount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.uichkNot.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.uichkNot.AutoSize = true;
		this.uichkNot.Checked = true;
		this.uichkNot.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.uichkNot;
		location = new System.Drawing.Point(264, 0);
		checkBox5.Location = location;
		System.Windows.Forms.CheckBox checkBox6 = this.uichkNot;
		margin = new System.Windows.Forms.Padding(0);
		checkBox6.Margin = margin;
		this.uichkNot.Name = "uichkNot";
		System.Windows.Forms.CheckBox checkBox7 = this.uichkNot;
		size = new System.Drawing.Size(43, 17);
		checkBox7.Size = size;
		this.uichkNot.TabIndex = 71;
		this.uichkNot.Text = "Not";
		this.uichkNot.UseVisualStyleBackColor = true;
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
		this.Panel1.TabIndex = 18;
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
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1023, 32);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shops";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(601, 29);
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
		size = new System.Drawing.Size(252, 337);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 4;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstVendor.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstVendor.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstVendor.BackColor = System.Drawing.Color.Transparent;
		this.lstVendor.disableWhenChecked = false;
		this.lstVendor.HeadingLabelName = null;
		this.lstVendor.HeadingText = "Vendors";
		Candela.uiListControl obj3 = this.lstVendor;
		location = new System.Drawing.Point(343, 29);
		obj3.Location = location;
		this.lstVendor.Name = "lstVendor";
		this.lstVendor.ShopOwnerID = null;
		this.lstVendor.ShowAddNewButton = false;
		this.lstVendor.ShowFilterButton = true;
		this.lstVendor.ShowInverse = true;
		this.lstVendor.ShowMagnifierButton = false;
		this.lstVendor.ShowNoCheck = false;
		this.lstVendor.ShowResetAllButton = false;
		this.lstVendor.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstVendor;
		size = new System.Drawing.Size(252, 337);
		obj4.Size = size;
		this.lstVendor.TabIndex = 3;
		this.lstVendor.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(858, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSupplierDeliveryPerformanceReport);
		this.Name = "frmSupplierDeliveryPerformance";
		this.Tag = "";
		this.Text = "F-15 Supplier Delivery Performance Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSupplierDeliveryPerformanceReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.PgResult.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TableLayoutPanel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[0].Visible = false;
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[0].FormatString = "";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[1].FormatString = "";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[2].FormatString = "";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[3].FormatString = "yyyy-MM-dd";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[4].FormatString = "";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[5].FormatString = "yyyy-MM-dd";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[6].FormatString = "";
			grdAllRecords.RootTable.ChildTables["Performance"].Columns[6].TextAlignment = TextAlignment.Far;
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
			UiCtrlGridBar1.btnCSV.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlGridBar1.btnCSV.Enabled = false;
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
			lstVendor.ListItem.DataSource = null;
			lstVendor.ListItem.DisplayMember = "Supplier Name";
			lstVendor.ListItem.ValueMember = "Supplier ID";
			lstVendor.ListItem.DataSource = new SupplierDAL().GetAll();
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
			if (lstVendor.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstVendor.ListItem.Focus();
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
			if (!chkEarly.Checked & !ChkOnTime.Checked & !chkLate.Checked)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Select Delivery Status to generate report");
				chkEarly.Focus();
				return;
			}
			DataTable dataTable = new DataTable();
			if (!IsValidate())
			{
				return;
			}
			string text = "select SupplierId,Supplier,max(Early) as Early,max(InTime) as InTime,max(Late) as Late from ( ";
			if (ChkOnTime.Checked)
			{
				text += "select  SI.Supplier_Id as Supplierid,S.field_name as Supplier ,0 as Early,count(SI.supplier_id) as InTime,0 as Late,'InTime' as DType   ";
				text += " from tblsupplierinvoice SI inner join tblpurchaseorders PO on SI.Supplier_id=PO.supplier_id and SI.shop_id=PO.shop_id and SI.po_id=PO.po_id ";
				text += " inner join tbldefsuppliers as S on s.supplier_id=Si.supplier_id ";
				text += " where DATEDIFF(dd,PO.delivery_date,SI.Invoice_date) = 0 ";
				text = text + " And PO.Delivery_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
				if (lstVendor.SelectedIDs.Length > 0)
				{
					text = text + " and SI.supplier_id in(" + lstVendor.SelectedIDs + ") ";
				}
				if (lstShopInfo.SelectedIDs.Length > 0)
				{
					text = text + " and SI.shop_id in(" + lstShopInfo.SelectedIDs + ") ";
				}
				text += " group by SI.supplier_Id,s.field_name ";
			}
			if (chkEarly.Checked)
			{
				if (ChkOnTime.Checked)
				{
					text += " Union ";
				}
				text += " select  SI.Supplier_Id as Supplierid,S.field_name as Supplier,count(SI.supplier_id)  as Early,0 as InTime,0 as Late, 'Early' as DType   ";
				text += " from tblsupplierinvoice SI inner join tblpurchaseorders PO on SI.Supplier_id=PO.supplier_id and SI.shop_id=PO.shop_id and SI.po_id=PO.po_id  ";
				text += " inner join tbldefsuppliers as S on s.supplier_id=Si.supplier_id ";
				text += " where DATEDIFF(dd,PO.delivery_date,SI.Invoice_date) < 0 ";
				text = text + " And PO.Delivery_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
				if (lstVendor.SelectedIDs.Length > 0)
				{
					text = text + " and SI.supplier_id in(" + lstVendor.SelectedIDs + ") ";
				}
				if (lstShopInfo.SelectedIDs.Length > 0)
				{
					text = text + " and SI.shop_id in(" + lstShopInfo.SelectedIDs + ") ";
				}
				text += " group by SI.supplier_Id,s.field_name ";
			}
			if (chkLate.Checked)
			{
				if (ChkOnTime.Checked | chkEarly.Checked)
				{
					text += " Union ";
				}
				text += " select SI.Supplier_Id as Supplierid,S.field_name as Supplier,0 as Early,0 as InTime, count(SI.supplier_id) as Late,'Late' as DType  ";
				text += " from tblsupplierinvoice SI inner join tblpurchaseorders PO on SI.Supplier_id=PO.supplier_id and SI.shop_id=PO.shop_id and SI.po_id=PO.po_id  ";
				text += " inner join tbldefsuppliers as S on s.supplier_id=Si.supplier_id ";
				text += " where DATEDIFF(dd,PO.delivery_date,SI.Invoice_date) > 0   ";
				text = text + " And PO.Delivery_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
				if (lstVendor.SelectedIDs.Length > 0)
				{
					text = text + " and SI.supplier_id in(" + lstVendor.SelectedIDs + ") ";
				}
				if (lstShopInfo.SelectedIDs.Length > 0)
				{
					text = text + " and SI.shop_id in(" + lstShopInfo.SelectedIDs + ") ";
				}
				text += " group by SI.supplier_Id,s.field_name ";
			}
			text += " ) as Performance group by Performance.SupplierId,Performance.supplier";
			dataTable = new DAL.DALReports().GetDataTable(text);
			string text2 = "select supplier_id,  [PO No],[User Type], [PO Delivery Date],  [GRN No],  [GRN Date], Difference from ( ";
			if (ChkOnTime.Checked)
			{
				text2 = text2 + " select SI.Supplier_Id,PO.po_no as [PO No], po.UserType as [User Type],substring(convert(varchar(12),PO.delivery_date),1,11) as [PO Delivery Date] ,SI.invoice_no as [GRN No],substring(convert(varchar(12),SI.Invoice_date),1,11) as [GRN Date],  DATEDIFF(dd,PO. delivery_date,SI.Invoice_date) as [Difference]  from tblSupplierInvoice as SI   inner join tblPurchaseOrders as PO on Si.Supplier_id=PO.Supplier_id and SI.shop_id=PO.shop_id and SI.po_id=PO.po_id  where PO.Delivery_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'  and DATEDIFF(dd,PO.delivery_date,SI.Invoice_date) = 0  ";
				if (lstVendor.SelectedIDs.Length > 0)
				{
					text2 = text2 + " and SI.supplier_id in(" + lstVendor.SelectedIDs + ") ";
				}
				if (lstShopInfo.SelectedIDs.Length > 0)
				{
					text2 = text2 + " and SI.shop_id in(" + lstShopInfo.SelectedIDs + ") ";
				}
			}
			if (chkEarly.Checked)
			{
				if (ChkOnTime.Checked)
				{
					text2 += " Union ";
				}
				text2 = text2 + " select SI.Supplier_Id,PO.po_no as [PO No], po.UserType as [User Type],substring(convert(varchar(12),PO.delivery_date),1,11) as [PO Delivery Date] ,SI.invoice_no as [GRN No],substring(convert(varchar(12),SI.Invoice_date),1,11) as [GRN Date],  DATEDIFF(dd,PO. delivery_date,SI.Invoice_date) as [Difference]  from tblSupplierInvoice as SI   inner join tblPurchaseOrders as PO on Si.Supplier_id=PO.Supplier_id and SI.shop_id=PO.shop_id and SI.po_id=PO.po_id  where PO.Delivery_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'  and DATEDIFF(dd,PO.delivery_date,SI.Invoice_date) < 0 ";
				if (lstVendor.SelectedIDs.Length > 0)
				{
					text2 = text2 + " and SI.supplier_id in(" + lstVendor.SelectedIDs + ") ";
				}
				if (lstShopInfo.SelectedIDs.Length > 0)
				{
					text2 = text2 + " and SI.shop_id in(" + lstShopInfo.SelectedIDs + ") ";
				}
			}
			if (chkLate.Checked)
			{
				if (ChkOnTime.Checked | chkEarly.Checked)
				{
					text2 += " Union ";
				}
				text2 = text2 + " select SI.Supplier_Id,PO.po_no as [PO No], po.UserType as [User Type],substring(convert(varchar(12),PO.delivery_date),1,11) as [PO Delivery Date] ,SI.invoice_no as [GRN No],substring(convert(varchar(12),SI.Invoice_date),1,11) as [GRN Date],  DATEDIFF(dd,PO. delivery_date,SI.Invoice_date) as [Difference]  from tblSupplierInvoice as SI   inner join tblPurchaseOrders as PO on Si.Supplier_id=PO.Supplier_id and SI.shop_id=PO.shop_id and SI.po_id=PO.po_id  where PO.Delivery_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59'  and DATEDIFF(dd,PO.delivery_date,SI.Invoice_date) > 0 ";
				if (lstVendor.SelectedIDs.Length > 0)
				{
					text2 = text2 + " and SI.supplier_id in(" + lstVendor.SelectedIDs + ") ";
				}
				if (lstShopInfo.SelectedIDs.Length > 0)
				{
					text2 = text2 + " and SI.shop_id in(" + lstShopInfo.SelectedIDs + ") ";
				}
			}
			text2 += " ) as Performance ";
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(text2);
			DataSet dataSet = new DataSet("SupplierPerformanceDataSet");
			dataSet.Tables.Add(dataTable);
			dataTable.TableName = "Performance Information";
			dataSet.Tables.Add(dataTable2);
			dataTable2.TableName = "Detail Child";
			DataColumn parentColumn = dataTable.Columns[0];
			DataColumn childColumn = dataTable2.Columns[0];
			dataSet.Relations.Add("Performance", parentColumn, childColumn, createConstraints: false);
			grdAllRecords.DataSource = dataSet;
			grdAllRecords.DataMember = dataSet.Tables[0].TableName;
			grdAllRecords.RetrieveStructure(retrieveChildTables: true);
			ApplyGridSettings();
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				dtpFromDate.Focus();
			}
			else
			{
				TabSupplierDeliveryPerformanceReport.SelectTab(1);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSupplierDeliveryPerformance_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSupplierDeliveryPerformance_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "F-15 Supplier Delivery Performance Report");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSupplierDeliveryPerformance_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			lstShopInfo.ConfigureControl();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			KeyPreview = true;
			if (lstVendor.ListItem.Items.Count > 0)
			{
				lstVendor.ListItem.SelectedIndex = 0;
			}
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 7))
			{
				dtpFromDate.Value = dtpFromDate.Value.AddMonths(-1);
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

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstVendor.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count < uiListControl2.ListItem.Items.Count)
				{
					strVendorID = e.IDs;
				}
				else
				{
					strVendorID = string.Empty;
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
}
