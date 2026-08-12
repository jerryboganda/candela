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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRptCustomerProfitability : Form, IGeneral
{
	public enum EnumGridCust
	{
		ShopID,
		Shop,
		MemberNo,
		MemberID,
		Name,
		CreditLimit,
		Qty,
		Sale,
		Cost,
		Margin,
		Profit,
		Share
	}

	public enum EnumGridItems
	{
		ShopID,
		MemberID,
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		Qty,
		Sale,
		Cost,
		Margin,
		Profit
	}

	public enum EnumGridItemWise
	{
		ShopID,
		MemberID,
		MemberName,
		MemberNo,
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		Qty,
		Sale,
		Cost,
		Margin,
		Profit
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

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

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabSTRDetail")]
	private TabControl _TabSTRDetail;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlReportTemplate")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkAllCustomer")]
	private CheckBox _chkAllCustomer;

	[AccessedThroughProperty("UiCustomerTo")]
	private uiCtrlCustomerCode _UiCustomerTo;

	[AccessedThroughProperty("UiCustomerFrom")]
	private uiCtrlCustomerCode _UiCustomerFrom;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("optItemWise")]
	private RadioButton _optItemWise;

	[AccessedThroughProperty("optCustomer")]
	private RadioButton _optCustomer;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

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

	internal virtual CheckBox chkProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged -= value2;
			}
			_chkProductDetail = value;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged += value2;
			}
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

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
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

	internal virtual TabControl TabSTRDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSTRDetail = value;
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

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductGroup = value;
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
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

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportTemplate = value;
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

	internal virtual CheckBox chkAllCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAllCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAllCustomer_CheckedChanged;
			if (_chkAllCustomer != null)
			{
				_chkAllCustomer.CheckedChanged -= value2;
			}
			_chkAllCustomer = value;
			if (_chkAllCustomer != null)
			{
				_chkAllCustomer.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiCtrlCustomerCode UiCustomerTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCustomerTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCustomerTo = value;
		}
	}

	internal virtual uiCtrlCustomerCode UiCustomerFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCustomerFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCustomerFrom = value;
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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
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

	internal virtual RadioButton optItemWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _optItemWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optItemWise = value;
		}
	}

	internal virtual RadioButton optCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCustomer = value;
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
	public frmRptCustomerProfitability()
	{
		base.Activated += frmRptCustomerProfitability_Activated;
		base.KeyDown += frmRptCustomerProfitability_KeyDown;
		base.Load += frmRptCustomerProfitability_Load;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.btnNext = new System.Windows.Forms.Button();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabSTRDetail = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkAllCustomer = new System.Windows.Forms.CheckBox();
		this.UiCustomerTo = new Candela.uiCtrlCustomerCode();
		this.UiCustomerFrom = new Candela.uiCtrlCustomerCode();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optItemWise = new System.Windows.Forms.RadioButton();
		this.optCustomer = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate = new Candela.uiCtrlReportTemplate();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.TabSTRDetail.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(6, 2);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(683, 24);
		label2.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "H-07 Customer Profitability Report";
		System.Windows.Forms.Button button = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button2 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 492);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 485);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkProductDetail;
		location = new System.Drawing.Point(6, 19);
		checkBox.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox2.Size = size;
		this.chkProductDetail.TabIndex = 5;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 47);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 432);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(131, 14);
		obj.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(874, 28);
		obj2.Size = size;
		this.UiCtrlGridBar.TabIndex = 1;
		this.UiCtrlGridBar.TabStop = false;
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
		location = new System.Drawing.Point(2, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 9;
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
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(783, 446);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(231, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 4;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabSTRDetail.Controls.Add(this.TabPgCriteria);
		this.TabSTRDetail.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabSTRDetail = this.TabSTRDetail;
		location = new System.Drawing.Point(1, 36);
		tabSTRDetail.Location = location;
		System.Windows.Forms.TabControl tabSTRDetail2 = this.TabSTRDetail;
		margin = new System.Windows.Forms.Padding(0);
		tabSTRDetail2.Margin = margin;
		this.TabSTRDetail.Name = "TabSTRDetail";
		System.Windows.Forms.TabControl tabSTRDetail3 = this.TabSTRDetail;
		location = new System.Drawing.Point(0, 0);
		tabSTRDetail3.Padding = location;
		this.TabSTRDetail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRDetail4 = this.TabSTRDetail;
		size = new System.Drawing.Size(1028, 518);
		tabSTRDetail4.Size = size;
		this.TabSTRDetail.TabIndex = 8;
		this.TabPgCriteria.Controls.Add(this.chkProductGroup);
		this.TabPgCriteria.Controls.Add(this.GroupBox6);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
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
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductGroup;
		location = new System.Drawing.Point(783, 426);
		checkBox3.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox4.Size = size;
		this.chkProductGroup.TabIndex = 3;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.ctrlProductSelection);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(7, 74);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(770, 411);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 1;
		this.GroupBox6.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(758, 386);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 4);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1002, 64);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.chkAllCustomer);
		this.GroupBox5.Controls.Add(this.UiCustomerTo);
		this.GroupBox5.Controls.Add(this.UiCustomerFrom);
		this.GroupBox5.Controls.Add(this.Label1);
		this.GroupBox5.Controls.Add(this.Label4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(261, 12);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(500, 45);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 6;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "       All Customers";
		this.chkAllCustomer.AutoSize = true;
		this.chkAllCustomer.Checked = true;
		this.chkAllCustomer.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAllCustomer;
		location = new System.Drawing.Point(9, 0);
		checkBox5.Location = location;
		this.chkAllCustomer.Name = "chkAllCustomer";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAllCustomer;
		size = new System.Drawing.Size(15, 14);
		checkBox6.Size = size;
		this.chkAllCustomer.TabIndex = 7;
		this.chkAllCustomer.UseVisualStyleBackColor = true;
		this.UiCustomerTo.Allow_CreditSale_On_AllShops = "False";
		this.UiCustomerTo.Alternate_Card_No = null;
		this.UiCustomerTo.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode uiCustomerTo = this.UiCustomerTo;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		uiCustomerTo.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCustomerTo.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCustomerTo.Card_Status = false;
		this.UiCustomerTo.CustomerAddress = null;
		this.UiCustomerTo.CustomerCreditLimit = 0L;
		this.UiCustomerTo.CustomerID = 0;
		this.UiCustomerTo.CustomerName = null;
		this.UiCustomerTo.CustomerTypeID = 0;
		this.UiCustomerTo.DiscountPercentage = 0.0;
		this.UiCustomerTo.EnableCustomerCardSecurity = false;
		this.UiCustomerTo.EnableSecurity = false;
		this.UiCustomerTo.FilterByShopID = 0;
		this.UiCustomerTo.HaveEndDate = false;
		this.UiCustomerTo.HelpKeyPressed = false;
		this.UiCustomerTo.isCreditAllow = false;
		this.UiCustomerTo.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCustomerTo2 = this.UiCustomerTo;
		location = new System.Drawing.Point(331, 19);
		uiCustomerTo2.Location = location;
		this.UiCustomerTo.Min_PointFor_Redemption = 0;
		this.UiCustomerTo.MobilePhone = null;
		this.UiCustomerTo.Name = "UiCustomerTo";
		card_Cash_Discount = (this.UiCustomerTo.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCustomerTo.Pin_Code = null;
		this.UiCustomerTo.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCustomerTo.SelectedCustomerShopID = 0;
		this.UiCustomerTo.ShowAddCustomer = false;
		this.UiCustomerTo.ShowOnlyCreditCustomers = false;
		this.UiCustomerTo.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCustomerTo3 = this.UiCustomerTo;
		size = new System.Drawing.Size(163, 20);
		uiCustomerTo3.Size = size;
		this.UiCustomerTo.TabIndex = 6;
		this.UiCustomerTo.Tag = "IsRequired";
		this.UiCustomerTo.ValidateByIds = false;
		this.UiCustomerFrom.Allow_CreditSale_On_AllShops = "False";
		this.UiCustomerFrom.Alternate_Card_No = null;
		this.UiCustomerFrom.ApplyCustomerTypeSecurity = false;
		card_Cash_Discount = (this.UiCustomerFrom.Card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 }));
		card_Cash_Discount = (this.UiCustomerFrom.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCustomerFrom.Card_Status = false;
		this.UiCustomerFrom.CustomerAddress = null;
		this.UiCustomerFrom.CustomerCreditLimit = 0L;
		this.UiCustomerFrom.CustomerID = 0;
		this.UiCustomerFrom.CustomerName = null;
		this.UiCustomerFrom.CustomerTypeID = 0;
		this.UiCustomerFrom.DiscountPercentage = 0.0;
		this.UiCustomerFrom.EnableCustomerCardSecurity = false;
		this.UiCustomerFrom.EnableSecurity = false;
		this.UiCustomerFrom.FilterByShopID = 0;
		this.UiCustomerFrom.HaveEndDate = false;
		this.UiCustomerFrom.HelpKeyPressed = false;
		this.UiCustomerFrom.isCreditAllow = false;
		this.UiCustomerFrom.IsShopUser = false;
		Candela.uiCtrlCustomerCode uiCustomerFrom = this.UiCustomerFrom;
		location = new System.Drawing.Point(89, 19);
		uiCustomerFrom.Location = location;
		this.UiCustomerFrom.Min_PointFor_Redemption = 0;
		this.UiCustomerFrom.MobilePhone = null;
		this.UiCustomerFrom.Name = "UiCustomerFrom";
		card_Cash_Discount = (this.UiCustomerFrom.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCustomerFrom.Pin_Code = null;
		this.UiCustomerFrom.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCustomerFrom.SelectedCustomerShopID = 0;
		this.UiCustomerFrom.ShowAddCustomer = false;
		this.UiCustomerFrom.ShowOnlyCreditCustomers = false;
		this.UiCustomerFrom.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode uiCustomerFrom2 = this.UiCustomerFrom;
		size = new System.Drawing.Size(163, 20);
		uiCustomerFrom2.Size = size;
		this.UiCustomerFrom.TabIndex = 5;
		this.UiCustomerFrom.Tag = "IsRequired";
		this.UiCustomerFrom.ValidateByIds = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(258, 23);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(67, 13);
		label4.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Customer To";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(6, 23);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(77, 13);
		label6.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Customer From";
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.optItemWise);
		this.GroupBox1.Controls.Add(this.optCustomer);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(767, 13);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(229, 45);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Report Type";
		this.optItemWise.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optItemWise;
		location = new System.Drawing.Point(151, 18);
		radioButton.Location = location;
		this.optItemWise.Name = "optItemWise";
		System.Windows.Forms.RadioButton radioButton2 = this.optItemWise;
		size = new System.Drawing.Size(72, 17);
		radioButton2.Size = size;
		this.optItemWise.TabIndex = 0;
		this.optItemWise.Text = "Item Wise";
		this.optItemWise.UseVisualStyleBackColor = true;
		this.optCustomer.AutoSize = true;
		this.optCustomer.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optCustomer;
		location = new System.Drawing.Point(10, 19);
		radioButton3.Location = location;
		this.optCustomer.Name = "optCustomer";
		System.Windows.Forms.RadioButton radioButton4 = this.optCustomer;
		size = new System.Drawing.Size(96, 17);
		radioButton4.Size = size;
		this.optCustomer.TabIndex = 0;
		this.optCustomer.TabStop = true;
		this.optCustomer.Text = "Customer Wise";
		this.optCustomer.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(6, 12);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(249, 45);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(144, 16);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(117, 15);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label8.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1020, 30);
		panel5.Size = size;
		this.Panel2.TabIndex = 11;
		this.UiCtrlReportTemplate.AdvanceComments = "";
		this.UiCtrlReportTemplate.AdvanceQuery = "";
		this.UiCtrlReportTemplate.CategoryIDs = "";
		this.UiCtrlReportTemplate.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate.FromDate = dateTime;
		this.UiCtrlReportTemplate.GroupIDs = "";
		this.UiCtrlReportTemplate.HashTable = null;
		this.UiCtrlReportTemplate.IsBasicReport = false;
		this.UiCtrlReportTemplate.LineItemIDs = "";
		Candela.uiCtrlReportTemplate obj5 = this.UiCtrlReportTemplate;
		location = new System.Drawing.Point(758, 33);
		obj5.Location = location;
		this.UiCtrlReportTemplate.Name = "UiCtrlReportTemplate";
		this.UiCtrlReportTemplate.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate.ReportHeader = "";
		this.UiCtrlReportTemplate.ReportReference = "";
		this.UiCtrlReportTemplate.SalePersonIDs = "";
		this.UiCtrlReportTemplate.SalePersonList = null;
		this.UiCtrlReportTemplate.ShopIDs = "";
		this.UiCtrlReportTemplate.ShopList = null;
		Candela.uiCtrlReportTemplate obj6 = this.UiCtrlReportTemplate;
		size = new System.Drawing.Size(264, 22);
		obj6.Size = size;
		this.UiCtrlReportTemplate.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate.TabIndex = 10;
		this.UiCtrlReportTemplate.TemplateID = 0;
		this.UiCtrlReportTemplate.TemplateName = "";
		this.UiCtrlReportTemplate.ToDate = dateTime;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.UiCtrlReportTemplate);
		this.Controls.Add(this.TabSTRDetail);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmRptCustomerProfitability";
		this.Text = "H-07 Customer Profitability Report";
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.TabSTRDetail.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (optItemWise.Checked)
				{
					grdAllRecords.FilterMode = FilterMode.Automatic;
					grdAllRecords.FilterRowInfoText = "Search here....";
					GridEXTable rootTable = grdAllRecords.RootTable;
					rootTable.Columns[0].FormatString = "";
					rootTable.Columns[0].Visible = false;
					rootTable.Columns[1].FormatString = "";
					rootTable.Columns[1].Visible = false;
					rootTable.Columns[4].FormatString = "";
					rootTable.Columns[3].FormatString = "";
					rootTable.Columns[3].HeaderAlignment = TextAlignment.Near;
					rootTable.Columns[3].TextAlignment = TextAlignment.Near;
					rootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					rootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[9].TextAlignment = TextAlignment.Far;
					rootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[10].TextAlignment = TextAlignment.Far;
					rootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[11].TextAlignment = TextAlignment.Far;
					if (!ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						rootTable.Columns[11].Visible = false;
					}
					else
					{
						rootTable.Columns[11].Visible = true;
					}
					rootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					rootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
					rootTable.Columns[12].TextAlignment = TextAlignment.Far;
					rootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
					rootTable.Columns[6].Visible = chkProductDetail.Checked;
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
					{
						rootTable.Columns[8].Visible = chkProductDetail.Checked;
						rootTable.Columns[7].Visible = chkProductDetail.Checked;
					}
					else
					{
						rootTable.Columns[8].Visible = false;
						rootTable.Columns[7].Visible = false;
					}
					rootTable = null;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						grdAllRecords.RootTable.Groups.Clear();
						string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
						int num = array.Length - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 <= num4)
							{
								GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
								gridEXGroup.GroupPrefix = string.Empty;
								grdAllRecords.RootTable.Groups.Add(gridEXGroup);
								grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
								num2++;
								continue;
							}
							break;
						}
					}
					else
					{
						grdAllRecords.RootTable.Groups.Clear();
					}
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
					return;
				}
				GridEXTable rootTable2 = grdAllRecords.RootTable;
				rootTable2.Columns[0].FormatString = "";
				rootTable2.Columns[0].Visible = false;
				rootTable2.Columns[3].FormatString = "";
				rootTable2.Columns[3].Visible = false;
				rootTable2.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[5].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[5].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				rootTable2.Columns[6].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[6].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[7].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[7].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[8].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[8].TextAlignment = TextAlignment.Far;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					rootTable2.Columns[8].Visible = false;
				}
				else
				{
					rootTable2.Columns[8].Visible = true;
				}
				rootTable2.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[9].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[9].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[10].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[10].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				rootTable2.Columns[11].HeaderAlignment = TextAlignment.Far;
				rootTable2.Columns[11].TextAlignment = TextAlignment.Far;
				rootTable2.Columns[6].AggregateFunction = AggregateFunction.Sum;
				rootTable2.Columns[8].AggregateFunction = AggregateFunction.Sum;
				rootTable2.Columns[7].AggregateFunction = AggregateFunction.Sum;
				rootTable2.Columns[9].AggregateFunction = AggregateFunction.Sum;
				rootTable2.Columns[11].AggregateFunction = AggregateFunction.Sum;
				rootTable2 = null;
				GridEXTable gridEXTable = grdAllRecords.RootTable.ChildTables[0];
				gridEXTable.Columns[0].FormatString = "";
				gridEXTable.Columns[0].Visible = false;
				gridEXTable.Columns[1].FormatString = "";
				gridEXTable.Columns[1].Visible = false;
				gridEXTable.Columns[2].FormatString = "";
				gridEXTable.Columns[2].Visible = false;
				gridEXTable.Columns[3].Width = 100;
				gridEXTable.Columns[4].Width = 250;
				gridEXTable.Columns[5].Width = 60;
				gridEXTable.Columns[6].Width = 60;
				gridEXTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridEXTable.Columns[7].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[7].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[7].Width = 60;
				gridEXTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[8].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[8].Width = 80;
				gridEXTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[9].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[9].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[9].Width = 80;
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					gridEXTable.Columns[9].Visible = false;
				}
				else
				{
					gridEXTable.Columns[9].Visible = true;
				}
				gridEXTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				gridEXTable.Columns[10].HeaderAlignment = TextAlignment.Far;
				gridEXTable.Columns[10].TextAlignment = TextAlignment.Far;
				gridEXTable.Columns[10].Width = 80;
				gridEXTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				gridEXTable.Columns[4].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					gridEXTable.Columns[6].Visible = chkProductDetail.Checked;
					gridEXTable.Columns[5].Visible = chkProductDetail.Checked;
				}
				else
				{
					gridEXTable.Columns[6].Visible = false;
					gridEXTable.Columns[5].Visible = false;
				}
				gridEXTable = null;
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array2 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num5 = array2.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.ChildTables[0].Columns[array2[num6].ToString()]);
							gridEXGroup2.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.ChildTables[0].Groups.Add(gridEXGroup2);
							grdAllRecords.RootTable.ChildTables[0].Columns[array2[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Groups.Clear();
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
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
			UiCtrlGridBar.btnCSV.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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
		bool result = default(bool);
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				result = false;
				return result;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDate"));
				dtpFromDate.Focus();
				result = false;
				return result;
			}
			if (!chkAllCustomer.Checked)
			{
				if ((Operators.CompareString(UiCustomerFrom.txtCustomerCode.Text, string.Empty, TextCompare: false) == 0) & (Operators.CompareString(UiCustomerTo.txtCustomerCode.Text, string.Empty, TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select a customer");
					UiCustomerFrom.txtCustomerCode.Focus();
					result = false;
					return result;
				}
				if ((Operators.CompareString(UiCustomerFrom.txtCustomerCode.Text, string.Empty, TextCompare: false) != 0) & (Operators.CompareString(UiCustomerTo.txtCustomerCode.Text, string.Empty, TextCompare: false) == 0))
				{
					UiCustomerTo.txtCustomerCode.Text = UiCustomerFrom.txtCustomerCode.Text;
					UiCustomerTo.CustomerID = UiCustomerFrom.CustomerID;
					UiCustomerTo.SelectedCustomerShopID = UiCustomerFrom.SelectedCustomerShopID;
				}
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

	private void frmRptCustomerProfitability_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmRptCustomerProfitability_KeyDown(object sender, KeyEventArgs e)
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
				UiCtrlReportTemplate.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmRptCustomerProfitability_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.Subtract(TimeSpan.FromDays(30.0));
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate.ConfigureControl();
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			procShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAllCustomer_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkAllCustomer.Checked)
			{
				UiCustomerFrom.txtCustomerCode.Text = string.Empty;
				UiCustomerFrom.Enabled = false;
				UiCustomerTo.txtCustomerCode.Text = string.Empty;
				UiCustomerTo.Enabled = false;
			}
			else
			{
				UiCustomerFrom.Enabled = true;
				UiCustomerTo.Enabled = true;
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount <= 0)
			{
				return;
			}
			if (optItemWise.Checked)
			{
				grdAllRecords.RootTable.Columns[6].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[8].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.Columns[7].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
				}
			}
			else
			{
				grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = chkProductDetail.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = chkProductDetail.Checked;
					grdAllRecords.RootTable.ChildTables[0].Columns[5].Visible = chkProductDetail.Checked;
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[5].Visible = false;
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

	private void procShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			if (chkProductGroup.Checked)
			{
				frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
				frmAttributeSelection2.ShowInTaskbar = false;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
				frmAttributeSelection2.ShowDialog();
			}
			else
			{
				ModUtlVariables.gstrSelectedAttribute = "";
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			if (optCustomer.Checked)
			{
				stringBuilder.AppendLine("SELECT  tblDefShops.shop_id [Shop ID],'[' + tblDefShops.shop_code + '] ' + tblDefShops.shop_name [Shop],");
				stringBuilder.AppendLine(" tblDefShops.ShopMembershipcode + '-' + right(replicate('0',6) + convert(nvarchar(6),tblmemberinfo.member_no),6)  + '-'+  CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no)     ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as [Member No]");
				stringBuilder.AppendLine(",tblMemberInfo.member_id [Customer ID],tblMemberInfo.member_name [Customer Name],ISNULL(tblMemberInfo.credit_limit,0) [Credit Limit],SUM(tblSalesLineItems.qty) [Qty],");
				stringBuilder.AppendLine("SUM((tblSalesLineItems.Unit_price * tblSalesLineItems.qty-((ISNULL(tblSalesLineItems.product_discount_amount,0) * tblSalesLineItems.qty)+(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) -ISNULL(tblSalesLineItems.product_adj_Discount,0)+ISNULL(tblSalesLineItems.product_mkt_Discount,0))) ) [Total Sale],");
				stringBuilder.AppendLine("SUM(ISNULL(tblSalesLineItems.avg_cost,0)* tblSalesLineItems.qty) [Total Cost],");
				stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - sum((tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ) Else ");
				stringBuilder.AppendLine(" sum( (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0))  + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -sum( (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ) End as [Gross Margin], ");
				stringBuilder.AppendLine("Case SUM(ISNULL(tblSalesLineItems.avg_cost,0)* tblSalesLineItems.qty) When 0 then 0 Else ( (sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0))  + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - sum((tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  )) / ");
				stringBuilder.AppendLine("NullIF(SUM((tblSalesLineItems.Unit_price * tblSalesLineItems.qty-((ISNULL(tblSalesLineItems.product_discount_amount,0) * tblSalesLineItems.qty)+(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) -ISNULL(tblSalesLineItems.product_adj_Discount,0) +ISNULL(tblSalesLineItems.product_mkt_Discount,0))) ),0)) * 100 End [Profit %], ");
				stringBuilder.AppendLine("(SUM((tblSalesLineItems.Unit_price-(ISNULL(tblSalesLineItems.product_discount_amount,0)+ISNULL(tblSalesLineItems.mem_discount_amount,0)-ISNULL(tblSalesLineItems.product_adj_Discount,0)+ISNULL(tblSalesLineItems.product_mkt_Discount,0))) * tblSalesLineItems.qty)-SUM(ISNULL(tblSalesLineItems.avg_cost,0)*tblSalesLineItems.qty)) /");
				stringBuilder.AppendLine("nullif((SELECT  SUM((tblSalesLineItems.Unit_price-(ISNULL(tblSalesLineItems.product_discount_amount,0)+ISNULL(tblSalesLineItems.mem_discount_amount,0)-ISNULL(tblSalesLineItems.product_adj_Discount,0)+ISNULL(tblSalesLineItems.product_mkt_Discount,0))) * tblSalesLineItems.qty)-SUM(ISNULL(tblSalesLineItems.avg_cost,0)*tblSalesLineItems.qty)");
				stringBuilder.AppendLine("FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id And tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id And tblSales.shop_id = tblMemberInfo.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tbldefProductPrice ON tbldefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN ");
				stringBuilder.AppendLine("tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id Where LEFT(CONVERT(varchar,  sale_date, 120), 10) >= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And  LEFT(CONVERT(varchar, sale_date, 120), 10) <= '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
				if (!chkAllCustomer.Checked)
				{
					stringBuilder.AppendLine(" And tblMemberInfo.member_id Between " + UiCustomerFrom.CustomerID + " And " + UiCustomerTo.CustomerID);
					stringBuilder.AppendLine(" And tblsales.membershopid Between " + UiCustomerFrom.SelectedCustomerShopID + " And " + UiCustomerTo.SelectedCustomerShopID);
				}
				stringBuilder.AppendLine(" And " + ctrlProductSelection.WhereString + " ),0) * 100 [Share %] ");
				stringBuilder.Replace("And tblDefProductPrice.end_date Is Null", "");
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine("FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id And tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN ");
				stringBuilder.AppendLine("tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id And tblSales.membershopid = tblMemberInfo.shop_id INNER JOIN ");
				stringBuilder.AppendLine("tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tbldefProductPrice ON tbldefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN ");
				stringBuilder.AppendLine("tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id ");
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine("Where LEFT(CONVERT(varchar,  sale_date, 120), 10) >= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And LEFT(CONVERT(varchar, sale_date, 120), 10) <= '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
				if (!chkAllCustomer.Checked)
				{
					stringBuilder.AppendLine(" And tblMemberInfo.member_id Between " + UiCustomerFrom.CustomerID + " And " + UiCustomerTo.CustomerID);
					stringBuilder.AppendLine(" And tblsales.membershopid Between " + UiCustomerFrom.SelectedCustomerShopID + " And " + UiCustomerTo.SelectedCustomerShopID);
				}
				stringBuilder.AppendLine(" And " + ctrlProductSelection.WhereString);
				stringBuilder.AppendLine(" GROUP BY tblMemberInfo.member_no,tblMemberInfo.card_duplicate_no,tblDefShops.ShopMembershipcode,tblMemberInfo.member_name,tblMemberInfo.member_id,tblMemberInfo.credit_limit,tblDefShops.shop_code,tblDefShops.shop_name,tblDefShops.shop_id ,tblSales.ShowTagPrice");
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				grdAllRecords.DataMember = null;
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("SELECT tblDefShops.shop_id,tblMemberInfo.member_id,tblDefProducts.Product_number [Product No],tblProductItem.Product_Item_ID [Product Item ID],");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code [Product Code],");
				}
				else
				{
					stringBuilder.AppendLine(" tblDefProducts.Product_number [Product Code],");
				}
				stringBuilder.AppendLine("tblDefProducts.item_name [Product Name],tblDefCombinitions.field_name [Color],tblDefSizes.field_name [Size],SUM(tblSalesLineItems.qty) [Qty],");
				stringBuilder.AppendLine("SUM((tblSalesLineItems.Unit_price*tblSalesLineItems.qty-((ISNULL(tblSalesLineItems.product_discount_amount,0)*tblSalesLineItems.qty)+(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) -ISNULL(tblSalesLineItems.product_adj_Discount,0)+ISNULL(tblSalesLineItems.product_mkt_Discount,0)))) [Total Sale],");
				stringBuilder.AppendLine("SUM(ISNULL(tblSalesLineItems.avg_cost, 0) * tblSalesLineItems.qty) AS [Total Cost],");
				stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - sum((tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ) Else ");
				stringBuilder.AppendLine(" sum( (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0))  + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -sum( (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ) End as [Gross Margin] ");
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine("FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id And tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN ");
				stringBuilder.AppendLine("tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id And tblSales.membershopid = tblMemberInfo.shop_id INNER JOIN tblProductItem ON ");
				stringBuilder.AppendLine("tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tbldefProductPrice ON tbldefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN ");
				stringBuilder.AppendLine("tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder.AppendLine("Where LEFT(CONVERT(varchar, sale_date, 120), 10) >= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And  LEFT(CONVERT(varchar, sale_date, 120), 10) <= '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'");
				if (!chkAllCustomer.Checked)
				{
					stringBuilder.AppendLine(" And tblMemberInfo.member_id >= " + UiCustomerFrom.CustomerID + " And tblMemberInfo.member_id <= " + UiCustomerTo.CustomerID);
					stringBuilder.AppendLine(" And tblsales.membershopid Between " + UiCustomerFrom.SelectedCustomerShopID + " And " + UiCustomerTo.SelectedCustomerShopID);
				}
				stringBuilder.AppendLine(" And " + ctrlProductSelection.WhereString);
				stringBuilder.AppendLine("GROUP BY tblDefShops.shop_id,tblMemberInfo.member_id,tblDefProducts.Product_number,tblProductItem.Product_Item_ID,tblDefProducts.item_name,tblDefCombinitions.field_name,tblDefSizes.field_name, tblsales.membershopid , tblSales.ShowTagPrice, ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ");
					stringBuilder.AppendLine(" Order By tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ");
				}
				else
				{
					stringBuilder.AppendLine("tblDefProducts.Product_number order By product_number");
				}
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable2 = new DALReports().GetDataTable(stringBuilder.ToString());
				Application.DoEvents();
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable2 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable2, "Product Item ID", ModUtlVariables.gstrSelectedAttribute);
					dataTable2.Columns.Remove("Product Item ID");
				}
				else
				{
					dataTable2.Columns.Remove("Product Item ID");
				}
				DataSet dataSet = new DataSet("CustProfitDetailDataSet");
				dataSet.Tables.Add(dataTable);
				dataTable.TableName = "Customer";
				dataSet.Tables.Add(dataTable2);
				dataTable2.TableName = "Product Detail";
				DataColumn[] parentColumns = new DataColumn[2]
				{
					dataTable.Columns["Shop ID"],
					dataTable.Columns["Customer ID"]
				};
				DataColumn[] childColumns = new DataColumn[2]
				{
					dataTable2.Columns["shop_id"],
					dataTable2.Columns["member_id"]
				};
				Application.DoEvents();
				Application.DoEvents();
				dataSet.Relations.Add("Sale", parentColumns, childColumns);
				grdAllRecords.DataSource = dataSet;
				grdAllRecords.DataMember = dataSet.Tables[0].TableName;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				if (dataTable != null)
				{
					if (dataTable.Rows.Count > 0)
					{
						TabSTRDetail.SelectTab(TabPgResult);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ApplyGridSettings();
						Application.DoEvents();
						UiCtrlGridBar.txtGridTitle.Text = string.Format("Customer Profitability Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					}
				}
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT tblDefShops.shop_id,tblMemberInfo.member_id, tblMemberInfo.member_name [Customer Name],");
			stringBuilder.AppendLine(" tblDefShops.ShopMembershipcode + '-' + right(replicate('0',6) + convert(nvarchar(6),tblmemberinfo.member_no),6)  + '-'+  CASE WHEN tblMemberInfo.card_duplicate_no < 10 THEN '0' + CONVERT(varchar(20),tblMemberInfo.card_duplicate_no)     ELSE CONVERT(varchar(20), tblMemberInfo.card_duplicate_no) END as [Member No]");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(",tblDefProducts.Product_number [Product No],tblProductItem.Product_Item_ID [Product Item ID],tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code [Product Code],");
			}
			else
			{
				stringBuilder.AppendLine(",tblDefProducts.Product_number [Product No],tblProductItem.Product_Item_ID [Product Item ID], tblDefProducts.Product_number [Product Code],");
			}
			stringBuilder.AppendLine("tblDefProducts.item_name [Product Name],tblDefCombinitions.field_name [Color],tblDefSizes.field_name [Size],SUM(tblSalesLineItems.qty) [Qty],");
			stringBuilder.AppendLine("SUM((tblSalesLineItems.Unit_price*tblSalesLineItems.qty-((ISNULL(tblSalesLineItems.product_discount_amount,0)*tblSalesLineItems.qty)+(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))-ISNULL(tblSalesLineItems.product_adj_Discount,0)+ISNULL(tblSalesLineItems.product_mkt_Discount,0)))) [Total Sale],");
			stringBuilder.AppendLine("SUM(ISNULL(tblSalesLineItems.avg_cost, 0) * tblSalesLineItems.qty) AS [Total Cost],");
			stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0)=0 then sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - sum((tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ) Else ");
			stringBuilder.AppendLine(" sum( (tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0))  + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0))) -sum( (tblSalesLineItems.qty * tblSalesLineItems.avg_Cost)  ) End as [Gross Margin] ");
			Application.DoEvents();
			Application.DoEvents();
			stringBuilder.AppendLine("FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id And tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN ");
			stringBuilder.AppendLine("tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id And tblSales.membershopid = tblMemberInfo.shop_id INNER JOIN tblProductItem ON ");
			stringBuilder.AppendLine("tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
			stringBuilder.AppendLine(" tbldefProductPrice ON tbldefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefShops ON tblMemberInfo.shop_id = tblDefShops.shop_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
			stringBuilder.AppendLine("Where ( LEFT(CONVERT(varchar, sale_date, 120), 10) >= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' And LEFT(CONVERT(varchar, sale_date, 120), 10) <= '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "' )");
			if (!chkAllCustomer.Checked)
			{
				stringBuilder.AppendLine(" And tblMemberInfo.member_id >= " + UiCustomerFrom.CustomerID + " And tblMemberInfo.member_id <= " + UiCustomerTo.CustomerID);
				stringBuilder.AppendLine(" And tblsales.membershopid >= " + UiCustomerFrom.SelectedCustomerShopID + " And tblsales.membershopid <= " + UiCustomerTo.SelectedCustomerShopID);
			}
			stringBuilder.AppendLine(" And " + ctrlProductSelection.WhereString);
			stringBuilder.AppendLine("GROUP BY tblDefShops.shop_id,tblDefShops.ShopMembershipCode,tblMemberInfo.card_duplicate_no,tblMemberInfo.member_id,tblDefProducts.Product_number,tblProductItem.Product_Item_ID,tblDefProducts.item_name,tblDefCombinitions.field_name,tblDefSizes.field_name,tblSales.showtagprice,");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine("tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code , tblMemberInfo.member_name, tblMemberInfo.member_no");
				stringBuilder.AppendLine(" Order By tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ");
			}
			else
			{
				stringBuilder.AppendLine("tblDefProducts.Product_number,  tblMemberInfo.member_name, tblMemberInfo.member_no order By product_number");
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable3 = new DALReports().GetDataTable(stringBuilder.ToString());
			Application.DoEvents();
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable3 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable3, "Product Item ID", ModUtlVariables.gstrSelectedAttribute);
				dataTable3.Columns.Remove("Product Item ID");
			}
			else
			{
				dataTable3.Columns.Remove("Product Item ID");
			}
			Application.DoEvents();
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable3;
			grdAllRecords.RetrieveStructure();
			if (dataTable3 != null)
			{
				if (dataTable3.Rows.Count > 0)
				{
					TabSTRDetail.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					Application.DoEvents();
					UiCtrlGridBar.txtGridTitle.Text = string.Format("Customer Profitability Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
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
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}
}
