using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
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
public class rptProductSpecificationsReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGrid
	{
		LineItem,
		ProductCode,
		ProductName,
		Size,
		Color,
		Category,
		SubCategory,
		Gender,
		Season,
		ProductGroup,
		AgeGroup,
		Pieces,
		CreationDate,
		Design,
		Status,
		AverageCost,
		RetailPrice,
		PurchaseTax,
		AppliedAt,
		SalesTax,
		SalesTaxType,
		LifeType,
		PurchaseType,
		ManufactureType,
		AcquireType,
		Supplier,
		PackaginCode,
		ValuAdditionBy,
		TechnicalDetails,
		SortOrder,
		CostType,
		IsUserDfined,
		OtherCode,
		Unit,
		PurConFactor,
		BarCodePrint,
		HSCode,
		ProductID,
		product_item_id
	}

	private enum EnumGridSummary
	{
		LineItem,
		ProductCode,
		ProductName,
		Category,
		SubCategory,
		Gender,
		Season,
		ProductGroup,
		AgeGroup,
		Pieces,
		CreationDate,
		Design,
		Status,
		AverageCost,
		LifeType,
		PurchaseType,
		ManufactureType,
		AcquireType,
		Supplier,
		PackaginCode,
		ValuAdditionBy,
		TechnicalDetails,
		SortOrder,
		CostType,
		IsUserDfined,
		OtherCode,
		Unit,
		PurConFactor,
		SaleTax,
		TaxAtRetailPrice,
		BarCodePrint,
		HSCode,
		ProductID
	}

	private enum EnumDetail
	{
		product_item_id,
		product_code,
		item_name,
		quantity
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("optSummaryReport")]
	private RadioButton _optSummaryReport;

	[AccessedThroughProperty("optDetailReport")]
	private RadioButton _optDetailReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("btnCrystalPrint")]
	private Button _btnCrystalPrint;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("btnExpCollapse")]
	private Button _btnExpCollapse;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	private NameValueCollection mobjControlList;

	private StringBuilder strQry;

	private int Expand;

	private int fromHelpControl;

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

	internal virtual uiListControl lstLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned -= obj;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned += obj;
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
			RowLoadEventHandler value2 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow += value2;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
			}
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
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
			}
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
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
			}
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
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
			}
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

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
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
			EventHandler value2 = optSummaryReport_CheckedChanged;
			if (_optSummaryReport != null)
			{
				_optSummaryReport.CheckedChanged -= value2;
			}
			_optSummaryReport = value;
			if (_optSummaryReport != null)
			{
				_optSummaryReport.CheckedChanged += value2;
			}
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
			EventHandler value2 = optDetailReport_CheckedChanged;
			if (_optDetailReport != null)
			{
				_optDetailReport.CheckedChanged -= value2;
			}
			_optDetailReport = value;
			if (_optDetailReport != null)
			{
				_optDetailReport.CheckedChanged += value2;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual Button btnCrystalPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCrystalPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnCrystalPrint != null)
			{
				_btnCrystalPrint.Click -= value2;
			}
			_btnCrystalPrint = value;
			if (_btnCrystalPrint != null)
			{
				_btnCrystalPrint.Click += value2;
			}
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual Button btnExpCollapse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExpCollapse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExpCollapse_Click;
			if (_btnExpCollapse != null)
			{
				_btnExpCollapse.Click -= value2;
			}
			_btnExpCollapse = value;
			if (_btnExpCollapse != null)
			{
				_btnExpCollapse.Click += value2;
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

	public rptProductSpecificationsReport()
	{
		base.Leave += rptProductSpecificationsReport_Leave;
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.Resize += frmShopSalesReport_Resize;
		__ENCAddToList(this);
		Expand = 0;
		fromHelpControl = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptProductSpecificationsReport));
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.optSummaryReport = new System.Windows.Forms.RadioButton();
		this.optDetailReport = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.btnSearch = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnCrystalPrint = new System.Windows.Forms.Button();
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
		this.Panel4 = new System.Windows.Forms.Panel();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.btnExpCollapse = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lstLineItems = new Candela.uiListControl();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(478, 24);
		label2.Size = size;
		this.Label2.TabIndex = 10;
		this.Label2.Text = "G-03 Product Specifications Report";
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.GroupBox4);
		this.Panel1.Controls.Add(this.GroupBox3);
		this.Panel1.Controls.Add(this.GroupBox2);
		this.Panel1.Controls.Add(this.GroupBox1);
		this.Panel1.Controls.Add(this.lstLineItems);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(6, 36);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(315, 518);
		panel2.Size = size;
		this.Panel1.TabIndex = 11;
		this.GroupBox3.Controls.Add(this.UiCtrlProductCode1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(5, 462);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(304, 48);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 6;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Select Product";
		this.GroupBox2.Controls.Add(this.optSummaryReport);
		this.GroupBox2.Controls.Add(this.optDetailReport);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(6, 332);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(304, 89);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 5;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton = this.optSummaryReport;
		location = new System.Drawing.Point(53, 49);
		radioButton.Location = location;
		this.optSummaryReport.Name = "optSummaryReport";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummaryReport;
		size = new System.Drawing.Size(176, 33);
		radioButton2.Size = size;
		this.optSummaryReport.TabIndex = 1;
		this.optSummaryReport.Text = "Summary Report";
		this.optSummaryReport.UseVisualStyleBackColor = true;
		this.optDetailReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optDetailReport;
		location = new System.Drawing.Point(53, 17);
		radioButton3.Location = location;
		this.optDetailReport.Name = "optDetailReport";
		System.Windows.Forms.RadioButton radioButton4 = this.optDetailReport;
		size = new System.Drawing.Size(175, 34);
		radioButton4.Size = size;
		this.optDetailReport.TabIndex = 0;
		this.optDetailReport.TabStop = true;
		this.optDetailReport.Text = "Detail Report";
		this.optDetailReport.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnRefresh);
		this.GroupBox1.Controls.Add(this.btnSearch);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(8, 220);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(304, 106);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Product Info";
		this.btnRefresh.Image = (System.Drawing.Image)resources.GetObject("btnRefresh.Image");
		System.Windows.Forms.Button button = this.btnRefresh;
		location = new System.Drawing.Point(53, 62);
		button.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button2 = this.btnRefresh;
		size = new System.Drawing.Size(174, 32);
		button2.Size = size;
		this.btnRefresh.TabIndex = 1;
		this.btnRefresh.Tag = "HideText";
		this.btnRefresh.UseVisualStyleBackColor = true;
		this.btnSearch.Image = (System.Drawing.Image)resources.GetObject("btnSearch.Image");
		System.Windows.Forms.Button button3 = this.btnSearch;
		location = new System.Drawing.Point(53, 19);
		button3.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button4 = this.btnSearch;
		size = new System.Drawing.Size(174, 32);
		button4.Size = size;
		this.btnSearch.TabIndex = 0;
		this.btnSearch.Tag = "HideText";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(325, 36);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(694, 518);
		panel4.Size = size;
		this.Panel2.TabIndex = 12;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 37);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(687, 476);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel3.Controls.Add(this.btnCrystalPrint);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1021, 50);
		panel7.Size = size;
		this.Panel3.TabIndex = 13;
		System.Windows.Forms.Button button5 = this.btnCrystalPrint;
		location = new System.Drawing.Point(911, 1);
		button5.Location = location;
		this.btnCrystalPrint.Name = "btnCrystalPrint";
		System.Windows.Forms.Button button6 = this.btnCrystalPrint;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCrystalPrint.TabIndex = 10;
		this.btnCrystalPrint.Tag = "HideText";
		this.btnCrystalPrint.Text = " ";
		this.btnCrystalPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.UiCtrlReportTemplate1);
		System.Windows.Forms.Panel panel8 = this.Panel4;
		location = new System.Drawing.Point(775, 7);
		panel8.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel9 = this.Panel4;
		size = new System.Drawing.Size(244, 27);
		panel9.Size = size;
		this.Panel4.TabIndex = 25;
		this.Panel5.Controls.Add(this.Panel4);
		this.Panel5.Controls.Add(this.Panel2);
		this.Panel5.Controls.Add(this.Panel1);
		this.Panel5.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel10 = this.Panel5;
		location = new System.Drawing.Point(2, 2);
		panel10.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel11 = this.Panel5;
		size = new System.Drawing.Size(1017, 549);
		panel11.Size = size;
		this.Panel5.TabIndex = 26;
		System.Windows.Forms.Button button27 = this.btnExpCollapse;
		location = new System.Drawing.Point(46, 13);
		button27.Location = location;
		this.btnExpCollapse.Name = "btnExpCollapse";
		System.Windows.Forms.Button button28 = this.btnExpCollapse;
		size = new System.Drawing.Size(182, 23);
		button28.Size = size;
		this.btnExpCollapse.TabIndex = 7;
		this.btnExpCollapse.Text = "Expand/Collapse All";
		this.btnExpCollapse.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.btnExpCollapse);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(6, 420);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(304, 44);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 8;
		this.GroupBox4.TabStop = false;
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
		location = new System.Drawing.Point(4, 2);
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
		size = new System.Drawing.Size(236, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(690, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 4;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = false;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(47, 19);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(183, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 0;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj = this.lstLineItems;
		location = new System.Drawing.Point(6, 3);
		obj.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = true;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstLineItems;
		size = new System.Drawing.Size(306, 211);
		obj2.Size = size;
		this.lstLineItems.TabIndex = 3;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1026, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel5);
		this.Controls.Add(this.Panel3);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptProductSpecificationsReport";
		this.Text = "G-03 Product Specifications Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.Panel5.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnCrystalPrint.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnCrystalPrint.ImageKey = "Print";
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			if (Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "[Sort Order], Name";
			lstLineItems.ListItem.DisplayMember = dataTable.Columns["Name"].ColumnName;
			lstLineItems.ListItem.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			lstLineItems.ListItem.DataSource = defaultView;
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

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				column.Visible = true;
				column.FormatString = string.Empty;
			}
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[37].Visible = false;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[15].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[15].Visible = false;
			}
			grdAllRecords.RootTable.Columns[38].Visible = false;
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			grdAllRecords.RootTable.ChildTables[0].Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void ApplySummaryGridSettings(string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Condition, "Search", TextCompare: false) == 0)
			{
				foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
				{
					column.Visible = true;
					column.FormatString = string.Empty;
				}
				grdAllRecords.RootTable.Columns[28].Visible = false;
				grdAllRecords.RootTable.Columns[29].Visible = false;
				grdAllRecords.RootTable.Columns[32].Visible = false;
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[13].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[13].Visible = false;
				}
				return;
			}
			foreach (GridEXColumn column2 in grdAllRecords.RootTable.Columns)
			{
				column2.Visible = false;
				column2.FormatString = string.Empty;
			}
			grdAllRecords.RootTable.Columns[32].Visible = false;
			grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[1].Visible = true;
			grdAllRecords.RootTable.Columns[2].Visible = true;
			grdAllRecords.RootTable.Columns[3].Visible = true;
			grdAllRecords.RootTable.Columns[4].Visible = true;
			grdAllRecords.RootTable.Columns[12].Visible = true;
			grdAllRecords.RootTable.Columns[31].Visible = true;
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[0].Visible = true;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			if (ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop)
			{
				btnCrystalPrint.Enabled = true;
			}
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
			if (mobjControlList["btnCrystalPrint"] == null)
			{
				btnCrystalPrint.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				lstLineItems.ListItem.Focus();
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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

	private void ShowResult(string strIDs)
	{
		try
		{
			if (IsValidate())
			{
				Cursor = Cursors.WaitCursor;
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Application.DoEvents();
				DataTable records;
				if (optDetailReport.Checked)
				{
					string text = "SELECT tblDefLineItems.field_name as [Line Item], tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name],tbldefsizes.field_name as [Size],tbldefcombinitions.field_name as [Color], tblDefCategory.field_code AS Category, tblDefDefects.field_name AS SubCategory ,cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "], tblDefCalendarSeasons.field_code AS Season, tblDefProductGroups.field_name AS [Product Group], tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "], tblDefProducts.number_of_pieces AS Pieces, tblDefProducts.Creation_Date AS [Creation Date], cboDesignType.Design , case when (tblDefProducts.status = 1) then 'Yes' else 'No' end  AS Active, tblproductitem.Avg_cost_price  AS [Average Cost],ProductPrice.product_price as [Retail Price],  isnull(tbldefproducts.Sale_Tax,0) AS [Purchase Tax] ,  CASE WHEN (tblDefProducts.Tax_At_Retail_Price = 1) THEN 'Retail Price' Else 'Cost Price' END AS [Applied At] ,  tbldefproducts.vat AS [Sales Tax],  CASE WHEN (tblDefProducts.vat_type = '1') THEN 'Value' Else 'Percentage' END AS [Sales Tax Type] ,cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "], cboPurchaseType.[Purchase Type], cboManufactureType.[Manufacture Type] , cboAcquire.[Acquire Type], tblDefSuppliers.field_name AS Supplier, tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "], tblDefProductValueAdditionBy.Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "], tblDefProducts.Technical_details AS [Technical Details], tblDefProducts.sort_order AS [Sort Order], cboCostType.[Cost Type],IsUserDefine as [Is User Define],Other_Code as [Other Code] ,  cboDiscountTypes.field_name AS Unit, tblDefProducts.Pur_Con_factor as [Pur Con Factor] , ISNULL(tblDefProducts.Barcode_Print, 0) as [Barcode Print], tblDefProducts.HSCode as [HS Code], tblDefProducts.Product_ID as [Product ID],convert(int,tblproductitem.product_item_id) as product_item_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id inner join tblproductitem on tblproductitem.product_id=tbldefproducts.product_id LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.Packaging_code_id LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN    cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id  left outer join cboProductGender  on tblDefProducts.Gender = cboProductGender.Product_Gender_ID left outer join cboProductLifeType  on tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Manufacture Type]          FROM          dbo.cboTableCollection AS cboManuType        WHERE      (CboTableName = 'cboProductManufacturedBy')) AS cboManufactureType ON   dbo.tblDefProducts.Manufacture_type = cboManufactureType.CboID  left outer join   (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Acquire Type]        FROM          dbo.cboTableCollection AS cboAcq        WHERE      (CboTableName = 'cboProductAcquireType')) AS cboAcquire ON dbo.tblDefProducts.Acquire_type = cboAcquire.CboID   left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Purchase Type]        FROM          dbo.cboTableCollection AS cboPurType        WHERE      (CboTableName = 'cboProductPurchaseType')) AS cboPurchaseType ON   dbo.tblDefProducts.Purchase_type = cboPurchaseType.CboID   left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Cost Type]        FROM          dbo.cboTableCollection AS cboCost        WHERE      (CboTableName = 'cboCostType')) AS cboCostType ON dbo.tblDefProducts.Cost_Type = cboCostType.CboID left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Design]        FROM          dbo.cboTableCollection AS cboDesign        WHERE      (CboTableName = 'cboDesign')) AS cboDesignType ON dbo.tblDefProducts.Basic_Designed = cboDesignType.CboID left outer join (select product_item_id,product_price from tbldefproductPrice where end_date is null) as ProductPrice on tblproductItem.product_item_id=ProductPrice.product_item_id inner join tbldefsizes on tblproductitem.size_id=tbldefsizes.size_id inner join tbldefcombinitions on tblproductItem.combinition_id=tbldefcombinitions.combinition_id  WHERE tblDefProducts.line_item_id IN( " + strIDs + " ) ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefProducts.item_name";
					Application.DoEvents();
					Application.DoEvents();
					records = new ShopSalesReportDAL().GetRecords(text.ToString());
					string strSql = "select product_item_id_assembly as product_item_id,product_code as [Product Code],item_name as [Product Name],tblDefProductAssembly.quantity as [Quantity] from tblDefProductAssembly  inner join tblproductitem on tblproductitem.product_item_id=tblDefProductAssembly.product_item_ID_part  inner join tbldefproducts on tbldefproducts.product_id=tblproductitem.product_id ";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					dataTable.TableName = "Product Detail";
					DataSet dataSet = new DataSet();
					dataSet.Tables.Add(records);
					dataSet.Tables.Add(dataTable);
					DataColumn[] parentColumns = new DataColumn[1] { records.Columns["product_item_id"] };
					DataColumn[] childColumns = new DataColumn[1] { dataTable.Columns["product_item_id"] };
					dataSet.Relations.Add("Product Detail", parentColumns, childColumns, createConstraints: false);
				}
				else
				{
					string text2 = "SELECT tblDefLineItems.field_name as [Line Item], tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name], tblDefCategory.field_code AS Category, tblDefDefects.field_name AS SubCategory ,cboProductGender.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "], tblDefCalendarSeasons.field_code AS Season, tblDefProductGroups.field_name AS [Product Group], tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "], tblDefProducts.number_of_pieces AS Pieces, tblDefProducts.Creation_Date AS [Creation Date], cboDesignType.Design , case when (tblDefProducts.status = 1) then 'Yes' else 'No' end  AS Active, 0   AS [Average Cost], cboProductLifeType.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "], cboPurchaseType.[Purchase Type], cboManufactureType.[Manufacture Type] , cboAcquire.[Acquire Type], tblDefSuppliers.field_name AS Supplier, tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "], tblDefProductValueAdditionBy.Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "], tblDefProducts.Technical_details AS [Technical Details], tblDefProducts.sort_order AS [Sort Order], cboCostType.[Cost Type],IsUserDefine as [Is User Define],Other_Code as [Other Code] ,  cboDiscountTypes.field_name AS Unit, tblDefProducts.Pur_Con_factor as [Pur Con Factor] ,tblDefProducts.Sale_Tax as [Sale Tax],Tax_At_Retail_Price, ISNULL(tblDefProducts.Barcode_Print, 0) as [Barcode Print], tblDefProducts.HSCode as [HS Code], tblDefProducts.Product_ID as [Product ID] FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.Packaging_code_id LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN    cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id  left outer join cboProductGender  on tblDefProducts.Gender = cboProductGender.Product_Gender_ID left outer join cboProductLifeType  on tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Manufacture Type]          FROM          dbo.cboTableCollection AS cboManuType        WHERE      (CboTableName = 'cboProductManufacturedBy')) AS cboManufactureType ON   dbo.tblDefProducts.Manufacture_type = cboManufactureType.CboID  left outer join   (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Acquire Type]        FROM          dbo.cboTableCollection AS cboAcq        WHERE      (CboTableName = 'cboProductAcquireType')) AS cboAcquire ON dbo.tblDefProducts.Acquire_type = cboAcquire.CboID   left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Purchase Type]        FROM          dbo.cboTableCollection AS cboPurType        WHERE      (CboTableName = 'cboProductPurchaseType')) AS cboPurchaseType ON   dbo.tblDefProducts.Purchase_type = cboPurchaseType.CboID   left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Cost Type]        FROM          dbo.cboTableCollection AS cboCost        WHERE      (CboTableName = 'cboCostType')) AS cboCostType ON dbo.tblDefProducts.Cost_Type = cboCostType.CboID left outer join    (SELECT     CboID, [" + global::Utility.Utility.gstrSystemLanguage + "] AS [Design]        FROM          dbo.cboTableCollection AS cboDesign        WHERE      (CboTableName = 'cboDesign')) AS cboDesignType ON dbo.tblDefProducts.Basic_Designed = cboDesignType.CboID  WHERE tblDefProducts.line_item_id IN( " + strIDs + " ) ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefProducts.item_name";
					records = new ShopSalesReportDAL().GetRecords(text2.ToString());
				}
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = records;
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				Application.DoEvents();
				Application.DoEvents();
				if (optDetailReport.Checked)
				{
					ApplyGridSettings();
				}
				else
				{
					ApplySummaryGridSettings();
				}
				Application.DoEvents();
				UiCtrlGridBar1.txtGridTitle.Text = "Product Specifications Report";
				ModUtlGlobalFunctions.EndProgressBar(this);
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
		}
	}

	private void rptProductSpecificationsReport_Leave(object sender, EventArgs e)
	{
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			SetConfigurationBaseSetting();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.P))
			{
				if (btnCrystalPrint.Enabled)
				{
					EventArgs e2 = new EventArgs();
					btnPrint_Click(btnCrystalPrint, e2);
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstLineItems.Name, TextCompare: false) == 0 && uiListControl2.ListItem.SelectedIndex >= 0)
			{
				ShowResult(e.IDs);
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

	private void optDetailReport_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			fromHelpControl = 0;
			if (optDetailReport.Checked && grdAllRecords.DataSource != null)
			{
				ShowResult(lstLineItems.SelectedIDs);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count <= 0)
			{
				return;
			}
			frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(lstLineItems.SelectedIDs);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
			frmAttributeSelectionHelp2.ShowInTaskbar = false;
			if (frmAttributeSelectionHelp2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			fromHelpControl = 1;
			string text = "SELECT tblDefLineItems.field_name as [Line Item], tblDefProducts.Product_code AS [Product Code], tblDefProducts.item_name AS [Product Name], tblDefCategory.field_code AS Category, tblDefDefects.field_name AS SubCategory ,tblDefProducts.Gender AS [" + global::Utility.Utility.GetSystemConfigurationValue("Product Gender") + "], tblDefCalendarSeasons.field_code AS Season, tblDefProductGroups.field_name AS [Product Group], tblDefAgeGroups.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Age Group") + "], tblDefProducts.number_of_pieces AS Pieces, tblDefProducts.Creation_Date AS [Creation Date], tblDefProducts.Basic_designed AS Design, tblDefProducts.status AS Status, tblproductitem.Avg_cost_price  AS [Average Cost], tblDefProducts.product_life_type AS [" + global::Utility.Utility.GetSystemConfigurationValue("Life Type") + "], tblDefProducts.Purchase_type AS [Purchase Type], tblDefProducts.Manufacture_type AS [Manufacture Type], tblDefProducts.Acquire_type AS [Acquire Type], tblDefSuppliers.field_name AS Supplier, tblDefPackagingCodes.field_name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Packaging Type") + "], tblDefProductValueAdditionBy.Field_Name AS [" + global::Utility.Utility.GetSystemConfigurationValue("Value Addition") + "], tblDefProducts.Technical_details AS [Technical Details], tblDefProducts.sort_order AS [Sort Order], cost_type as CostType ,IsUserDefine,Other_Code ,  cboDiscountTypes.field_name AS Unit, tblDefProducts.Pur_Con_factor ,tblDefProducts.Sale_Tax,Tax_At_Retail_Price, ISNULL(tblDefProducts.Barcode_Print, 0) as Barcode_Print, tblDefProducts.HSCode as [HS Code], tblDefProducts.Product_ID FROM tblDefProducts inner join tblproductitem on tblproductitem.product_id=tbldefproducts.product_id INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id LEFT OUTER JOIN tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_Addition_By_ID LEFT OUTER JOIN tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id LEFT OUTER JOIN tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.Packaging_code_id LEFT OUTER JOIN tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN tblDefSuppliers ON tblDefProducts.supplier_id = tblDefSuppliers.supplier_id LEFT OUTER JOIN tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN tblDefDefects ON  tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN    cboDiscountTypes ON tblDefProducts.Pur_Con_Unit = cboDiscountTypes.discount_type_id ";
			if ((Operators.CompareString(frmAttributeSelectionHelp2.PriceFrom, string.Empty, TextCompare: false) != 0) | (Operators.CompareString(frmAttributeSelectionHelp2.PriceTo, string.Empty, TextCompare: false) != 0))
			{
				text += " Left Outer Inner join tblDefProductPrice on tbldefProducts.Product_ID = tbldefproductPrice.Product_ID";
			}
			text += " WHERE  1 =1 ";
			if (Operators.CompareString(frmAttributeSelectionHelp2.CategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.category_ID " + frmAttributeSelectionHelp2.CategoryNotIn + "  (" + frmAttributeSelectionHelp2.CategoryIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.SubCategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND  tblDefProducts.subcategory_id " + frmAttributeSelectionHelp2.SubCategoryNotIn + "  (" + frmAttributeSelectionHelp2.SubCategoryIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductVar4IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Gender " + frmAttributeSelectionHelp2.ProductVar4NotIn + " (" + frmAttributeSelectionHelp2.ProductVar4IDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductVar3IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.product_life_type " + frmAttributeSelectionHelp2.ProductVar3NotIn + " (" + frmAttributeSelectionHelp2.ProductVar3IDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductGroupIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.product_group_id " + frmAttributeSelectionHelp2.ProductGroupNotIn + " (" + frmAttributeSelectionHelp2.ProductGroupIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductVar1IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.age_groups_id " + frmAttributeSelectionHelp2.ProductVar1NotIn + " (" + frmAttributeSelectionHelp2.ProductVar1IDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductVar5IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Value_Addition_By_ID " + frmAttributeSelectionHelp2.ProductVar5NotIn + " (" + frmAttributeSelectionHelp2.ProductVar5IDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductVar2IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Packaging_code_id " + frmAttributeSelectionHelp2.ProductVar2NotIn + " (" + frmAttributeSelectionHelp2.ProductVar2IDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.CalSeasonIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.calendar_season_id " + frmAttributeSelectionHelp2.CalSeasonNotIn + " (" + frmAttributeSelectionHelp2.CalSeasonIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.SupplierIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.supplier_id " + frmAttributeSelectionHelp2.SupplierNotIn + " (" + frmAttributeSelectionHelp2.SupplierIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.DesignIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Basic_designed  " + frmAttributeSelectionHelp2.SelectedDesignNotIn + " (" + frmAttributeSelectionHelp2.DesignIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.AcquireTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.acquire_type " + frmAttributeSelectionHelp2.AcquireTypeNotIn + " (" + frmAttributeSelectionHelp2.AcquireTypeIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.PurchaseTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Purchase_type " + frmAttributeSelectionHelp2.PurchaseTypeNotIn + " (" + frmAttributeSelectionHelp2.PurchaseTypeIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ManufacturerIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Manufacture_type " + frmAttributeSelectionHelp2.ManufacturerNotIn + " (" + frmAttributeSelectionHelp2.ManufacturerIDs.Trim() + ")";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.CreationDateFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Creation_date >= ' " + frmAttributeSelectionHelp2.CreationDateFrom.Trim() + "'";
			}
			if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(frmAttributeSelectionHelp2.CreationDateTo, null, "Trim", new object[0], null, null, null), string.Empty, TextCompare: false))
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " AND tblDefProducts.Creation_date <= ' ", NewLateBinding.LateGet(frmAttributeSelectionHelp2.CreationDateTo, null, "Trim", new object[0], null, null, null)), "'"));
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.Pieces.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProducts.Number_of_Pieces =  " + frmAttributeSelectionHelp2.Pieces.Trim() + "";
			}
			int num = 0;
			if (Operators.CompareString(frmAttributeSelectionHelp2.PriceFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProductPrice.product_price  >=  '" + frmAttributeSelectionHelp2.PriceFrom.Trim() + "'";
				num = 1;
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.PriceTo.Trim(), string.Empty, TextCompare: false) != 0)
			{
				text = text + " AND tblDefProductPrice.product_price  <=  '" + frmAttributeSelectionHelp2.PriceTo.Trim() + "'";
				num = 1;
			}
			if (num == 1)
			{
				text += " AND tblDefProductPrice.end_date Is Null";
			}
			if (Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus.Trim(), string.Empty, TextCompare: false) != 0)
			{
				if (Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus, "Activated", TextCompare: false) == 0)
				{
					text += " AND tblDefProducts.status  <> 0 ";
				}
				else if (Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus, "Deactivated", TextCompare: false) == 0)
				{
					text += " AND tblDefProducts.status  = 0 ";
				}
			}
			DataTable records = new ShopSalesReportDAL().GetRecords(text);
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = records;
			grdAllRecords.RetrieveStructure();
			ApplySummaryGridSettings("Search");
			UiCtrlGridBar1.txtGridTitle.Text = "Product Specifications Report";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult(lstLineItems.SelectedIDs);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public string FunAddReportCriteria()
	{
		try
		{
			string result = default(string);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			hashtable.Add("ReportPath", "\\Product Reports\\crptProduct.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (optDetailReport.Checked & (fromHelpControl == 0))
			{
				hashtable.Add("@ProductId", RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[37].Value));
				hashtable.Add("@ProdId", RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[37].Value));
				hashtable.Add("AgeGroup", grdAllRecords.RootTable.Columns[10].Caption);
				hashtable.Add("LiftType", grdAllRecords.RootTable.Columns[21].Caption);
				hashtable.Add("PackagingType", grdAllRecords.RootTable.Columns[26].Caption);
				hashtable.Add("Gender", grdAllRecords.RootTable.Columns[7].Caption);
				hashtable.Add("ValueAddition", grdAllRecords.RootTable.Columns[27].Caption);
			}
			else
			{
				hashtable.Add("@ProductId", RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[32].Value));
				hashtable.Add("@ProdId", RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[32].Value));
				hashtable.Add("AgeGroup", grdAllRecords.RootTable.Columns[8].Caption);
				hashtable.Add("LiftType", grdAllRecords.RootTable.Columns[14].Caption);
				hashtable.Add("PackagingType", grdAllRecords.RootTable.Columns[19].Caption);
				hashtable.Add("Gender", grdAllRecords.RootTable.Columns[5].Caption);
				hashtable.Add("ValueAddition", grdAllRecords.RootTable.Columns[20].Caption);
			}
			hashtable.Add("IsCostUser", RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gObjUserInfo.IsCostUser, true, false)));
			if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
			{
				hashtable.Add("ShowSecondaryCost", true);
			}
			else
			{
				hashtable.Add("ShowSecondaryCost", false);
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate() || grdAllRecords.DataSource == null || grdAllRecords.GetRow().RowType == RowType.FilterRow)
			{
				return;
			}
			DALReports dALReports = new DALReports();
			string pOSCode = ModUtlVariables.gObjUserInfo.POSCode;
			string strSql = "DELETE FROM tblTempPOPic Where pos_Code ='" + pOSCode + "'";
			dALReports.ExecuteQuery(strSql);
			string txt = ModUtlVariables.gstrReportPath + "/..\\Images\\products\\";
			txt = funFilterReserveText(txt);
			if (optDetailReport.Checked)
			{
				strSql = "SELECT DISTINCT tblDefProducts.Product_number, '" + txt + "' + tblDefProducts.Product_Thumbnail AS Pic, ";
				strSql += " tblDefProducts.product_id ";
				strSql += " FROM         tblDefProducts ";
				strSql = ((fromHelpControl != 0) ? (strSql + " Where (tblDefProducts.product_id = " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[32].Value))) + ")") : (strSql + " Where (tblDefProducts.product_id = " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[37].Value))) + ")"));
			}
			else
			{
				strSql = "SELECT DISTINCT tblDefProducts.Product_number, '" + txt + "' + tblDefProducts.Product_Thumbnail AS Pic, ";
				strSql += " tblDefProducts.product_id ";
				strSql += " FROM         tblDefProducts ";
				strSql = strSql + " Where (tblDefProducts.product_id = " + Conversions.ToString(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[32].Value))) + ")";
			}
			using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null))
			{
				DataTable dataTable = new DataTable();
				DataColumn column = new DataColumn("Pic", typeof(Image));
				DataColumn column2 = new DataColumn("Product");
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					DataRow dataRow = dataTable.NewRow();
					if (File.Exists(Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader["Pic"])), 0, RuntimeHelpers.GetObjectValue(sqlDataReader["Pic"])))))
					{
						dataRow["Pic"] = Image.FromFile(sqlDataReader["Pic"].ToString());
					}
					dataRow["Product"] = RuntimeHelpers.GetObjectValue(sqlDataReader["Product_number"]);
					dataTable.Rows.Add(dataRow);
				}
				SqlParameter[] array = new SqlParameter[3]
				{
					new SqlParameter("@Code", SqlDbType.Text),
					new SqlParameter("@Pic", SqlDbType.Image),
					new SqlParameter("@POSCode", SqlDbType.Text)
				};
				array[0].Value = RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Product"]);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Pic"])))
				{
					array[1].Value = BMPToBytes((Image)dataTable.Rows[0]["Pic"]);
				}
				else
				{
					array[1].Value = DBNull.Value;
				}
				array[2].Value = pOSCode;
				strSql = "INSERT INTO tblTempPOPic (Product_Code,Product_Pic,Pos_Code) VALUES(@Code,@Pic,@POSCode)";
				dALReports.ExecuteQuery(strSql, "", array);
			}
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		checked
		{
			try
			{
				if (optDetailReport.Checked)
				{
					int num = grdAllRecords.RecordCount - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (grdAllRecords.GetRow(num2).RowType != RowType.GroupHeader)
						{
							grdAllRecords.GetRow(num2).Expanded = false;
							if (Operators.CompareString(grdAllRecords.GetRow(num2).Cells[37].Text, "", TextCompare: false) != 0 && Conversions.ToDouble(grdAllRecords.GetRow(num2).Cells[37].Text) == (double)UiCtrlProductCode1.ProductID)
							{
								grdAllRecords.Row = grdAllRecords.GetRow(num2).Position;
							}
						}
						num2++;
					}
				}
				else
				{
					if (!optSummaryReport.Checked)
					{
						return;
					}
					int num5 = grdAllRecords.RecordCount - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							if (grdAllRecords.GetRow(num6).RowType != RowType.GroupHeader && Operators.CompareString(grdAllRecords.GetRow(num6).Cells[32].Text, "", TextCompare: false) != 0 && Conversions.ToDouble(grdAllRecords.GetRow(num6).Cells[32].Text) == (double)UiCtrlProductCode1.ProductID)
							{
								grdAllRecords.Row = grdAllRecords.GetRow(num6).Position;
							}
							num6++;
							continue;
						}
						break;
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				lstLineItems.DeSelect();
				lstLineItems.ListItem.SelectedIndex = 0;
				optDetailReport.Checked = true;
				UiCtrlProductCode1.txtProductCode.Text = string.Empty;
			}
			else
			{
				lstLineItems.SelectedIndexChaned -= lstShopInfo_SelectedIndexChaned;
				lstLineItems.SelectItemsByIDs(Conversions.ToString(tbl.Rows.Find(lstLineItems.Name)["Key_Values"]));
				lstLineItems.SelectedIndexChaned += lstShopInfo_SelectedIndexChaned;
				lstShopInfo_SelectedIndexChaned(lstLineItems, new IndexEventArgs(lstLineItems.SelectedIDs));
				optDetailReport.Checked = Conversions.ToBoolean(tbl.Rows.Find(optDetailReport.Name)["Key_Values"]);
				optSummaryReport.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSummaryReport.Name)["Key_Values"]);
				UiCtrlProductCode1.txtProductCode.Text = Conversions.ToString(tbl.Rows.Find(UiCtrlProductCode1.Name)["Key_Values"]);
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

	private string funFilterReserveText(string Txt)
	{
		return Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
	}

	public byte[] BMPToBytes(Image bmp)
	{
		checked
		{
			byte[] result = default(byte[]);
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				bmp.Save(memoryStream, ImageFormat.Bmp);
				byte[] array = new byte[(int)(memoryStream.Length - 1) + 1];
				memoryStream.Seek(0L, SeekOrigin.Begin);
				memoryStream.Read(array, 0, (int)memoryStream.Length);
				result = array;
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
	}

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			GridEXRow row = e.Row;
			if (row.Children > 0 && row.RowType == RowType.Record)
			{
				row.RowStyle = new GridEXFormatStyle();
				if (Operators.ConditionalCompareObjectEqual(row.Cells[13].Value, "Designed", TextCompare: false))
				{
					row.RowStyle.BackColor = Color.Aqua;
				}
				else
				{
					row.RowStyle.BackColor = Color.White;
				}
			}
			row = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optSummaryReport_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			fromHelpControl = 0;
			if (optSummaryReport.Checked && grdAllRecords.DataSource != null)
			{
				ShowResult(lstLineItems.SelectedIDs);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnExpCollapse_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			if (Expand == 0)
			{
				grdAllRecords.ExpandRecords();
				Expand = 1;
			}
			else
			{
				grdAllRecords.CollapseRecords();
				Expand = 0;
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ProjectData.ClearProjectError();
		}
	}
}
