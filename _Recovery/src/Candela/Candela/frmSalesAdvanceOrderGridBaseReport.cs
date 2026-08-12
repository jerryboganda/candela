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
public class frmSalesAdvanceOrderGridBaseReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		Shop_id,
		Shop,
		Order_Date,
		ref_no,
		Try_Date,
		Delivery_Date,
		Product_item_ID,
		Product_Code,
		Product_Name,
		Booked_Qty,
		Stock,
		Balance,
		Customer_Name,
		Customer_Address,
		Customer_Contact,
		Ref_Type,
		Status,
		Technical_Detail,
		Total_Amount,
		Balance_Amount,
		Remaining_Balance,
		adjustment_amount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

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

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("rdoDetail")]
	private RadioButton _rdoDetail;

	[AccessedThroughProperty("rdoSummary")]
	private RadioButton _rdoSummary;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtCustomer")]
	private uiCtrlCustomerCode _txtCustomer;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optCancelled")]
	private RadioButton _optCancelled;

	[AccessedThroughProperty("optOpen")]
	private RadioButton _optOpen;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("optClose")]
	private RadioButton _optClose;

	[AccessedThroughProperty("optCompleted")]
	private RadioButton _optCompleted;

	private NameValueCollection mobjControlList;

	private string strQry;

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

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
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

	internal virtual TabControl TabShopSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopSalesReport = value;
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

	internal virtual RadioButton rdoDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDetail = value;
		}
	}

	internal virtual RadioButton rdoSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoSummary_CheckedChanged;
			if (_rdoSummary != null)
			{
				_rdoSummary.CheckedChanged -= value2;
			}
			_rdoSummary = value;
			if (_rdoSummary != null)
			{
				_rdoSummary.CheckedChanged += value2;
			}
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

	internal virtual uiCtrlCustomerCode txtCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomer = value;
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

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual RadioButton optCancelled
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCancelled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCancelled = value;
		}
	}

	internal virtual RadioButton optOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _optOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optOpen = value;
		}
	}

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAll = value;
		}
	}

	internal virtual RadioButton optClose
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optClose = value;
		}
	}

	internal virtual RadioButton optCompleted
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCompleted;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optCompleted = value;
		}
	}

	public frmSalesAdvanceOrderGridBaseReport()
	{
		base.Load += frmSalesAdvanceOrderGridBaseReport_Load;
		base.KeyDown += frmSalesAdvanceOrderGridBaseReport_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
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
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSalesAdvanceOrderGridBaseReport));
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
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
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optCancelled = new System.Windows.Forms.RadioButton();
		this.optOpen = new System.Windows.Forms.RadioButton();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optClose = new System.Windows.Forms.RadioButton();
		this.txtCustomer = new Candela.uiCtrlCustomerCode();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.rdoDetail = new System.Windows.Forms.RadioButton();
		this.rdoSummary = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.lblTitle = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.optCompleted = new System.Windows.Forms.RadioButton();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		System.Drawing.Point location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		System.Drawing.Size size = new System.Drawing.Size(999, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(148, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(9, 13);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(308, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(168, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(134, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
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
		location = new System.Drawing.Point(1, 558);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 16;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.ToolTip1.SetToolTip(this.btnExit, "Exit");
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(778, 456);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.ToolTip1.SetToolTip(this.btnGenerateReport, "Generate Report");
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(1, 35);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		size = new System.Drawing.Size(1025, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 15;
		this.TabPgCriteria.Controls.Add(this.GroupBox6);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1017, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.GroupBox12);
		this.GroupBox6.Controls.Add(this.txtCustomer);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(5, 75);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(767, 54);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 19;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Customer";
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optCompleted);
		this.GroupBox12.Controls.Add(this.optCancelled);
		this.GroupBox12.Controls.Add(this.optOpen);
		this.GroupBox12.Controls.Add(this.optAll);
		this.GroupBox12.Controls.Add(this.optClose);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox12;
		location = new System.Drawing.Point(303, 8);
		groupBox5.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox12;
		size = new System.Drawing.Size(456, 40);
		groupBox6.Size = size;
		this.GroupBox12.TabIndex = 19;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Customer Order's Status";
		System.Windows.Forms.RadioButton radioButton = this.optCancelled;
		location = new System.Drawing.Point(222, 11);
		radioButton.Location = location;
		this.optCancelled.Name = "optCancelled";
		System.Windows.Forms.RadioButton radioButton2 = this.optCancelled;
		size = new System.Drawing.Size(75, 24);
		radioButton2.Size = size;
		this.optCancelled.TabIndex = 3;
		this.optCancelled.Text = "Cancelled";
		this.optCancelled.UseVisualStyleBackColor = true;
		this.optOpen.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optOpen;
		location = new System.Drawing.Point(19, 11);
		radioButton3.Location = location;
		this.optOpen.Name = "optOpen";
		System.Windows.Forms.RadioButton radioButton4 = this.optOpen;
		size = new System.Drawing.Size(100, 24);
		radioButton4.Size = size;
		this.optOpen.TabIndex = 0;
		this.optOpen.TabStop = true;
		this.optOpen.Text = "Not Delivered";
		this.optOpen.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optAll;
		location = new System.Drawing.Point(411, 11);
		radioButton5.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton6 = this.optAll;
		size = new System.Drawing.Size(36, 24);
		radioButton6.Size = size;
		this.optAll.TabIndex = 2;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optClose;
		location = new System.Drawing.Point(127, 11);
		radioButton7.Location = location;
		this.optClose.Name = "optClose";
		System.Windows.Forms.RadioButton radioButton8 = this.optClose;
		size = new System.Drawing.Size(94, 24);
		radioButton8.Size = size;
		this.optClose.TabIndex = 1;
		this.optClose.Text = "Delivered";
		this.optClose.UseVisualStyleBackColor = true;
		this.txtCustomer.Allow_CreditSale_On_AllShops = "False";
		this.txtCustomer.Alternate_Card_No = null;
		this.txtCustomer.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj = this.txtCustomer;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.txtCustomer.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomer.Card_Status = false;
		this.txtCustomer.CustomerAddress = null;
		this.txtCustomer.CustomerCreditLimit = 0L;
		this.txtCustomer.CustomerID = 0;
		this.txtCustomer.CustomerName = null;
		this.txtCustomer.CustomerTypeID = 0;
		this.txtCustomer.DiscountPercentage = 0.0;
		this.txtCustomer.EnableCustomerCardSecurity = false;
		this.txtCustomer.EnableSecurity = false;
		this.txtCustomer.FilterByShopID = 0;
		this.txtCustomer.HaveEndDate = false;
		this.txtCustomer.HelpKeyPressed = false;
		this.txtCustomer.isCreditAllow = false;
		this.txtCustomer.IsHomeDelivery = false;
		this.txtCustomer.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj2 = this.txtCustomer;
		location = new System.Drawing.Point(15, 23);
		obj2.Location = location;
		this.txtCustomer.Min_PointFor_Redemption = 0;
		this.txtCustomer.Mobile_Network = 0;
		this.txtCustomer.MobilePhone = null;
		this.txtCustomer.Name = "txtCustomer";
		card_Cash_Discount = (this.txtCustomer.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.txtCustomer.Pin_Code = null;
		this.txtCustomer.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.txtCustomer.SelectedCustomerShopID = 0;
		this.txtCustomer.ShowAddCustomer = false;
		this.txtCustomer.ShowOnlyCreditCustomers = false;
		this.txtCustomer.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj3 = this.txtCustomer;
		size = new System.Drawing.Size(260, 20);
		obj3.Size = size;
		this.txtCustomer.TabIndex = 0;
		this.txtCustomer.Tag = null;
		this.txtCustomer.ValidateByIds = false;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox7 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox7.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox8 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox8.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj4 = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj4.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj5 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj5.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(767, 67);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox5.Controls.Add(this.rdoDetail);
		this.GroupBox5.Controls.Add(this.rdoSummary);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox5;
		location = new System.Drawing.Point(532, 13);
		groupBox11.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox5;
		size = new System.Drawing.Size(227, 43);
		groupBox12.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Report Type";
		this.rdoDetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.rdoDetail;
		location = new System.Drawing.Point(126, 17);
		radioButton9.Location = location;
		this.rdoDetail.Name = "rdoDetail";
		System.Windows.Forms.RadioButton radioButton10 = this.rdoDetail;
		size = new System.Drawing.Size(52, 17);
		radioButton10.Size = size;
		this.rdoDetail.TabIndex = 1;
		this.rdoDetail.Text = "Detail";
		this.rdoDetail.UseVisualStyleBackColor = true;
		this.rdoSummary.AutoSize = true;
		this.rdoSummary.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdoSummary;
		location = new System.Drawing.Point(17, 16);
		radioButton11.Location = location;
		this.rdoSummary.Name = "rdoSummary";
		System.Windows.Forms.RadioButton radioButton12 = this.rdoSummary;
		size = new System.Drawing.Size(68, 17);
		radioButton12.Size = size;
		this.rdoSummary.TabIndex = 0;
		this.rdoSummary.TabStop = true;
		this.rdoSummary.Text = "Summary";
		this.rdoSummary.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox7);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(5, 135);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(767, 360);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox7.Controls.Add(this.ctrlProductSelection);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(3, 9);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(762, 345);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 19;
		this.GroupBox7.TabStop = false;
		this.ctrlProductSelection.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj6 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 21);
		obj6.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj7 = this.ctrlProductSelection;
		size = new System.Drawing.Size(750, 309);
		obj7.Size = size;
		this.ctrlProductSelection.TabIndex = 1;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1017, 499);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox17.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox18.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AccessibleName = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.lblTitle;
		location = new System.Drawing.Point(0, 3);
		label3.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label4 = this.lblTitle;
		size = new System.Drawing.Size(558, 24);
		label4.Size = size;
		this.lblTitle.TabIndex = 9;
		this.lblTitle.Tag = "frmSalesAdvanceOrderGridBaseReport";
		this.lblTitle.Text = "C-43 A Customer Orders && Layaway Management Report";
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 17;
		System.Windows.Forms.RadioButton radioButton13 = this.optCompleted;
		location = new System.Drawing.Point(318, 11);
		radioButton13.Location = location;
		this.optCompleted.Name = "optCompleted";
		System.Windows.Forms.RadioButton radioButton14 = this.optCompleted;
		size = new System.Drawing.Size(76, 24);
		radioButton14.Size = size;
		this.optCompleted.TabIndex = 4;
		this.optCompleted.Text = "Completed";
		this.optCompleted.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmSalesAdvanceOrderGridBaseReport";
		this.Text = "C-43 A Customer Orders && Layaway Management Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = true;
			grdAllRecords.RootTable.Columns[3].Visible = true;
			grdAllRecords.RootTable.Columns[18].Visible = true;
			grdAllRecords.RootTable.Columns[21].Visible = true;
			grdAllRecords.RootTable.Columns[19].Visible = true;
			grdAllRecords.RootTable.Columns[20].Visible = true;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (rdoSummary.Checked)
			{
				ShowColoumnsInGrid(visible: false);
			}
			else
			{
				ShowColoumnsInGrid(visible: true);
			}
			GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
			gridEXGroup.GroupPrefix = string.Empty;
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
			grdAllRecords.RootTable.Columns[1].HideWhenGrouped = InheritableBoolean.True;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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

	public void ShowColoumnsInGrid(bool visible)
	{
		try
		{
			grdAllRecords.RootTable.Columns[3].Visible = true;
			grdAllRecords.RootTable.Columns[18].Visible = true;
			grdAllRecords.RootTable.Columns[19].Visible = true;
			grdAllRecords.RootTable.Columns[20].Visible = true;
			grdAllRecords.RootTable.Columns[16].Visible = true;
			grdAllRecords.RootTable.Columns[21].Visible = true;
			grdAllRecords.RootTable.Columns[2].Visible = visible;
			grdAllRecords.RootTable.Columns[4].Visible = visible;
			grdAllRecords.RootTable.Columns[5].Visible = visible;
			grdAllRecords.RootTable.Columns[12].Visible = visible;
			grdAllRecords.RootTable.Columns[13].Visible = visible;
			grdAllRecords.RootTable.Columns[14].Visible = visible;
			grdAllRecords.RootTable.Columns[15].Visible = visible;
			grdAllRecords.RootTable.Columns[17].Visible = visible;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].Visible = false;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[10].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			if (visible)
			{
				grdAllRecords.RootTable.Columns[3].FormatString = "";
				grdAllRecords.RootTable.Columns[2].FormatString = "";
				grdAllRecords.RootTable.Columns[4].FormatString = "";
				grdAllRecords.RootTable.Columns[5].FormatString = "";
				grdAllRecords.RootTable.Columns[12].FormatString = "";
				grdAllRecords.RootTable.Columns[13].FormatString = "";
				grdAllRecords.RootTable.Columns[14].FormatString = "";
				grdAllRecords.RootTable.Columns[15].FormatString = "";
				grdAllRecords.RootTable.Columns[16].FormatString = "";
				grdAllRecords.RootTable.Columns[17].FormatString = "";
				grdAllRecords.RootTable.Columns[18].FormatString = "";
				grdAllRecords.RootTable.Columns[19].FormatString = "";
				grdAllRecords.RootTable.Columns[20].FormatString = "";
				grdAllRecords.RootTable.Columns[21].FormatString = "";
				grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEXColumnSet gridEXColumnSet = grdAllRecords.RootTable.ColumnSets.Add();
				gridEXColumnSet.Caption = "Master Information";
				gridEXColumnSet.ColumnCount = 22;
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[0], 0, 0);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[1], 0, 1);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[2], 0, 2);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[3], 0, 3);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[4], 0, 4);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[5], 0, 5);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[6], 0, 6);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[7], 0, 7);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[8], 0, 8);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[9], 0, 9);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[10], 0, 10);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[11], 0, 11);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[12], 0, 12);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[13], 0, 13);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[14], 0, 14);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[15], 0, 15);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[16], 0, 16);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[17], 0, 17);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[18], 0, 18);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[19], 0, 19);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[20], 0, 20);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[21], 0, 21);
				gridEXColumnSet.HeaderAlignment = TextAlignment.Center;
				gridEXColumnSet.HeaderStyle.FontBold = Janus.Windows.GridEX.TriState.True;
				gridEXColumnSet = grdAllRecords.RootTable.ColumnSets.Add();
				gridEXColumnSet.Caption = "Detail Information";
				gridEXColumnSet.ColumnCount = 22;
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[0], 0, 0);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[1], 0, 1);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[2], 0, 2);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[3], 0, 3);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[4], 0, 4);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[5], 0, 5);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[6], 0, 6);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[7], 0, 7);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[8], 0, 8);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[9], 0, 9);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[10], 0, 10);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[11], 0, 11);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[12], 0, 12);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[13], 0, 13);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[14], 0, 14);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[15], 0, 15);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[16], 0, 16);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[17], 0, 17);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[18], 0, 18);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[19], 0, 19);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[20], 0, 20);
				gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[21], 0, 21);
				gridEXColumnSet.HeaderAlignment = TextAlignment.Center;
				gridEXColumnSet.HeaderStyle.FontBold = Janus.Windows.GridEX.TriState.True;
				grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[3].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[5].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[12].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[13].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[14].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[15].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[16].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[18].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[19].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[20].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[21].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[17].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[9].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.ChildTables[0].Columns[10].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.ChildTables[0].Columns[11].TextAlignment = TextAlignment.Far;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			if (!rdoSummary.Checked && ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.Focus();
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				if (ctrlProductSelection.lstLineItems.ListItem.Items.Count > 0)
				{
					ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
				}
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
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
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			ModUtlVariables.gstrSelectedAttribute = "";
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			DataTable dataTable = default(DataTable);
			if (rdoDetail.Checked)
			{
				stringBuilder.AppendLine("select Distinct 0 as shop_id, tbldefshops.Shop_Name [Shop], tblSalesAdvanceOrders.sale_date as [Order Date],tblSalesAdvanceOrders.invoice_no as [Ref No], tblSalesAdvanceOrders.Try_Date as [Try Date], tblSalesAdvanceOrders.delivery_Date as [Delivery Date],0 as Product_item_id,'' [Product Code], '' [Product],0 [Booked Qty], 0 [Stock], 0 [Balance],tblSalesAdvanceOrders.cust_name as [Customer],tblSalesAdvanceOrders.customer_address as [Customer Address],tblSalesAdvanceOrders.customer_contact_no as [Customer Contact], tblSalesAdvanceOrders.ref_type as [Ref Type],tblSalesAdvanceOrders.status as [Status], tblSalesAdvanceOrders.SaleOrderTechnicalDetail  as [Technical Detail],isnull(tblSalesAdvanceOrders.NT_amount,0) as [Total Amount],  isnull(tblSalesAdvanceOrders.AmountPaid,0)  as  [Amount Paid] , isnull(tblSalesAdvanceOrders.NT_amount, 0 ) - isnull(tblSalesAdvanceOrders.amountpaid, 0) as [Remaining Balance],  isnull(tblSalesAdvanceOrders.adjustment_amount,0) as [Adjustment Amount]");
				stringBuilder.AppendLine(",(CASE When tblSalesAdvanceOrders.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSalesAdvanceOrders.credit_card_id, 0) > 0 THEN 'Credit Card' ");
				stringBuilder.AppendLine("when isnull(tblSalesAdvanceOrders.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP]  from tblSalesAdvanceOrders");
				stringBuilder.AppendLine(" inner join tbldefshops on tblSalesAdvanceOrders.shop_id = tbldefshops.shop_id ");
				stringBuilder.AppendLine("  inner join tblsaleslineitemsadvanceorders I On I.Sale_id = tblSalesAdvanceOrders.Sale_id and I.Shop_Id = tblSalesAdvanceOrders.Shop_Id ");
				stringBuilder.AppendLine(" inner join tblProductItem  on tblProductItem.Product_item_id = I.Product_Item_Id  ");
				stringBuilder.AppendLine("  inner join tblDefProducts  on tblProductItem.Product_id = tblDefProducts.Product_id  ");
				stringBuilder.AppendLine(" Inner join tbldefLineItems ON tbldefLineItems.line_item_id = tbldefProducts.line_item_id  ");
				stringBuilder.AppendLine(" Where " + ctrlProductSelection.WhereString + " And ");
				stringBuilder = stringBuilder.Replace("AND tblDefProductPrice.end_date Is Null", " ");
				stringBuilder.AppendLine(" tblSalesAdvanceOrders.sale_date between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "' ");
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("and  tblSalesAdvanceOrders.shop_id in ( " + lstShopInfo.SelectedIDs + ")  ");
				}
				if (optOpen.Checked)
				{
					stringBuilder.AppendLine("and tblSalesAdvanceOrders.Status = 'Open'");
				}
				else if (optClose.Checked)
				{
					stringBuilder.AppendLine("and  tblSalesAdvanceOrders.Status = 'Delivered'");
				}
				else if (optCancelled.Checked)
				{
					stringBuilder.AppendLine("and  tblSalesAdvanceOrders.Status = 'Cancelled'");
				}
				else if (optCompleted.Checked)
				{
					stringBuilder.AppendLine("and  tblSalesAdvanceOrders.Status = 'Completed'");
				}
				if (txtCustomer.CustomerID > 0)
				{
					stringBuilder.AppendLine("and  tblSalesAdvanceOrders.member_Id = " + Conversions.ToString(txtCustomer.CustomerID) + " ");
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				stringBuilder.Clear();
			}
			if (rdoSummary.Checked)
			{
				stringBuilder.AppendLine(" SELECT  tblDefShops.shop_id, tblDefShops.shop_name [Shop], tblSalesAdvanceOrders.sale_date as [Order Date],tblSalesAdvanceOrders.invoice_no as [Ref No], tblSalesAdvanceOrders.Try_Date as [Try Date], tblSalesAdvanceOrders.delivery_Date as [Delivery Date],0 as Product_item_id,'' [Product Code], '' [Product],0 [Booked Qty], 0 [Stock], 0 [Balance], tblSalesAdvanceOrders.cust_name as [Customer],tblSalesAdvanceOrders.customer_address as [Customer Address],tblSalesAdvanceOrders.customer_contact_no as [Customer Contact], tblSalesAdvanceOrders.ref_type as [Ref Type],tblSalesAdvanceOrders.status as [Status], tblSalesAdvanceOrders.SaleOrderTechnicalDetail as [Technical Detail],isnull(tblSalesAdvanceOrders.NT_amount,0) as [Total Amount],  isnull(tblSalesAdvanceOrders.AmountPaid,0)  as [Amount Paid] , isnull(tblSalesAdvanceOrders.NT_amount, 0 ) - isnull(tblSalesAdvanceOrders.amountpaid, 0) as [Remaining Balance],  isnull(tblSalesAdvanceOrders.adjustment_amount,0) as [Adjustment Amount] ");
				stringBuilder.AppendLine(",(CASE When tblSalesAdvanceOrders.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSalesAdvanceOrders.credit_card_id, 0) > 0 THEN 'Credit Card' ");
				stringBuilder.AppendLine("when isnull(tblSalesAdvanceOrders.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP] ");
			}
			else
			{
				stringBuilder.AppendLine(" SELECT  tblDefShops.shop_id, tblDefShops.shop_name [Shop], tblSalesAdvanceOrders.sale_date as [Order Date],tblSalesAdvanceOrders.invoice_no as [Ref No], tblSalesAdvanceOrders.Try_Date as [Try Date], tblSalesAdvanceOrders.delivery_Date as [Delivery Date],tblProductItem.Product_item_id, tblDefProducts.Product_Code [Product Code], tblDefProducts.Item_name [Product],I.Qty [Booked Qty], 0.0 [Stock], 0.0 [Balance], tblSalesAdvanceOrders.cust_name as [Customer], tblSalesAdvanceOrders.customer_address as [Customer Address],tblSalesAdvanceOrders.customer_contact_no as [Customer Contact], tblSalesAdvanceOrders.ref_type as [Ref Type],tblSalesAdvanceOrders.status as [Status], tblSalesAdvanceOrders.SaleOrderTechnicalDetail as [Technical Detail],isnull(tblSalesAdvanceOrders.NT_amount,0) as [Total Amount],  isnull(tblSalesAdvanceOrders.AmountPaid,0)  as [Amount Paid] , isnull(tblSalesAdvanceOrders.NT_amount, 0 ) - isnull(tblSalesAdvanceOrders.amountpaid, 0) as [Remaining Balance],  isnull(tblSalesAdvanceOrders.adjustment_amount,0) as [Adjustment Amount] ");
			}
			stringBuilder.AppendLine(" from tblSalesAdvanceOrders  inner join tbldefshops on tblSalesAdvanceOrders.shop_id = tbldefshops.shop_id ");
			if (rdoDetail.Checked)
			{
				stringBuilder.AppendLine(" inner join tblsaleslineitemsadvanceorders I on I.Sale_id = tblSalesAdvanceOrders.Sale_id and I.Shop_Id = tblSalesAdvanceOrders.Shop_Id ");
				stringBuilder.AppendLine(" inner join tblProductItem  on tblProductItem.Product_item_id = I.Product_Item_Id ");
				stringBuilder.AppendLine(" inner join tblDefProducts  on tblProductItem.Product_id = tblDefProducts.Product_id ");
			}
			if (rdoSummary.Checked)
			{
				stringBuilder.AppendLine("where tblSalesAdvanceOrders.sale_date between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "' ");
			}
			if (rdoDetail.Checked)
			{
				stringBuilder.AppendLine(" where " + ctrlProductSelection.WhereString + " And ");
				stringBuilder = stringBuilder.Replace("AND tblDefProductPrice.end_date Is Null", " ");
				stringBuilder.AppendLine(" tblSalesAdvanceOrders.sale_date between '" + dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59") + "' ");
			}
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("and  tblSalesAdvanceOrders.shop_id in ( " + lstShopInfo.SelectedIDs + ")  ");
			}
			if (optOpen.Checked)
			{
				stringBuilder.AppendLine("and tblSalesAdvanceOrders.Status = 'Open'");
			}
			else if (optClose.Checked)
			{
				stringBuilder.AppendLine("and  tblSalesAdvanceOrders.Status = 'Delivered'");
			}
			else if (optCancelled.Checked)
			{
				stringBuilder.AppendLine("and  tblSalesAdvanceOrders.Status = 'Cancelled'");
			}
			else if (optCompleted.Checked)
			{
				stringBuilder.AppendLine("and  tblSalesAdvanceOrders.Status = 'Completed'");
			}
			if (txtCustomer.CustomerID > 0)
			{
				stringBuilder.AppendLine("and  tblSalesAdvanceOrders.member_Id = " + Conversions.ToString(txtCustomer.CustomerID) + " ");
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			if (rdoDetail.Checked)
			{
				stringBuilder.Clear();
				stringBuilder.AppendLine("exec SP_Get_ItemClosingBalance_MultipleShops '" + Conversions.ToString(CBOCollectionDAL.GetServerDateTime().Date) + "', '" + lstShopInfo.SelectedIDs + "', " + Conversions.ToString(lstShopInfo.SelectedIDs.Length) + " ,'All' ");
				DataTable dataTable3 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				foreach (DataRow row in dataTable2.Rows)
				{
					DataRow[] array = dataTable3.Select(" Product_item_Id = " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product_item_id"]))) + " AND ShopID = " + Conversions.ToString(Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Shop_id"]))) + " ");
					if (array.Length > 0)
					{
						row["Stock"] = RuntimeHelpers.GetObjectValue(array[0]["ClosingQty"]);
						row["Balance"] = Operators.AddObject(array[0]["ClosingQty"], row["Booked Qty"]);
					}
				}
				DataSet dataSet = new DataSet("SalesAdvanceOrder");
				dataSet.Tables.Add(dataTable);
				dataTable.TableName = "Customer Orders";
				dataSet.Tables.Add(dataTable2);
				DataColumn[] parentColumns = new DataColumn[1] { dataTable.Columns["Ref No"] };
				DataColumn[] childColumns = new DataColumn[1] { dataTable2.Columns["Ref No"] };
				Application.DoEvents();
				dataSet.Relations.Add("Advance Order", parentColumns, childColumns, createConstraints: false);
				Application.DoEvents();
				grdAllRecords.DataSource = dataSet;
				grdAllRecords.DataMember = dataSet.Tables[0].TableName;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				if (dataTable != null)
				{
					if (dataTable.Rows.Count > 0)
					{
						TabShopSalesReport.SelectTab(TabPgResult);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ApplyGridSettings();
						UiCtrlGridBar1.txtGridTitle.Text = string.Format("Customer Orders & Layaway Management Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					}
				}
				return;
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable2;
			grdAllRecords.RetrieveStructure();
			if (dataTable2 != null)
			{
				if (dataTable2.Rows.Count > 0)
				{
					TabShopSalesReport.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Customer Orders & Layaway Management Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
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

	private void frmSalesAdvanceOrderGridBaseReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			lstShopInfo.ConfigureControl();
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.Visible = false;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Console.WriteLine(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmSalesAdvanceOrderGridBaseReport_KeyDown(object sender, KeyEventArgs e)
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

	private void rdoSummary_CheckedChanged(object sender, EventArgs e)
	{
		if (rdoSummary.Checked)
		{
			ctrlProductSelection.Visible = false;
			return;
		}
		ctrlProductSelection.Visible = true;
		if (ctrlProductSelection.lstLineItems.ListItem.Items.Count > 0)
		{
			ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
		}
	}
}
