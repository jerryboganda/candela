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
public class rptShopDayWiseMovementWithPriceChange : Form, IGeneral
{
	private enum EnumGridDetail
	{
		Trans_Date,
		Opening_Balance,
		Opening_Value,
		Cost_Value,
		Stock_In,
		SI_Value,
		SI_Cost,
		Stock_Out,
		SO_Value,
		SO_Cost,
		Sales,
		Sales_Value,
		Sales_Cost,
		Sales_Return,
		Sales_Return_Val,
		Sales_Return_Cost,
		Net_Sales,
		Discount,
		Net_Sales_Value,
		Purchase_In,
		Purchase_In_Val,
		Purcahse_In_Cost,
		Purchase_Out,
		Purchase_Out_Val,
		Purcahse_Out_Cost,
		Physical,
		Physical_Val,
		Physical_Cost,
		Closing,
		Closing_Val,
		Closing_Cost,
		RPriceChange,
		CPriceChange
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TabDayWiseSalesReport")]
	private TabControl _TabDayWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkCost")]
	private CheckBox _chkCost;

	[AccessedThroughProperty("chkValue")]
	private CheckBox _chkValue;

	[AccessedThroughProperty("chkQuantity")]
	private CheckBox _chkQuantity;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("cmbShop")]
	private ComboBox _cmbShop;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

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

	[AccessedThroughProperty("tabpgResults")]
	private TabPage _tabpgResults;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string strSalePersonIDs;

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

	internal virtual CheckBox chkCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCost_CheckedChanged;
			if (_chkCost != null)
			{
				_chkCost.CheckedChanged -= value2;
			}
			_chkCost = value;
			if (_chkCost != null)
			{
				_chkCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkValue_CheckedChanged;
			if (_chkValue != null)
			{
				_chkValue.CheckedChanged -= value2;
			}
			_chkValue = value;
			if (_chkValue != null)
			{
				_chkValue.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQuantity_CheckedChanged;
			if (_chkQuantity != null)
			{
				_chkQuantity.CheckedChanged -= value2;
			}
			_chkQuantity = value;
			if (_chkQuantity != null)
			{
				_chkQuantity.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
		}
	}

	internal virtual ComboBox cmbShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShop = value;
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

	internal virtual TabPage tabpgResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgResults = value;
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

	public rptShopDayWiseMovementWithPriceChange()
	{
		base.KeyDown += rptSalesAndStock_Keydown;
		base.Load += rptShopDayWiseMovement_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		strSalePersonIDs = string.Empty;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.TabDayWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.lblShop = new System.Windows.Forms.Label();
		this.cmbShop = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.tabpgResults = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkCost = new System.Windows.Forms.CheckBox();
		this.chkValue = new System.Windows.Forms.CheckBox();
		this.chkQuantity = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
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
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabDayWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.tabpgResults.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(5, 0);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(539, 24);
		label2.Size = size;
		this.Label2.TabIndex = 18;
		this.Label2.Text = "E-07 Shop Day Wise Movement Report With Price Change";
		this.TabDayWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabDayWiseSalesReport.Controls.Add(this.tabpgResults);
		System.Windows.Forms.TabControl tabDayWiseSalesReport = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(0, 25);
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
		size = new System.Drawing.Size(1028, 525);
		tabDayWiseSalesReport4.Size = size;
		this.TabDayWiseSalesReport.TabIndex = 19;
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
		this.GroupBox3.Controls.Add(this.btnGenerateReport);
		this.GroupBox3.Controls.Add(this.UiCtrlReportCriteria1);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 493);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(769, 448);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 82);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(757, 405);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 1;
		this.UiCtrlReportCriteria1.WhereString = "";
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.lblShop);
		this.GroupBox5.Controls.Add(this.cmbShop);
		this.GroupBox5.Controls.Add(this.Label1);
		this.GroupBox5.Controls.Add(this.Label4);
		this.GroupBox5.Controls.Add(this.dtpFromDate);
		this.GroupBox5.Controls.Add(this.dtpToDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(4, 19);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(998, 57);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.lblShop.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblShop;
		location = new System.Drawing.Point(21, 26);
		label3.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label4 = this.lblShop;
		size = new System.Drawing.Size(32, 13);
		label4.Size = size;
		this.lblShop.TabIndex = 16;
		this.lblShop.Text = "Shop";
		this.cmbShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShop;
		location = new System.Drawing.Point(72, 23);
		comboBox.Location = location;
		this.cmbShop.Name = "cmbShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShop;
		size = new System.Drawing.Size(216, 21);
		comboBox2.Size = size;
		this.cmbShop.TabIndex = 15;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(481, 27);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(46, 13);
		label6.Size = size;
		this.Label1.TabIndex = 14;
		this.Label1.Text = "To Date";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(308, 27);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(56, 13);
		label8.Size = size;
		this.Label4.TabIndex = 13;
		this.Label4.Text = "From Date";
		this.dtpFromDate.CustomFormat = "dd/MM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(381, 23);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.dtpToDate.CustomFormat = "dd/MM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		location = new System.Drawing.Point(553, 23);
		dateTimePicker3.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker4.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.tabpgResults.Controls.Add(this.GroupBox2);
		this.tabpgResults.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.tabpgResults;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgResults.Name = "tabpgResults";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgResults;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgResults;
		size = new System.Drawing.Size(1020, 499);
		tabPage3.Size = size;
		this.tabpgResults.TabIndex = 1;
		this.tabpgResults.Text = "Results";
		this.tabpgResults.UseVisualStyleBackColor = true;
		this.GroupBox2.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox2.Controls.Add(this.chkCost);
		this.GroupBox2.Controls.Add(this.chkValue);
		this.GroupBox2.Controls.Add(this.chkQuantity);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(7, 6);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(315, 38);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 19;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "View Option";
		this.chkCost.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkCost;
		location = new System.Drawing.Point(205, 13);
		checkBox.Location = location;
		this.chkCost.Name = "chkCost";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCost;
		size = new System.Drawing.Size(47, 17);
		checkBox2.Size = size;
		this.chkCost.TabIndex = 19;
		this.chkCost.Text = "Cost";
		this.chkCost.UseVisualStyleBackColor = true;
		this.chkValue.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkValue;
		location = new System.Drawing.Point(146, 13);
		checkBox3.Location = location;
		this.chkValue.Name = "chkValue";
		System.Windows.Forms.CheckBox checkBox4 = this.chkValue;
		size = new System.Drawing.Size(53, 17);
		checkBox4.Size = size;
		this.chkValue.TabIndex = 18;
		this.chkValue.Text = "Value";
		this.chkValue.UseVisualStyleBackColor = true;
		this.chkQuantity.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkQuantity;
		location = new System.Drawing.Point(75, 13);
		checkBox5.Location = location;
		this.chkQuantity.Name = "chkQuantity";
		System.Windows.Forms.CheckBox checkBox6 = this.chkQuantity;
		size = new System.Drawing.Size(65, 17);
		checkBox6.Size = size;
		this.chkQuantity.TabIndex = 17;
		this.chkQuantity.Text = "Quantity";
		this.chkQuantity.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.grdAllRecords);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 50);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1009, 443);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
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
		size = new System.Drawing.Size(997, 384);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 10;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(1, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1002, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(-1, 550);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 20;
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
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.UiCtrlReportCriteria1;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(783, 24);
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
		size = new System.Drawing.Size(242, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 21;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(-1, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1025, 21);
		panel5.Size = size;
		this.Panel2.TabIndex = 22;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabDayWiseSalesReport);
		this.KeyPreview = true;
		this.Name = "rptShopDayWiseMovementWithPriceChange";
		this.Text = "E-07 Shop Day Wise Movement Report With Price Change";
		this.TabDayWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.tabpgResults.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				cmbShop.DataSource = dataSource;
				cmbShop.DisplayMember = "Shop";
				cmbShop.ValueMember = "Shop ID";
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				cmbShop.DataSource = filterDataFromDataTable;
				cmbShop.DisplayMember = "Shop";
				cmbShop.ValueMember = "Shop ID";
			}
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
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Caption = "Date";
				grdAllRecords.RootTable.Columns[1].Caption = "Op Balance";
				grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].Caption = "Op Value";
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].Caption = "Stock In";
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].Caption = "SI Value";
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].Caption = "Stock Out";
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].Caption = "SO Value";
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].Caption = "Sales";
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[11].Caption = "Sales Value";
				grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[13].Caption = "Sales Ret";
				grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[14].Caption = "SR Value";
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].Caption = "Net Sales";
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[17].Caption = "Discount";
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].Caption = "Net Sale Value";
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[19].Caption = "Pur In";
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[20].Caption = "Pur In Value";
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].Caption = "Pur Out";
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[23].Caption = "Pur Out Value";
				grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[24].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[25].Caption = "Physical";
				grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[26].Caption = "Physical Value";
				grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[27].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[27].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[28].Caption = "Closing";
				grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[29].Caption = "Closing Value";
				grdAllRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[30].Caption = "Cost Value";
				grdAllRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.FrozenColumns = 1;
				grdAllRecords.RootTable.Columns[0].AggregateFunction = AggregateFunction.Count;
				foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
				{
					if ((Operators.CompareString(column.Caption, "Date", TextCompare: false) != 0) & (Operators.CompareString(column.Caption, "Op Balance", TextCompare: false) != 0) & (Operators.CompareString(column.Caption, "Op Value", TextCompare: false) != 0) & (Operators.CompareString(column.Caption, "Closing", TextCompare: false) != 0) & (Operators.CompareString(column.Caption, "Closing Value", TextCompare: false) != 0) & (column.Index != 30) & (column.Index != 3))
					{
						column.AggregateFunction = AggregateFunction.Sum;
						column.TextAlignment = TextAlignment.Far;
					}
				}
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 3;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cost Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
					}
					num2 += 3;
				}
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[4].Visible = false;
					grdAllRecords.RootTable.Columns[5].Visible = false;
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[9].Visible = false;
				}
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
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Version"), "1", TextCompare: false) != 0)
			{
				cmbShop.SelectedIndex = 0;
				return;
			}
			cmbShop.SelectedIndex = 1;
			cmbShop.Visible = false;
			lblShop.Visible = false;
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
			chkQuantity.Checked = true;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				UiCtrlReportCriteria1.lstLineItems.ListItem.Focus();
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

	private void ShowResult()
	{
		checked
		{
			try
			{
				if (cmbShop.Items.Count > 1 && cmbShop.SelectedIndex < 1)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					cmbShop.Focus();
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				int shopID = Conversions.ToInteger(cmbShop.SelectedValue);
				string criteria = "";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable stockOpening = GetStockOpening(shopID, Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), criteria);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable stockIn = GetStockIn(shopID, Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), criteria);
				UniqueConstraint constraint = new UniqueConstraint("StockInDate", stockIn.Columns["receive_date"], isPrimaryKey: true);
				stockIn.Constraints.Add(constraint);
				Application.DoEvents();
				DataTable stockOut = GetStockOut(shopID, Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), criteria);
				UniqueConstraint constraint2 = new UniqueConstraint("StockOutDate", stockOut.Columns["dispatch_date"], isPrimaryKey: true);
				stockOut.Constraints.Add(constraint2);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable salesAndReturn = GetSalesAndReturn(shopID, Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), criteria);
				UniqueConstraint constraint3 = new UniqueConstraint("SaleDate", salesAndReturn.Columns["sale_date"], isPrimaryKey: true);
				salesAndReturn.Constraints.Add(constraint3);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable production = GetProduction(shopID, Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), criteria);
				UniqueConstraint constraint4 = new UniqueConstraint("ProductionDate", production.Columns["transaction_date"], isPrimaryKey: true);
				production.Constraints.Add(constraint4);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable physical = GetPhysical(shopID, Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd")), Conversions.ToDate(Strings.Format(dtpToDate.Value, "yyyy-MM-dd")), criteria);
				UniqueConstraint constraint5 = new UniqueConstraint("PhysicalDate", physical.Columns["check_date"], isPrimaryKey: true);
				physical.Constraints.Add(constraint5);
				DateTime date = Conversions.ToDate(Strings.Format(dtpFromDate.Value, "yyyy-MM-dd"));
				object value = Strings.Format(dtpToDate.Value, "yyyy-MM-dd");
				int num = (int)DateAndTime.DateDiff(DateInterval.Day, date, Conversions.ToDate(value));
				DataTable dataTable = new DataTable();
				if (dataTable.Columns.Count > 0)
				{
					dataTable.Columns.Clear();
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataColumn column = new DataColumn("Date", typeof(DateTime));
				dataTable.Columns.Add(column);
				DataColumn column2 = new DataColumn("OPBal", typeof(double));
				dataTable.Columns.Add(column2);
				DataColumn column3 = new DataColumn("OPValue", typeof(double));
				dataTable.Columns.Add(column3);
				DataColumn column4 = new DataColumn("OPCost", typeof(double));
				dataTable.Columns.Add(column4);
				DataColumn column5 = new DataColumn("StockIN", typeof(double));
				dataTable.Columns.Add(column5);
				DataColumn column6 = new DataColumn("StockInValue", typeof(double));
				dataTable.Columns.Add(column6);
				DataColumn column7 = new DataColumn("StockInCost", typeof(double));
				dataTable.Columns.Add(column7);
				Application.DoEvents();
				Application.DoEvents();
				DataColumn column8 = new DataColumn("StockOut", typeof(double));
				dataTable.Columns.Add(column8);
				DataColumn column9 = new DataColumn("StockOutValue", typeof(double));
				dataTable.Columns.Add(column9);
				DataColumn column10 = new DataColumn("StockOutCost", typeof(double));
				dataTable.Columns.Add(column10);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataColumn column11 = new DataColumn("Sales", typeof(double));
				dataTable.Columns.Add(column11);
				DataColumn column12 = new DataColumn("SalesValue", typeof(double));
				dataTable.Columns.Add(column12);
				DataColumn column13 = new DataColumn("SalesCost", typeof(double));
				dataTable.Columns.Add(column13);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataColumn column14 = new DataColumn("SalesReturn", typeof(double));
				dataTable.Columns.Add(column14);
				DataColumn column15 = new DataColumn("SalesRetValue", typeof(double));
				dataTable.Columns.Add(column15);
				DataColumn column16 = new DataColumn("SalesRetCost", typeof(double));
				dataTable.Columns.Add(column16);
				Application.DoEvents();
				Application.DoEvents();
				DataColumn column17 = new DataColumn("NetSales", typeof(double));
				dataTable.Columns.Add(column17);
				DataColumn column18 = new DataColumn("Discount", typeof(double));
				dataTable.Columns.Add(column18);
				DataColumn column19 = new DataColumn("NetSalesVal", typeof(double));
				dataTable.Columns.Add(column19);
				Application.DoEvents();
				DataColumn column20 = new DataColumn("PurchaseIN", typeof(double));
				dataTable.Columns.Add(column20);
				DataColumn column21 = new DataColumn("PurchaseInValue", typeof(double));
				dataTable.Columns.Add(column21);
				DataColumn column22 = new DataColumn("PurchaseINCost", typeof(double));
				dataTable.Columns.Add(column22);
				Application.DoEvents();
				DataColumn column23 = new DataColumn("PurchaseOut", typeof(double));
				dataTable.Columns.Add(column23);
				DataColumn column24 = new DataColumn("PurchaseOutValue", typeof(double));
				dataTable.Columns.Add(column24);
				DataColumn column25 = new DataColumn("PurchaseOutCost", typeof(double));
				dataTable.Columns.Add(column25);
				Application.DoEvents();
				DataColumn column26 = new DataColumn("Physical", typeof(double));
				dataTable.Columns.Add(column26);
				DataColumn column27 = new DataColumn("PhysicalValue", typeof(double));
				dataTable.Columns.Add(column27);
				DataColumn column28 = new DataColumn("PhysicalCost", typeof(double));
				dataTable.Columns.Add(column28);
				Application.DoEvents();
				DataColumn column29 = new DataColumn("Closing", typeof(double));
				dataTable.Columns.Add(column29);
				DataColumn column30 = new DataColumn("ClosingValue", typeof(double));
				dataTable.Columns.Add(column30);
				DataColumn column31 = new DataColumn("ClosingCost", typeof(double));
				dataTable.Columns.Add(column31);
				Application.DoEvents();
				int num2 = num;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					DataRow row = dataTable.NewRow();
					dataTable.Rows.Add(row);
					double num6 = 0.0;
					double num7 = 0.0;
					double value2 = 0.0;
					double num8 = 0.0;
					double num9 = 0.0;
					double num10 = 0.0;
					double num11 = 0.0;
					double num12 = 0.0;
					double num13 = 0.0;
					double num14 = 0.0;
					double num15 = 0.0;
					double value3 = 0.0;
					double num16 = 0.0;
					double num17 = 0.0;
					double num18 = 0.0;
					double num19 = 0.0;
					double num20 = 0.0;
					double num21 = 0.0;
					double num22 = 0.0;
					double value4 = 0.0;
					double num23 = 0.0;
					double num24 = 0.0;
					double num25 = 0.0;
					double num26 = 0.0;
					double num27 = 0.0;
					Application.DoEvents();
					dataTable.Rows[num3]["Date"] = DateAndTime.DateAdd(DateInterval.Day, num3, dtpFromDate.Value);
					DateTime dateTime = Conversions.ToDate(dataTable.Rows[num3]["Date"]);
					if (num3 > 0)
					{
						dataTable.Rows[num3]["OpBal"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3 - 1]["Closing"]);
						dataTable.Rows[num3]["OpValue"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3 - 1]["ClosingValue"]);
						dataTable.Rows[num3]["OpCost"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num3 - 1]["ClosingCost"]);
						num6 = Conversions.ToDouble(dataTable.Rows[num3 - 1]["Closing"]);
						num14 = Conversions.ToDouble(dataTable.Rows[num3 - 1]["ClosingValue"]);
						num21 = Conversions.ToDouble(dataTable.Rows[num3 - 1]["ClosingCost"]);
					}
					Application.DoEvents();
					if (num3 == 0)
					{
						if (stockOpening.Rows.Count > 0)
						{
							dataTable.Rows[num3]["OpBal"] = Conversion.Val(Operators.ConcatenateObject(stockOpening.Rows[0]["Opening"], ""));
							num6 = Conversion.Val(Operators.ConcatenateObject(stockOpening.Rows[0]["Opening"], ""));
							dataTable.Rows[num3]["OpValue"] = Conversion.Val(Operators.ConcatenateObject(stockOpening.Rows[0]["OpeningAmt"], ""));
							num14 = Conversion.Val(Operators.ConcatenateObject(stockOpening.Rows[0]["OpeningAmt"], ""));
							dataTable.Rows[num3]["OpCost"] = Conversion.Val(Operators.ConcatenateObject(stockOpening.Rows[0]["OpeningbAmt"], ""));
							num21 = Conversion.Val(Operators.ConcatenateObject(stockOpening.Rows[0]["OpeningbAmt"], ""));
						}
						else
						{
							dataTable.Rows[num3]["OpBal"] = 0;
							dataTable.Rows[num3]["OpValue"] = 0;
							dataTable.Rows[num3]["OpCost"] = 0;
						}
					}
					DataRow dataRow = stockIn.Rows.Find(Strings.Format(dateTime, "yyyy-MM-dd"));
					if (dataRow != null)
					{
						Application.DoEvents();
						dataTable.Rows[num3]["StockIN"] = dataRow["StockInQty"].ToString();
						num7 = Conversions.ToDouble(dataRow["StockInQty"].ToString());
						dataTable.Rows[num3]["StockINValue"] = dataRow["TotalAmount"].ToString();
						num15 = Conversions.ToDouble(dataRow["TotalAmount"].ToString());
						dataTable.Rows[num3]["StockINCost"] = dataRow["TotalbAmount"].ToString();
						num22 = Conversions.ToDouble(dataRow["TotalbAmount"].ToString());
					}
					DataRow dataRow2 = stockOut.Rows.Find(Strings.Format(dateTime, "yyyy-MM-dd"));
					if (dataRow2 != null)
					{
						Application.DoEvents();
						dataTable.Rows[num3]["StockOut"] = dataRow2["STockOutqty"].ToString();
						num10 = Conversions.ToDouble(dataRow2["STockOutqty"].ToString());
						dataTable.Rows[num3]["StockOutValue"] = dataRow2["TotalAmount"].ToString();
						num18 = Conversions.ToDouble(dataRow2["TotalAmount"].ToString());
						dataTable.Rows[num3]["StockOutCost"] = dataRow2["TotalbAmount"].ToString();
						num25 = Conversions.ToDouble(dataRow2["TotalbAmount"].ToString());
					}
					DataRow dataRow3 = salesAndReturn.Rows.Find(Strings.Format(dateTime, "yyyy-MM-dd"));
					if (dataRow3 != null)
					{
						Application.DoEvents();
						dataTable.Rows[num3]["Sales"] = dataRow3["SalesQty"].ToString();
						num11 = Conversions.ToDouble(dataRow3["SalesQty"].ToString());
						dataTable.Rows[num3]["SalesValue"] = dataRow3["SalesAmount"].ToString();
						num19 = Conversions.ToDouble(dataRow3["SalesAmount"].ToString());
						dataTable.Rows[num3]["SalesCost"] = dataRow3["SalesbAmount"].ToString();
						num26 = Conversions.ToDouble(dataRow3["SalesbAmount"].ToString());
						dataTable.Rows[num3]["Discount"] = dataRow3["Discount"].ToString();
						num13 = Conversions.ToDouble(dataRow3["Discount"].ToString());
						Application.DoEvents();
						dataTable.Rows[num3]["SalesReturn"] = Math.Abs(Conversions.ToDouble(dataRow3["ReturnQty"].ToString()));
						value2 = Conversions.ToDouble(dataRow3["ReturnQty"].ToString());
						dataTable.Rows[num3]["SalesRetValue"] = Math.Abs(Conversions.ToDouble(dataRow3["ReturnAmount"].ToString()));
						value3 = Conversions.ToDouble(dataRow3["ReturnAmount"].ToString());
						dataTable.Rows[num3]["SalesRetCost"] = Math.Abs(Conversions.ToDouble(dataRow3["ReturnbAmount"].ToString()));
						value4 = Conversions.ToDouble(dataRow3["ReturnbAmount"].ToString());
					}
					Application.DoEvents();
					dataTable.Rows[num3]["NetSales"] = num11 - Math.Abs(value2);
					dataTable.Rows[num3]["NetSalesVal"] = num19 - Math.Abs(value3) - num13;
					DataRow dataRow4 = production.Rows.Find(Strings.Format(dateTime, "dd-MM-yyyy"));
					if (dataRow4 != null)
					{
						Application.DoEvents();
						dataTable.Rows[num3]["PurchaseIN"] = dataRow4["SIQty"].ToString();
						num8 = Conversions.ToDouble(dataRow4["SIQty"].ToString());
						dataTable.Rows[num3]["PurchaseINValue"] = dataRow4["SIAmt"].ToString();
						num16 = Conversions.ToDouble(dataRow4["SIAmt"].ToString());
						dataTable.Rows[num3]["PurchaseINCost"] = dataRow4["SIbAmt"].ToString();
						num23 = Conversions.ToDouble(dataRow4["SIbAmt"].ToString());
						Application.DoEvents();
						dataTable.Rows[num3]["PurchaseOut"] = dataRow4["SOQty"].ToString();
						num12 = Conversions.ToDouble(dataRow4["SOQty"].ToString());
						dataTable.Rows[num3]["PurchaseOutValue"] = dataRow4["SOAmt"].ToString();
						num20 = Conversions.ToDouble(dataRow4["SOAmt"].ToString());
						dataTable.Rows[num3]["PurchaseOutCost"] = dataRow4["SObAmt"].ToString();
						num27 = Conversions.ToDouble(dataRow4["SObAmt"].ToString());
					}
					DataRow dataRow5 = physical.Rows.Find(Strings.Format(dateTime, "yyyy-MM-dd"));
					if (dataRow5 != null)
					{
						Application.DoEvents();
						dataTable.Rows[num3]["Physical"] = dataRow5["PhysicalQty"].ToString();
						num9 = Conversions.ToDouble(dataRow5["PhysicalQty"].ToString());
						dataTable.Rows[num3]["PhysicalValue"] = dataRow5["PhyAmt"].ToString();
						num17 = Conversions.ToDouble(dataRow5["PhyAmt"].ToString());
						dataTable.Rows[num3]["PhysicalCost"] = dataRow5["PhybAmt"].ToString();
						num24 = Conversions.ToDouble(dataRow5["PhybAmt"].ToString());
					}
					Application.DoEvents();
					dataTable.Rows[num3]["Closing"] = num6 + num7 + Math.Abs(value2) + num8 - (num9 + num10 + num11 + num12);
					if (!Operators.ConditionalCompareObjectNotEqual(dataTable.Rows[num3]["Closing"], 0, TextCompare: false))
					{
						dataTable.Rows[num3]["ClosingValue"] = 0;
						dataTable.Rows[num3]["ClosingCost"] = 0;
					}
					dataTable.Rows[num3]["ClosingValue"] = num14 + num15 + Math.Abs(value3) + num16 - (num17 + num18 + num19 + num20);
					dataTable.Rows[num3]["ClosingCost"] = num21 + num22 + Math.Abs(value4) + num23 - (num24 + num25 + num26 + num27);
					num3++;
				}
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = dataTable;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure();
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
					Cursor = Cursors.Default;
					Application.DoEvents();
					ApplyGridSettings();
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("E-07 Shop Day Wise Movement Report With Price Change Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					ModUtlGlobalFunctions.EndProgressBar(this);
					TabDayWiseSalesReport.SelectedTab = tabpgResults;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						chkCost.Visible = true;
					}
					else
					{
						chkCost.Visible = false;
					}
					if (chkCost.Visible)
					{
						chkCost_CheckedChanged(null, null);
					}
					chkValue_CheckedChanged(null, null);
					chkQuantity_CheckedChanged(null, null);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.EndProgressBar(this);
				throw ex2;
			}
		}
	}

	private DataTable GetStockOpening(int ShopID, DateTime dtFromDate, DateTime ToDate, string Criteria)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate);
		DALReports dALReports = new DALReports();
		string text = " SELECT     isnull(product_price,0) as product_price , product_item_id";
		text += "    From dbo.tblDefProductPrice";
		text += " WHERE     (product_price_id IN";
		text += "                      ((SELECT     MAX(product_price_id) AS Expr1";
		text += "                          From tblDefProductPrice";
		text = text + "                          WHERE     (start_date <= '" + Strings.Format(DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate), "yyyy-MM-dd") + "')";
		text += "                          GROUP BY product_item_id)))";
		string text2 = " SELECT     dbo.tblProductItem.Product_Item_ID, SUM(ISNULL(Production.Rate, 0)) AS Rate";
		text2 += "  FROM         dbo.tblProductItem LEFT OUTER JOIN";
		text2 += "    (SELECT  dbo.tblProductionInventory.Product_Item_ID,  Isnull(dbo.tblProductionInventory.WeightedAvgCost,0) as Rate";
		text2 += "  FROM         dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND ";
		text2 += "  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No inner join ((SELECT max(dbo.tblSupplierInvoice.invoice_id) InvID, ";
		text2 += "    dbo.tblProductionInventory.Product_Item_ID FROM         dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id AND ";
		text2 = text2 + "    dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No Where convert(datetime , left(dbo.tblSupplierInvoice.invoice_date , 11)) <= '" + Strings.Format(DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate), "yyyy-MM-dd") + "' ";
		text2 += "    GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvID=dbo.tblSupplierInvoice.invoice_id ";
		text2 = text2 + "    Where convert(datetime , left(dbo.tblSupplierInvoice.invoice_date , 11)) <= '" + Strings.Format(DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate), "yyyy-MM-dd") + "' and tblProductionInventory.batch_type = 'Purchase'";
		text2 += "     ";
		text2 = text2 + "      ) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID inner join tbldefProducts  on tbldefProducts.Product_ID = tblProductItem.Product_ID inner join tbldefProductPrice on tblDefProductPrice.Product_Item_ID = tblProductItem.Product_Item_ID  Where " + UiCtrlReportCriteria1.WhereString + " GROUP BY dbo.tblProductItem.Product_Item_ID";
		string strSql = "select max(convert(datetime ,  left(check_date , 11))) from tblPhysicalInventoryChecks where shop_id=" + Conversions.ToString(ShopID) + " and convert(datetime ,  left(check_date , 11)) < '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "' and Status = 'Close'";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
		{
			strSql = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'BUSINESS_START_DATE')";
			dataRow = dALReports.ReturnDataRow(strSql);
			if (dataRow != null)
			{
				DateTime dateTime2 = Conversions.ToDate(dataRow[0].ToString());
				strSql = "SELECT tblShopProductInventory.Product_Item_ID,    SUM(ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0)  - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0)) AS ClosingStock,              SUM(ISNULL(Production.ProductionAmt, 0)) + SUM(ISNULL(SI.StockInAmt, 0)) - SUM(ISNULL(SO.StockOutAmt, 0))             - SUM(ISNULL(S.SalesAmt, 0)) + SUM(ISNULL(R.SalesRAmt, 0))             AS OpeningAmt,              SUM(ISNULL(Production.ProductionbAmt, 0)) + SUM(ISNULL(SI.StockInbAmt, 0)) - SUM(ISNULL(SO.StockOutbAmt, 0))             - SUM(ISNULL(S.SalesbAmt, 0)) + SUM(ISNULL(R.SalesRbAmt, 0))             AS OpeningbAmt";
				strSql = strSql + " FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,       SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (CONVERT(datetime, LEFT(dbo.tblStrs.receive_date, 11)) BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "' , 102) AND CONVERT (DATETIME , '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' , 102)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + Conversions.ToString(ShopID) + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.net_dispatch_qty), 0)  AS STockOut,                      SUM(ISNULL(dbo.tblStrItems.net_dispatch_qty, 0))      * SUM(ISNULL(dbo.tblStrItems.product_price, 0)) AS StockOutAmt, SUM(ISNULL(dbo.tblStrItems.net_dispatch_qty, 0))            * SUM(ISNULL(dbo.tblStrItems.cost_price, 0)) AS StockOutbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id   WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' , 102)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) and (convert(datetime ,  left(tblSales.sale_date , 11)) BETWEEN '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' )   GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns, SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) * - 1 AS SalesRAmt,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) * - 1 AS SalesRbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (convert(datetime ,  left(tblSales.sale_date , 11)) BETWEEN '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM tblProductionInventory WHERE (CONVERT(datetime, LEFT(transaction_date, 11)) BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "' , 102) AND CONVERT (DATETIME , '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + Conversions.ToString(ShopID) + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID inner join tblProductItem   on tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID inner join tblDefProducts on tblDefProducts.Product_ID = tblProductItem.Product_ID inner join tblDefProductPrice on  tblDefProductPrice.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(ShopID) + " and " + UiCtrlReportCriteria1.WhereString + " Group By tblShopProductInventory.Product_Item_ID";
			}
		}
		else
		{
			DateTime dateTime2 = Conversions.ToDate(dataRow[0].ToString());
			dateTime2 = DateAndTime.DateAdd(DateInterval.Day, 1.0, dateTime2);
			dateTime2 = Conversions.ToDate(Strings.Format(dateTime2, "yyyy-MM-dd"));
			strSql = "SELECT tblShopProductInventory.Product_Item_ID, SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0))   + SUM(ISNULL(Production.Production, 0)) + SUM(ISNULL(SI.STockIn, 0)) - SUM(ISNULL(SO.STockOut, 0))    - SUM(ISNULL(S.Sales, 0)) + SUM(ISNULL(R.SaleReturns, 0)) AS ClosingStock,                SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0) * ISNULL(dbo.tblPhysicalInventoryItems.Product_price, 0)) + SUM(DISTINCT ISNULL(Production.ProductionAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutAmt, 0))             - SUM(ISNULL(S.SalesAmt, 0)) + SUM(ISNULL(R.SalesRAmt, 0))            AS OpeningAmt,              SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0) * ISNULL(dbo.tblPhysicalInventoryItems.cost_price, 0)) + SUM(DISTINCT ISNULL(Production.ProductionbAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInbAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutbAmt, 0))             - SUM(ISNULL(S.SalesbAmt, 0)) + SUM(ISNULL(R.SalesRbAmt, 0))            AS OpeningbAmt";
			strSql += " FROM         tblShopProductInventory ";
			strSql += " LEFT OUTER JOIN                       tblPhysicalInventoryChecks ON tblShopProductInventory.shop_id = tblPhysicalInventoryChecks.shop_id LEFT OUTER JOIN";
			strSql += "   tblPhysicalInventoryItems ON tblShopProductInventory.shop_id = tblPhysicalInventoryItems.shop_id AND";
			strSql += "   tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id AND";
			strSql += "   tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id AND";
			strSql += "   tblShopProductInventory.product_item_id = tblPhysicalInventoryItems.product_item_id  ";
			strSql += "                    LEFT OUTER JOIN ";
			strSql = strSql + " (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,       SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' , 102)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + Conversions.ToString(ShopID) + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.net_dispatch_qty), 0)  AS STockOut                    ,  SUM(ISNULL(dbo.tblStrItems.net_dispatch_qty, 0)       *  ISNULL(dbo.tblStrItems.product_price, 0)) AS StockOutAmt, SUM(ISNULL(dbo.tblStrItems.net_dispatch_qty, 0)      * ISNULL(dbo.tblStrItems.cost_price, 0)) AS StockOutbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' , 102)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")) SO ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) and (convert(datetime ,  left(tblSales.sale_date , 11)) BETWEEN '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' )   GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns, SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) * - 1 AS SalesRAmt,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) * - 1 AS SalesRbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (convert(datetime ,  left(tblSales.sale_date , 11)) BETWEEN '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM tblProductionInventory WHERE (convert(varchar,transaction_date, 111) BETWEEN CONVERT (DATETIME , '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + Conversions.ToString(ShopID) + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID inner join tblProductItem   on tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID inner join tblDefProducts on tblDefProducts.Product_ID = tblProductItem.Product_ID inner join tblDefProductPrice on  tblDefProductPrice.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE tblShopProductInventory.shop_id= " + Conversions.ToString(ShopID) + " and " + UiCtrlReportCriteria1.WhereString + " AND (convert(datetime ,  left(tblPhysicalInventoryChecks.check_date , 11)) = '" + Conversions.ToString(DateAndTime.DateAdd(DateInterval.Day, -1.0, dateTime2)) + "') AND (dbo.tblPhysicalInventoryChecks.status = 'Close') Group By tblShopProductInventory.Product_Item_ID ";
		}
		strSql = "select  " + Conversions.ToString(ShopID) + " as Shop_id, SUM(b.ClosingStock) as Opening,SUM(b.OpeningAmt) as OpeningAmt,SUM(b.OpeningbAmt) as OpeningbAmt From ( select A.Product_Item_ID ,A.ClosingStock ,A.ClosingStock * PriceActicle.product_price As OpeningAmt,A.ClosingStock * RateActicle.Rate As OpeningbAmt  From ( " + strSql + ") A Left outer JOIN    ( " + text + ") PriceActicle ON A.Product_Item_ID = PriceActicle.product_item_id  left outer JOIN    ( " + text2 + ") RateActicle ON A.Product_Item_ID = RateActicle.Product_Item_ID)b  ";
		Application.DoEvents();
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Clear();
		}
		return dALReports.GetDataTable(strSql);
	}

	private DataTable GetStockIn(int ShopID, DateTime dtFromDate, DateTime ToDate, string Criteria)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate);
		DALReports dALReports = new DALReports();
		string text = " SELECT     TOP 100 PERCENT dbo.tblStrs.Receive_Shop_ID, CONVERT(datetime, LEFT(dbo.tblStrs.receive_date, 11)) receive_date, SUM(ISNULL(dbo.tblStrItems.receive_quantity, 0)) AS StockInQty,";
		text += "                    SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS TotalAmount,";
		text += "                    SUM(IsNull(dbo.tblStrItems.receive_quantity * isnull(dbo.tblStrItems.cost_price,0), 0)) As TotalbAmount";
		text += "  FROM         dbo.tblStrItems INNER JOIN";
		text += "                    dbo.tblStrs ON dbo.tblStrItems.str_id = dbo.tblStrs.str_id INNER JOIN";
		text += "                    dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID";
		text += " INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id ";
		text += " INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id";
		text = text + "  Where  (tblStrs.receive_shop_id = " + Conversions.ToString(ShopID) + ") AND (tblStrs.receive_status = 'Received') AND (CONVERT(datetime, LEFT(dbo.tblStrs.receive_date, 11)) BETWEEN CONVERT (DATETIME , '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "' , 102) AND CONVERT (DATETIME , '" + Strings.Format(ToDate, "yyyy-MM-dd") + "' , 102)) and " + UiCtrlReportCriteria1.WhereString;
		if (Strings.Len(Criteria) > 0)
		{
			text = text + "  " + Criteria;
		}
		text += "      GROUP BY dbo.tblStrs.Receive_Shop_ID, CONVERT(datetime, LEFT(dbo.tblStrs.receive_date, 11))";
		text += "  ORDER BY dbo.tblStrs.Receive_Shop_ID, CONVERT(datetime, LEFT(dbo.tblStrs.receive_date, 11))";
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Clear();
		}
		return dALReports.GetDataTable(text);
	}

	private DataTable GetStockOut(int ShopID, DateTime dtFromDate, DateTime ToDate, string Criteria)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate);
		DALReports dALReports = new DALReports();
		string text = " SELECT     TOP 100 PERCENT dbo.tblStrs.Dispatch_Shop_ID, CONVERT(datetime, LEFT(dbo.tblStrs.dispatch_date, 11)) dispatch_date, SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0))";
		text += "                AS STockOutqty,";
		text += "               SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0) ";
		text += "                * ISNULL(dbo.tblStrItems.product_price, 0)) AS TotalAmount,";
		text += "               SUM(ISNULL(dbo.tblStrItems.Net_Dispatch_qty, 0) ";
		text += "                * ISNULL(dbo.tblStrItems.cost_price, 0)) AS TotalbAmount";
		text += " FROM         dbo.tblStrs INNER JOIN";
		text += "                dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN";
		text += "                 dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID ";
		text += "                INNER JOIN";
		text += "                 dbo.tblDefCombinitions ON";
		text += "                 dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.combinition_id ";
		text += " INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id ";
		text += " INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id";
		text = text + " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")  AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "' AND '" + Strings.Format(ToDate, "yyyy-MM-dd") + "')  and " + UiCtrlReportCriteria1.WhereString;
		if (Strings.Len(Criteria) > 0)
		{
			text = text + "  " + Criteria;
		}
		text += " GROUP BY dbo.tblStrs.Dispatch_Shop_ID, CONVERT(datetime, LEFT(dbo.tblStrs.dispatch_date, 11)) ORDER BY dbo.tblStrs.Dispatch_Shop_ID, CONVERT(datetime, LEFT(dbo.tblStrs.dispatch_date, 11))";
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Clear();
		}
		return dALReports.GetDataTable(text);
	}

	private DataTable GetSalesAndReturn(int ShopID, DateTime dtFromDate, DateTime ToDate, string Criteria)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate);
		DALReports dALReports = new DALReports();
		string text = "  SELECT     LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) AS sale_date, tblSales.shop_id, Isnull(SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0)";
		text += "                              < 0 THEN isnull(tblsaleslineitems.qty, 0) END),0) AS ReturnQty, Isnull(SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0)";
		text += "                              < 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END),0) AS ReturnAmount, isnull(SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0)";
		text += "                              < 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.avg_Cost) END),0) AS ReturnbAmount, isnull(SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0)";
		text += "                              > 0 THEN isnull(tblsaleslineitems.qty, 0) END),0) AS SalesQty, isnull(SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0)";
		text += "                              > 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END) ,0)AS SalesAmount, isnull(SUM(CASE WHEN isnull(tblsaleslineitems.qty, 0)";
		text += "                              > 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.avg_Cost) END),0) AS SalesbAmount, isnull(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)";
		text += "                              * ISNULL(tblSalesLineItems.qty, 0)) + SUM(ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
		text += "                              + SUM(ISNULL(tblsaleslineitems.product_mkt_Discount, 0) ) + SUM((ISNULL(tblsaleslineitems.product_adj_Discount, 0)";
		text += "                              *-1)) ,0)AS Discount";
		text += "            FROM         tblSalesLineItems INNER JOIN";
		text += "                                 tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN";
		text += "                                 tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID";
		text += " INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id ";
		text += " INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id";
		text = text + "  WHERE     (tblSales.shop_id = " + Conversions.ToString(ShopID) + ") AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "' AND '" + Strings.Format(ToDate, "yyyy-MM-dd") + "') and " + UiCtrlReportCriteria1.WhereString;
		if (Strings.Len(Criteria) > 0)
		{
			text = text + "  " + Criteria;
		}
		text += "  GROUP BY tblSales.shop_id, LEFT(CONVERT(varchar, sale_date, 120), 10)";
		text += "   ORDER BY tblSales.shop_id, LEFT(CONVERT(varchar, sale_date, 120), 10)";
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Clear();
		}
		return dALReports.GetDataTable(text);
	}

	private DataTable GetProduction(int ShopID, DateTime dtFromDate, DateTime ToDate, string Criteria)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate);
		DALReports dALReports = new DALReports();
		string text = "   SELECT     TOP 100 PERCENT shop_id,  CONVERT(varchar, transaction_date, 105) AS transaction_date, SUM(ISNULL(StockOut, 0)) AS SOQty, SUM(ISNULL(StockOutAmount, 0)) AS SOAmt,SUM(ISNULL(StockOutbAmount, 0)) AS SObAmt, SUM(ISNULL(StockIn,";
		text += "                0)) AS SIQty, SUM(ISNULL(StockInAmount, 0)) AS SIAmt,SUM(ISNULL(StockInbAmount, 0)) AS SIbAmt";
		text += "  FROM         (SELECT     dbo.tblProductionInventory.shop_id, dbo.tblProductionInventory.transaction_date,";
		text += "                                             CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity, 0)) END AS StockOut,";
		text += "                                             CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity * dbo.tblProductionInventory.Price,";
		text += "                                              0)) END AS StockOutAmount,";
		text += "                                            CASE WHEN tblProductionInventory.transfer_quantity < 0 THEN abs(isnull(tblProductionInventory.transfer_quantity * dbo.tblProductionInventory.Product_Unit_Price,";
		text += "                                             0)) END AS StockOutbAmount,";
		text += "                                            CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity, 0) END AS StockIn,";
		text += "                                           CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity * dbo.tblProductionInventory.Price,";
		text += "                                            0) END AS StockInAmount,";
		text += "                                           CASE WHEN tblProductionInventory.transfer_quantity > 0 THEN isnull(tblProductionInventory.transfer_quantity * dbo.tblProductionInventory.Product_Unit_Price,";
		text += "                                            0) END AS StockInbAmount";
		text += "                   FROM          dbo.tblProductItem INNER JOIN";
		text += "                                          dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID ";
		text += " INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id ";
		text += " INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id ";
		text = text + "  WHERE (CONVERT(varchar, dbo.tblProductionInventory.transaction_date, 111) between '" + Strings.Format(dtFromDate, "yyyy/MM/dd") + "' and '" + Strings.Format(ToDate, "yyyy/MM/dd") + "') AND (tblProductionInventory.shop_id =" + Conversions.ToString(ShopID) + ")  and " + UiCtrlReportCriteria1.WhereString;
		if (Strings.Len(Criteria) > 0)
		{
			text = text + "  " + Criteria;
		}
		text += " )  Production GROUP BY shop_id,  CONVERT(varchar, transaction_date, 105) ORDER BY shop_id,  CONVERT(varchar, transaction_date, 105)";
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Clear();
		}
		return dALReports.GetDataTable(text);
	}

	private DataTable GetPhysical(int ShopID, DateTime dtFromDate, DateTime ToDate, string Criteria)
	{
		DataTable dataTable = new DataTable();
		DALReports dALReports = new DALReports();
		string text = " SELECT TOP 100 PERCENT dbo.tblPhysicalInventoryChecks.shop_id, convert(datetime ,  left(dbo.tblPhysicalInventoryChecks.check_date , 11)) as check_date, SUM(dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) AS PhysicalQty, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity)  * dbo.tblPhysicalInventoryItems.Product_price) AS PhyAmt, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.cost_price) AS PhybAmt FROM dbo.tblProductItem INNER JOIN dbo.tblPhysicalInventoryItems ON dbo.tblProductItem.Product_Item_ID = dbo.tblPhysicalInventoryItems.Product_Item_ID INNER JOIN  dbo.tblPhysicalInventoryChecks ON dbo.tblPhysicalInventoryItems.pcheck_id = dbo.tblPhysicalInventoryChecks.pcheck_id AND dbo.tblPhysicalInventoryItems.shop_id = dbo.tblPhysicalInventoryChecks.shop_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  WHERE (CONVERT(datetime, LEFT(dbo.tblPhysicalInventoryChecks.check_date, 11)) between '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "' and '" + Strings.Format(ToDate, "yyyy-MM-dd") + "') AND (dbo.tblPhysicalInventoryChecks.shop_id In (" + Conversions.ToString(ShopID) + ")) and ( tblPhysicalInventoryChecks.Status = 'Close')  and " + UiCtrlReportCriteria1.WhereString;
		if (Strings.Len(Criteria) > 0)
		{
			text = text + "  " + Criteria;
		}
		text += " GROUP BY dbo.tblPhysicalInventoryChecks.shop_id, convert(datetime ,  left(dbo.tblPhysicalInventoryChecks.check_date , 11)) ORDER BY dbo.tblPhysicalInventoryChecks.shop_id, convert(datetime ,  left(dbo.tblPhysicalInventoryChecks.check_date , 11)) ";
		if (dataTable.Rows.Count > 0)
		{
			dataTable.Rows.Clear();
		}
		return dALReports.GetDataTable(text);
	}

	private void rptShopDayWiseMovement_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			UiCtrlReportCriteria1.ConfigureControl();
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			chkCost.Visible = ModUtlVariables.gObjUserInfo.IsCostUser;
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

	private void rptSalesAndStock_Keydown(object sender, KeyEventArgs e)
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ShowResult();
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (tbl == null)
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				cmbShop.SelectedIndex = 0;
			}
			else
			{
				cmbShop.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(cmbShop.Name)["Key_Values"]);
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

	private void chkQuantity_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount <= 0)
		{
			return;
		}
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 1;
			int num2 = 1;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num2].Visible = chkQuantity.Checked;
				num2 += 3;
			}
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
			}
		}
	}

	private void chkValue_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount <= 0)
		{
			return;
		}
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 1;
			int num2 = 2;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num2].Visible = chkValue.Checked;
				num2 += 3;
			}
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
			}
			grdAllRecords.RootTable.Columns[18].Visible = chkValue.Checked;
		}
	}

	private void chkCost_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount <= 0)
		{
			return;
		}
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 1;
			int num2 = 3;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				grdAllRecords.RootTable.Columns[num2].Visible = chkCost.Checked;
				num2 += 3;
			}
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			grdAllRecords.RootTable.Columns[18].Visible = chkValue.Checked;
		}
	}
}
