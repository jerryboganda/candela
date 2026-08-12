using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class frmCrpProductAudit : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		product_item_id = 0,
		PorductCode = 1,
		RetailShopInv = 4,
		InTransit = 5,
		PackingShopInv = 3,
		TotalProduction = 2,
		NetWastage = 7,
		NetSales = 6
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("chkApplyDate")]
	private CheckBox _chkApplyDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string pbDateFormat;

	private DataTable rsShopAndProducts;

	private DataTable rsStockIn_Production;

	private DataTable rsStockIn;

	private DataTable rsStockIn_StrReceived;

	private DataTable rsStockIn_SaleReturns;

	private DataTable rsStockIn_WastagePlus;

	private DataTable rsStockIn_AdjustmentPlus;

	private DataTable rsStockOut_StrDispatched;

	private DataTable rsStockOut_Sales;

	private DataTable rsStockOut_WastageMinus;

	private DataTable rsStockOut_AdjustmentMinus;

	private DataTable rsStockOut;

	private DataTable rsStockBal;

	private string strSQL;

	private int sngShopID;

	private int lngProductItemID;

	private int TotProduction;

	private int TotDisp;

	private int TotDiff;

	private int TotRec;

	private int TotLosses;

	private int StrLosses;

	private int TotDispRetail;

	private int TotDispDiffRetail;

	private int TotRecRetail;

	private int TotLossesRetail;

	private int NetSales;

	private int InTransit;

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

	internal virtual CheckBox chkApplyDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApplyDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkApplyDate_CheckedChanged;
			if (_chkApplyDate != null)
			{
				_chkApplyDate.CheckedChanged -= value2;
			}
			_chkApplyDate = value;
			if (_chkApplyDate != null)
			{
				_chkApplyDate.CheckedChanged += value2;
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

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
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

	public frmCrpProductAudit()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		pbDateFormat = "yyyy-MM-dd";
		rsShopAndProducts = new DataTable();
		rsStockIn_Production = new DataTable();
		rsStockIn = new DataTable();
		rsStockIn_StrReceived = new DataTable();
		rsStockIn_SaleReturns = new DataTable();
		rsStockIn_WastagePlus = new DataTable();
		rsStockIn_AdjustmentPlus = new DataTable();
		rsStockOut_StrDispatched = new DataTable();
		rsStockOut_Sales = new DataTable();
		rsStockOut_WastageMinus = new DataTable();
		rsStockOut_AdjustmentMinus = new DataTable();
		rsStockOut = new DataTable();
		rsStockBal = new DataTable();
		TotProduction = 0;
		TotDisp = 0;
		TotDiff = 0;
		TotRec = 0;
		TotLosses = 0;
		StrLosses = 0;
		TotDispRetail = 0;
		TotDispDiffRetail = 0;
		TotRecRetail = 0;
		TotLossesRetail = 0;
		NetSales = 0;
		InTransit = 0;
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.chkApplyDate = new System.Windows.Forms.CheckBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnPrint = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Label2 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 29);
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
		size = new System.Drawing.Size(1028, 528);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 10;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 502);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 461);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.chkProductGroup);
		this.GroupBox1.Controls.Add(this.dtpToDate);
		this.GroupBox1.Controls.Add(this.chkApplyDate);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1012, 496);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(771, 430);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 11;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(658, 23);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.chkApplyDate.AutoSize = true;
		this.chkApplyDate.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkApplyDate;
		location = new System.Drawing.Point(501, 26);
		checkBox3.Location = location;
		this.chkApplyDate.Name = "chkApplyDate";
		System.Windows.Forms.CheckBox checkBox4 = this.chkApplyDate;
		size = new System.Drawing.Size(49, 17);
		checkBox4.Size = size;
		this.chkApplyDate.TabIndex = 1;
		this.chkApplyDate.Text = "Date";
		this.chkApplyDate.UseVisualStyleBackColor = true;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(556, 23);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(1000, 428);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 502);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnPrint);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button23 = this.btnPrint;
		location = new System.Drawing.Point(942, 11);
		button23.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button24 = this.btnPrint;
		size = new System.Drawing.Size(48, 39);
		button24.Size = size;
		this.btnPrint.TabIndex = 11;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(999, 447);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(930, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(2, 0);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(422, 24);
		label2.Size = size;
		this.Label2.TabIndex = 13;
		this.Label2.Text = "B-02 Product Audit Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = null;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(739, 30);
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
		size = new System.Drawing.Size(282, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 3;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1026, 26);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 605);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCrpProductAudit";
		this.Text = "B-02 Product Audit Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnPrint.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
		btnPrint.ImageKey = "Print";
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
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[0].Caption = "Product Code";
				grdAllRecords.RootTable.Columns[5].Caption = "In Transit";
				grdAllRecords.RootTable.Columns[6].Caption = "Net Sales";
				grdAllRecords.RootTable.Columns[7].Caption = "Losses";
				grdAllRecords.RootTable.Columns[3].Caption = "Packing Rooms Inv";
				grdAllRecords.RootTable.Columns[4].Caption = "Shops Inv";
				grdAllRecords.RootTable.Columns[2].Caption = "Purchase/Production";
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
							grdAllRecords.RootTable.Columns[num2].Visible = false;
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
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void SetConfigurationBaseSetting()
	{
		try
		{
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
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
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
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Audit Reports\\rptProductAudit.rpt");
		hashtable.Add("TotProduction", TotProduction);
		hashtable.Add("TotalDisp", TotDisp);
		hashtable.Add("TotRec", TotRec);
		hashtable.Add("TotLosses", TotLosses);
		hashtable.Add("TotDispRetail", TotDispRetail);
		hashtable.Add("TotRecRetail", TotRecRetail);
		hashtable.Add("TotLossesRetails", TotLossesRetail);
		hashtable.Add("NetSales", NetSales);
		hashtable.Add("InTransit", InTransit);
		hashtable.Add("STRLosses", StrLosses);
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

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void ShowResult()
	{
		try
		{
			DateTime date = dtpFromDate.Value.Date;
			DateTime date2 = dtpToDate.Value.Date;
			string empty = string.Empty;
			Application.DoEvents();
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			empty = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "TRUE", TextCompare: false) != 0) ? " case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end " : " tblDefProducts.Product_number  ");
			Application.DoEvents();
			string text = "SELECT     TOP 100 PERCENT A.Product_Item_ID, A.ProductCode, ISNULL(E.TotProduction, 0) AS TotProduction,ISNULL(D.PackingShopInv, 0) AS PackingShopInv,  ISNULL(B.RetailShopInv, 0) AS RetailShopInv, ISNULL(C.In_Transit_A, 0) AS In_Transit_A, ISNULL(F.NetSales, 0) AS NetSales, ISNULL(G.NetWastage, 0) AS NetWastage  FROM         (SELECT     tblProductItem.Product_Item_ID, SUM(tblProductionInventory.transfer_quantity) AS TotProduction FROM          tblProductItem INNER JOIN tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id WHERE      " + ctrlProductSelection.WhereString + "  AND  tblProductItem.Combinition_id IS NOT NULL ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblProductionInventory.transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			Application.DoEvents();
			text = text + " GROUP BY tblProductItem.Product_Item_ID) E RIGHT OUTER JOIN   (SELECT     tblSalesLineItems.Product_Item_ID, SUM(tblSalesLineItems.qty) AS NetSales    FROM          tblSalesLineItems INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id  INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE      " + ctrlProductSelection.WhereString + "  AND  tblProductItem.Combinition_id IS NOT NULL ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			Application.DoEvents();
			text = text + " GROUP BY tblSalesLineItems.Product_Item_ID) F RIGHT OUTER JOIN (SELECT     tblStrItems.Product_Item_ID, SUM(tblStrItems.net_dispatch_qty) AS In_Transit_A  FROM          tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id WHERE      " + ctrlProductSelection.WhereString + "  AND tblProductItem.Combinition_id IS NOT NULL AND  tblStrs.receive_status = 'Awaited' AND tblStrs.dispatch_status = 'Dispatched' ";
			if (chkApplyDate.Checked)
			{
				text = text + " AND (tblStrs.issue_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
			}
			Application.DoEvents();
			text = text + " GROUP BY tblStrItems.Product_Item_ID) C RIGHT OUTER JOIN (SELECT    " + empty + "  AS ProductCode,  tblProductItem.Product_Item_Id FROM          tblDefProducts LEFT OUTER JOIN tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID ON  tblDefCombinitions.Combinition_id = tblProductItem.Combinition_ID ON  tblDefProducts.product_id = tblProductItem.Product_ID  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id WHERE      " + ctrlProductSelection.WhereString + "  AND  tblProductItem.Combinition_id IS NOT NULL) A LEFT OUTER JOIN (SELECT     tblProductItem.Product_Item_ID, SUM(tblShopProductInventory.quantity) AS RetailShopInv  FROM          tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID   INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE      " + ctrlProductSelection.WhereString + " AND  tblProductItem.Combinition_id IS NOT NULL AND tblDefShopGroups.field_name <> 'Packing Shop' GROUP BY tblProductItem.Product_Item_ID) B ON A.Product_Item_ID = B.Product_Item_ID ON  C.Product_Item_ID = A.Product_Item_ID LEFT OUTER JOIN (SELECT     tblProductItem.Product_Item_ID, SUM(tblShopProductInventory.quantity) AS PackingShopInv  FROM          tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID   INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE      " + ctrlProductSelection.WhereString + " AND  tblProductItem.Combinition_id IS NOT NULL AND tblDefShopGroups.field_name = 'Packing Shop' GROUP BY tblProductItem.Product_Item_ID) D ON A.Product_Item_ID = D.Product_Item_ID ON  F.Product_Item_ID = A.Product_Item_ID LEFT OUTER JOIN (SELECT     tblProductItem.Product_Item_ID, SUM(tblShopWastage.Qty) AS NetWastage FROM          tblProductItem INNER JOIN tblShopWastage ON tblProductItem.Product_Item_ID = tblShopWastage.Product_Item_ID   INNER JOIN dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE      " + ctrlProductSelection.WhereString + " AND  tblProductItem.Combinition_id IS NOT NULL  GROUP BY tblProductItem.Product_Item_ID) G ON A.Product_Item_ID = G.Product_Item_ID ON E.Product_Item_ID = A.Product_Item_ID ORDER BY A.Product_Item_ID";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DALReports().GetDataTable(text);
			grdAllRecords.DataSource = null;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			Application.DoEvents();
			grdAllRecords.RetrieveStructure();
			if (grdAllRecords.RecordCount > 0)
			{
				ApplyGridSettings();
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				ModUtlGlobalFunctions.EndProgressBar(this);
				if (chkApplyDate.Checked)
				{
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Product Audit Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					UiCtrlGridBar1.txtGridTitle.Text = "Product Audit Report";
				}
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

	private void StockBalance()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		string text = "SELECT tblShopProductInventory.Product_Item_ID , ISNULL(Production.Production, 0) + ISNULL(StrReceive.StrReceivedQty, 0) - ISNULL(TotReturns.TotReturns, 0) + ISNULL(WastagePlus.WastagePlus, 0) + ISNULL(AdjustmentPlus.AdjustmentPlus, 0) AS StockIn, ISNULL(StrDispatched.StrDispatchedQty, 0) + ISNULL(TotSales.TotSales, 0)  - ISNULL(WastageMinus.WastageMinus, 0) - ISNULL(AdjustmentMinus.AdjustmentMinus, 0) AS StockOut";
		text += " FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
		if (chkApplyDate.Checked)
		{
			text = text + " WHERE (transaction_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
		text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItems.net_dispatch_qty) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id  ";
		if (chkApplyDate.Checked)
		{
		}
		text += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID LEFT OUTER JOIN (";
		text += " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastageMinus";
		text += "  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
		text += " Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
		if (chkApplyDate.Checked)
		{
			text = text + " AND  (tblPhysicalInventoryChecks.check_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
		text += " ) WastageMinus ON tblShopProductInventory.shop_id = WastageMinus.Shop_id AND tblShopProductInventory.Product_Item_ID = WastageMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
		text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		text += "INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
		text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		text += " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
		text += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN (";
		text += "  SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus";
		text += "   FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
		text += "   Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
		if (chkApplyDate.Checked)
		{
			text = text + "  AND  (tblPhysicalInventoryChecks.check_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
		text += "  ) WastagePlus ON tblShopProductInventory.Product_Item_ID = WastagePlus.Product_Item_ID AND tblShopProductInventory.shop_id = WastagePlus.Shop_id LEFT OUTER JOIN (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
		text += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
		text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.receive_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
		text = text + " WHERE (tblShopProductInventory.Product_Item_ID IN (" + Conversions.ToString(lngProductItemID) + ")) AND (tblShopProductInventory.shop_id In (" + Conversions.ToString(sngShopID) + "))";
		rsStockBal = new DALReports().GetDataTable(text);
	}

	private void TotalStockOut()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblShopProductInventory.Product_Item_ID , ISNULL(StrDispatched.StrDispatchedQty, 0) + ISNULL(TotSales.TotSales, 0)  - ISNULL(WastageMinus.WastageMinus, 0) - ISNULL(AdjustmentMinus.AdjustmentMinus, 0) AS StockOut";
		strSQL += " FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " WHERE (transaction_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
		strSQL += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItems.net_dispatch_qty ) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id  ";
		if (chkApplyDate.Checked)
		{
		}
		strSQL += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID LEFT OUTER JOIN (  ";
		strSQL += " SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastageMinus";
		strSQL += "  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
		strSQL += " Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND  (tblPhysicalInventoryChecks.check_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
		strSQL += " ) WastageMinus ON tblShopProductInventory.shop_id = WastageMinus.Shop_id AND tblShopProductInventory.Product_Item_ID = WastageMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
		strSQL += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		strSQL += " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
		strSQL += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		strSQL += " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
		strSQL += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN   ";
		strSQL += "   (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
		strSQL += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
		strSQL += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
		strSQL = strSQL + " WHERE (tblShopProductInventory.Product_Item_ID IN (" + Conversions.ToString(lngProductItemID) + ")) AND (tblShopProductInventory.shop_id In (" + Conversions.ToString(sngShopID) + "))";
		rsStockOut = new DALReports().GetDataTable(strSQL);
	}

	private void StockOut_AdjustmentMinus()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, tblStrs.str_master_id AS MasterSTR, tblStrs.str_number, tblStrItemAdjustment.str_Shop_Adj AS AdjustmentMinus FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		strSQL = strSQL + " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL = strSQL + " AND tblStrs.dispatch_shop_id = " + Conversions.ToString(sngShopID) + " AND tblStrItemAdjustment.str_Shop_Adj < 0 AND tblStrs.dispatch_status = 'Inventory Adjusted'";
		rsStockOut_AdjustmentMinus = new DALReports().GetDataTable(strSQL);
	}

	private void StockOut_WastageMinus()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id, 'PhyInv Wastage' AS Wastage_code, 'PhyInv Wastage' AS Wastage_name, - (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS Qty, tblPhysicalInventoryChecks.check_date  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id  WHERE     (tblPhysicalInventoryItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (tblPhysicalInventoryChecks.shop_id =  " + Conversions.ToString(sngShopID) + ") AND (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity > 0)";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		rsStockOut_WastageMinus = new DALReports().GetDataTable(strSQL);
	}

	private void StockOut_Sales()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, tblSales.sale_date AS Dated, tblSalesLineItems.sale_id AS InvoiceNo, tblSalesLineItems.qty AS Sale_qty FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE tblSalesLineItems.is_return_item = 0 AND tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL = strSQL + " AND tblSalesLineItems.shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY tblSales.sale_date";
		rsStockOut_Sales = new DALReports().GetDataTable(strSQL);
	}

	private void StockOut_StrDispatched()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, tblStrs.dispatch_date, tblStrs.str_master_id AS MasterStr, tblStrs.str_number, tblStrItems.net_dispatch_qty  AS StrDispatchedQty, tblStrs.str_status, tblStrItems.dispatch_quantity AS OrigionalDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		strSQL = strSQL + " AND tblStrs.dispatch_shop_id = " + Conversions.ToString(sngShopID) + " AND (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Adjusted' OR tblStrs.dispatch_status = 'Inventory Update') ORDER BY tblStrs.dispatch_date, tblStrs.str_master_id, tblStrs.str_number";
		rsStockOut_StrDispatched = new DALReports().GetDataTable(strSQL);
	}

	private void TotalStockIn()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		string text = "SELECT tblShopProductInventory.Product_Item_ID , ISNULL(Production.Production, 0) + ISNULL(StrReceive.StrReceivedQty, 0) - ISNULL(TotReturns.TotReturns, 0) + ISNULL(WastagePlus.WastagePlus, 0) + ISNULL(AdjustmentPlus.AdjustmentPlus, 0) AS StockIn";
		text += " FROM (SELECT Product_Item_ID, shop_id, SUM(transfer_quantity) AS Production FROM tblProductionInventory ";
		if (chkApplyDate.Checked)
		{
			text = text + " WHERE (transaction_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY Product_Item_ID, shop_id) Production RIGHT OUTER JOIN tblDefCombinitions INNER JOIN tblProductItem ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID LEFT OUTER JOIN ";
		text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItems.net_dispatch_qty) AS StrDispatchedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id  ";
		if (chkApplyDate.Checked)
		{
		}
		text += " WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id) StrDispatched ON  tblShopProductInventory.shop_id = StrDispatched.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = StrDispatched.Product_Item_ID LEFT OUTER JOIN (SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (tblSalesLineItems.is_return_item = 0) ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotSales ON tblShopProductInventory.shop_id = TotSales.shop_id AND tblShopProductInventory.Product_Item_ID = TotSales.Product_Item_ID  ";
		text += "  LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentMinus ";
		text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		text += " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) < 0) AdjustmentMinus ON tblShopProductInventory.shop_id = AdjustmentMinus.dispatch_shop_id AND tblShopProductInventory.Product_Item_ID = AdjustmentMinus.Product_Item_ID LEFT OUTER JOIN (SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, SUM(tblStrItemAdjustment.str_Shop_Adj) AS AdjustmentPlus ";
		text += " FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			text += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		text += " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.dispatch_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ") ";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id HAVING SUM(tblStrItemAdjustment.str_Shop_Adj) > 0) AdjustmentPlus ON tblShopProductInventory.Product_Item_ID = AdjustmentPlus.Product_Item_ID AND ";
		text += " tblShopProductInventory.shop_id = AdjustmentPlus.dispatch_shop_id LEFT OUTER JOIN (  ";
		text += "  SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id,  - SUM (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus";
		text += "   FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id";
		text += "   Where (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
		if (chkApplyDate.Checked)
		{
			text = text + "  AND  (tblPhysicalInventoryChecks.check_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += "  Group by tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id";
		text += "  ) WastagePlus ON tblShopProductInventory.Product_Item_ID = WastagePlus.Product_Item_ID AND tblShopProductInventory.shop_id = WastagePlus.Shop_id LEFT OUTER JOIN (SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS TotReturns FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE (tblSalesLineItems.is_return_item <> 0) ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id) TotReturns ";
		text += " ON tblShopProductInventory.Product_Item_ID = TotReturns.Product_Item_ID AND tblShopProductInventory.shop_id = TotReturns.shop_id LEFT OUTER JOIN ";
		text += " (SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, SUM(tblStrItems.receive_quantity) AS StrReceivedQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE (tblStrs.receive_status = 'Received') ";
		if (chkApplyDate.Checked)
		{
			text = text + " AND (tblStrs.receive_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		text += " GROUP BY tblStrItems.Product_Item_ID, tblStrs.receive_shop_id) StrReceive ON  tblShopProductInventory.Product_Item_ID = StrReceive.Product_Item_ID AND tblShopProductInventory.shop_id = StrReceive.receive_shop_id ON  Production.shop_id = tblShopProductInventory.shop_id AND Production.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
		text = text + " WHERE (tblShopProductInventory.Product_Item_ID IN (" + Conversions.ToString(lngProductItemID) + ")) AND (tblShopProductInventory.shop_id In (" + Conversions.ToString(sngShopID) + "))";
		rsStockIn = new DALReports().GetDataTable(text);
	}

	private void StockIn_AdjustmentPlus()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblStrItems.Product_Item_ID, tblStrs.dispatch_shop_id, tblStrs.str_master_id AS MasterSTR, tblStrs.str_number, tblStrItemAdjustment.str_Shop_Adj AS AdjustmentPlus FROM tblStrItemAdjustment INNER JOIN tblStrItems ON tblStrItemAdjustment.str_item_id = tblStrItems.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
		if (global::Utility.Utility.gblnDataLogEntry)
		{
			strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
		}
		strSQL = strSQL + " INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL = strSQL + " AND tblStrs.dispatch_shop_id = " + Conversions.ToString(sngShopID) + " AND tblStrItemAdjustment.str_Shop_Adj > 0 AND tblStrs.dispatch_status = 'Inventory Adjusted'";
		rsStockIn_AdjustmentPlus = new DALReports().GetDataTable(strSQL);
	}

	private void StockIn_WastagePlus()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT     tblPhysicalInventoryItems.Product_Item_ID, tblPhysicalInventoryChecks.shop_id, 'PhyInv Wastage' AS Wastage_code, 'PhyInv Wastage' AS Wastage_name, - (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS WastagePlus, tblPhysicalInventoryChecks.check_date  FROM         tblPhysicalInventoryItems INNER JOIN  tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id AND tblPhysicalInventoryItems.shop_id = tblPhysicalInventoryChecks.shop_id  WHERE     (tblPhysicalInventoryItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (tblPhysicalInventoryChecks.shop_id =  " + Conversions.ToString(sngShopID) + ") AND (tblPhysicalInventoryChecks.status = 'Close') AND                       (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity < 0)";
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		rsStockIn_WastagePlus = new DALReports().GetDataTable(strSQL);
	}

	private void StockIn_SaleReturn()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, tblSales.sale_date AS Dated, tblSalesLineItems.sale_id AS InvoiceNo, tblSalesLineItems.qty * - 1 AS Return_qty FROM tblSalesLineItems INNER JOIN tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id WHERE tblSalesLineItems.is_return_item <> 0 AND tblSalesLineItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL = strSQL + " AND tblSalesLineItems.shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY tblSales.sale_date";
		rsStockIn_SaleReturns = new DALReports().GetDataTable(strSQL);
	}

	private void StockIn_StrReceived()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT tblStrItems.Product_Item_ID, tblStrs.receive_shop_id, tblStrs.receive_date, tblStrs.str_master_id AS MasterStr, tblStrs.str_number, tblStrItems.receive_quantity AS StrReceivedQty, tblStrs.str_status FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id WHERE tblStrs.receive_status = 'Received' AND tblStrItems.Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL = strSQL + " AND tblStrs.receive_shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY tblStrs.receive_date, tblStrs.str_master_id, tblStrs.str_number";
		rsStockIn_StrReceived = new DALReports().GetDataTable(strSQL);
	}

	private DataTable StockIn_Production()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		strSQL = "SELECT Product_Item_ID, shop_id, transaction_date, Batch_No, transfer_quantity AS Production, comments FROM tblProductionInventory WHERE Product_Item_ID = " + Conversions.ToString(lngProductItemID);
		if (chkApplyDate.Checked)
		{
			strSQL = strSQL + " AND (transaction_date BETWEEN " + Strings.Format(date, pbDateFormat) + " AND " + Strings.Format(date2, pbDateFormat) + ")";
		}
		strSQL = strSQL + " AND shop_id = " + Conversions.ToString(sngShopID) + " ORDER BY transaction_date, Batch_No";
		rsShopAndProducts = new DALReports().GetDataTable(strSQL);
		return rsShopAndProducts;
	}

	private bool funSetShopAndProducts()
	{
		DateTime date = dtpFromDate.Value.Date;
		DateTime date2 = dtpToDate.Value.Date;
		bool result = true;
		if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
		{
			strSQL = "SELECT tblShopProductInventory.Product_Item_ID, tblShopProductInventory.shop_id, tblDefShops.shop_code, tblDefShops.shop_name, tblDefProducts.Product_number As BarCode, tblDefProducts.item_name AS ProductName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS ProductCombinitinoCode, tblDefCombinitions.field_code AS ColorCode FROM tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(sngShopID) + " AND tblShopProductInventory.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
		}
		else
		{
			strSQL = "SELECT tblShopProductInventory.Product_Item_ID, tblShopProductInventory.shop_id, tblDefShops.shop_code, tblDefShops.shop_name, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code As BarCode, tblDefProducts.item_name AS ProductName, tblDefSizes.field_code AS SizeCode, tblDefCombinitions.field_code AS ProductCombinitinoCode, tblDefCombinitions.field_code AS ColorCode FROM tblDefShops INNER JOIN tblShopProductInventory ON tblDefShops.shop_id = tblShopProductInventory.shop_id INNER JOIN tblProductItem ON tblShopProductInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id  WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(sngShopID) + " AND tblShopProductInventory.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
		}
		rsShopAndProducts = new DALReports().GetDataTable(strSQL);
		return result;
	}

	private void InsertDataInTempTables()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				DateTime date = dtpFromDate.Value.Date;
				DateTime date2 = dtpToDate.Value.Date;
				strSQL = "    if exists(select * from sysobjects where name = 'TmpTotalProduction' and xtype in ('U')) drop table TmpTotalProduction ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.item_name, tblDefProducts.Product_number AS ProductCode, tblProductionInventory.transaction_date, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, tblProductionInventory.Batch_No, tblProductionInventory.transfer_quantity, tblProductionInventory.comments, tblSupplierInvoice.invoice_no, tblDefSuppliers.field_name into TmpTotalProduction FROM tblProductionInventory INNER JOIN tblDefShops ON tblProductionInventory.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id LEFT  OUTER JOIN  tblSupplierInvoice  On tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No AND tblSupplierInvoice.shop_id = tblProductionInventory.shop_id Left OUTER JOIN   tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id  WHERE (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") ";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblProductionInventory.transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY tblProductionInventory.transaction_date";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.item_name, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductionInventory.transaction_date, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, tblProductionInventory.Batch_No, tblProductionInventory.transfer_quantity, tblProductionInventory.comments,  tblSupplierInvoice.invoice_no, tblDefSuppliers.field_name into TmpTotalProduction FROM tblProductionInventory INNER JOIN tblDefShops ON tblProductionInventory.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id LEFT  OUTER JOIN  tblSupplierInvoice  On tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No AND tblSupplierInvoice.shop_id = tblProductionInventory.shop_id Left OUTER JOIN   tblDefSuppliers ON tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id  WHERE (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") ";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblProductionInventory.transaction_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY tblProductionInventory.transaction_date";
				}
				string commandText = strSQL;
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(transfer_quantity,0)) from TmpTotalProduction ";
				DataRow dataRow = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow != null)
				{
					TotProduction = (int)Math.Round(Conversion.Val(dataRow[0].ToString()));
				}
				else
				{
					TotProduction = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpDispatch' and xtype in ('U')) drop table TmpDispatch ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL += "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblStrs.dispatch_shop_id AS ShopID, tblDefShops.shop_code AS DispatchShop, tblDefShops1.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, ISNULL(tblStrItems.net_dispatch_qty, 0)  AS dispatch_quantity, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrItemAdjustment.str_Shop_Adj, tblStrs.dispatch_date, tblStrs.receive_date, tblStrItems.net_dispatch_qty AS OrigionalDispatched into TmpDispatch FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
					if (global::Utility.Utility.gblnDataLogEntry)
					{
						strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
					}
					strSQL = strSQL + " WHERE (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") ";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " AND (tblDefShopGroups.field_name = 'Packing Shop') AND (tblStrs.dispatch_status <> 'Awaited') AND (tblStrs.dispatch_status <> 'In Process') ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				else
				{
					strSQL += "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblStrs.dispatch_shop_id AS ShopID, tblDefShops.shop_code AS DispatchShop, tblDefShops1.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, ISNULL(tblStrItems.net_dispatch_qty, 0)  AS dispatch_quantity, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrItemAdjustment.str_Shop_Adj, tblStrs.dispatch_date, tblStrs.receive_date, tblStrItems.net_dispatch_qty AS OrigionalDispatched into TmpDispatch FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID ";
					if (global::Utility.Utility.gblnDataLogEntry)
					{
						strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
					}
					strSQL = strSQL + " WHERE (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " AND (tblDefShopGroups.field_name = 'Packing Shop') AND (tblStrs.dispatch_status <> 'Awaited') AND (tblStrs.dispatch_status <> 'In Process') ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				string commandText2 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
				strSQL = "Select  Sum(case when (str_status='Adjustment') then isnull(receive_quantity,0) else isnull(str_Shop_Adj,0) end),Sum(isnull(dispatch_quantity,0)) from TmpDispatch ";
				DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow2 != null)
				{
					TotDisp = (int)Math.Round(Conversion.Val(dataRow2[1].ToString()));
					TotDiff = (int)Math.Round(Conversion.Val(dataRow2[0].ToString()));
					TotDisp -= TotDiff;
				}
				else
				{
					TotDisp = 0;
					TotDiff = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpReceive' and xtype in ('U')) drop table TmpReceive ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_id, tblProductItem.size_id, tblProductItem.Combinition_id, tblDefShops1.shop_code AS DispatchShop, tblDefShops.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, tblStrItems.net_dispatch_qty, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrs.dispatch_date, tblStrs.receive_date into TmpReceive FROM tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id INNER JOIN tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.receive_shop_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.dispatch_shop_id = tblDefShops1.shop_id ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id WHERE (tblDefShopGroups.field_name = 'Packing Shop') AND (tblStrs.receive_status = 'Received') AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_id, tblProductItem.size_id, tblProductItem.Combinition_id, tblDefShops1.shop_code AS DispatchShop, tblDefShops.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, tblStrItems.net_dispatch_qty, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrs.dispatch_date, tblStrs.receive_date into TmpReceive FROM tblProductItem INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id INNER JOIN tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.receive_shop_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.dispatch_shop_id = tblDefShops1.shop_id ON tblProductItem.Product_Item_ID = tblStrItems.Product_Item_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id WHERE (tblDefShopGroups.field_name = 'Packing Shop') AND (tblStrs.receive_status = 'Received') AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				string commandText3 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(receive_quantity,0)) from TmpReceive ";
				DataRow dataRow3 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow3 != null)
				{
					TotRec = (int)Math.Round(Conversion.Val(dataRow3[0].ToString()));
				}
				else
				{
					TotRec = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpLosses' and xtype in ('U')) drop table TmpLosses ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, 'PhyInv Wastage' AS WastageCode, tblPhysicalInventoryChecks.check_date,  - (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS Loss  into TmpLosses FROM tblPhysicalInventoryItems INNER JOIN    tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id ON  tblPhysicalInventoryItems.shop_id = tblDefShops.shop_id  INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id and tblPhysicalInventoryChecks.shop_id = tblDefShops.shop_id INNER JOIN   tblDefProducts                         INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON   tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE tblDefShopGroups.field_name = 'Packing Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) <> 0) and tblPhysicalInventoryChecks.status='Close'";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY WastageCode";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, 'PhyInv Wastage' AS WastageCode, tblPhysicalInventoryChecks.check_date,  -( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) AS Loss  into TmpLosses FROM tblPhysicalInventoryItems INNER JOIN    tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id ON  tblPhysicalInventoryItems.shop_id = tblDefShops.shop_id  INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id  and tblPhysicalInventoryChecks.shop_id = tblDefShops.shop_id INNER JOIN   tblDefProducts                         INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON   tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE tblDefShopGroups.field_name = 'Packing Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) <> 0)and tblPhysicalInventoryChecks.status='Close'";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY WastageCode";
				}
				string commandText4 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(Loss,0)) from TmpLosses ";
				DataRow dataRow4 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow4 != null)
				{
					TotLosses = (int)Math.Round(Conversion.Val(dataRow4[0].ToString()));
				}
				else
				{
					TotLosses = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpDispatchRetail' and xtype in ('U')) drop table TmpDispatchRetail ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL += "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblStrs.dispatch_shop_id AS ShopID, tblDefShops.shop_code AS DispatchShop, tblDefShops1.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, ISNULL(tblStrItems.net_dispatch_qty, 0)  AS dispatch_quantity, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrItemAdjustment.str_Shop_Adj, tblStrs.dispatch_date, tblStrs.receive_date, tblStrItems.net_dispatch_qty AS OrgDispatched into TmpDispatchRetail FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID";
					if (global::Utility.Utility.gblnDataLogEntry)
					{
						strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
					}
					strSQL = strSQL + " WHERE (tblDefShopGroups.field_name = 'Sales Shop') AND (tblStrs.dispatch_status <> 'Awaited') AND (tblStrs.dispatch_status <> 'In Process') AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				else
				{
					strSQL += "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblStrs.dispatch_shop_id AS ShopID, tblDefShops.shop_code AS DispatchShop, tblDefShops1.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, ISNULL(tblStrItems.net_dispatch_qty, 0)  AS dispatch_quantity, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrItemAdjustment.str_Shop_Adj, tblStrs.dispatch_date, tblStrs.receive_date, tblStrItems.net_dispatch_qty AS OrgDispatched into TmpDispatchRetail FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id INNER JOIN tblDefShopGroups ON tblDefShops.shop_group_id = tblDefShopGroups.shop_group_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.receive_shop_id = tblDefShops1.shop_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  LEFT OUTER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID";
					if (global::Utility.Utility.gblnDataLogEntry)
					{
						strSQL += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
					}
					strSQL = strSQL + " WHERE (tblDefShopGroups.field_name = 'Sales Shop') AND (tblStrs.dispatch_status <> 'Awaited') AND (tblStrs.dispatch_status <> 'In Process') AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				string commandText5 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
				strSQL = "Select  Sum(case when (str_status='Adjustment') then isnull(receive_quantity,0) else isnull(str_Shop_Adj,0) end),Sum(isnull(dispatch_quantity,0)) from TmpDispatchRetail ";
				DataRow dataRow5 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow5 != null)
				{
					TotDispRetail = (int)Math.Round(Conversion.Val(dataRow5[1].ToString()));
					TotDispDiffRetail = (int)Math.Round(Conversion.Val(dataRow5[0].ToString()));
					TotDispRetail += TotDispDiffRetail;
				}
				else
				{
					TotDispDiffRetail = 0;
					TotDispRetail = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpReceiveRetail' and xtype in ('U')) drop table TmpReceiveRetail ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops1.shop_code AS DispatchShop, tblDefShops.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, tblStrItems.net_dispatch_qty, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrs.dispatch_date, tblStrs.receive_date into TmpReceiveRetail FROM tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id INNER JOIN tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.receive_shop_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.dispatch_shop_id = tblDefShops1.shop_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id WHERE tblDefShopGroups.field_name = 'Sales Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " AND tblStrs.receive_status = 'Received' ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops1.shop_code AS DispatchShop, tblDefShops.shop_code AS ReceiveShop, tblStrs.str_master_id, tblStrs.str_number, tblStrItems.net_dispatch_qty, tblStrItems.receive_quantity, tblStrs.str_status, tblStrs.dispatch_status, tblStrs.receive_status, tblStrs.dispatch_date, tblStrs.receive_date into TmpReceiveRetail FROM tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id INNER JOIN tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id ON tblDefShops.shop_id = tblStrs.receive_shop_id INNER JOIN tblDefShops tblDefShops1 ON tblStrs.dispatch_shop_id = tblDefShops1.shop_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id WHERE tblDefShopGroups.field_name = 'Sales Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.receive_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " AND tblStrs.receive_status = 'Received' ORDER BY tblStrs.str_master_id, tblStrs.str_number";
				}
				string commandText6 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(receive_quantity,0)) from TmpReceiveRetail ";
				DataRow dataRow6 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow6 != null)
				{
					TotRecRetail = (int)Math.Round(Conversion.Val(dataRow6[0].ToString()));
				}
				else
				{
					TotRecRetail = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpSales' and xtype in ('U')) drop table TmpSales ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblSales.sale_date, tblDefShops.shop_code, tblSalesLineItems.qty, tblMemberInfo.member_no, tblSales.sale_id into TmpSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.member_no = tblMemberInfo.member_no  WHERE (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " ORDER BY tblSales.sale_date";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblSales.sale_date, tblDefShops.shop_code, tblSalesLineItems.qty, tblMemberInfo.member_no, tblSales.sale_id into TmpSales FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id LEFT OUTER JOIN tblMemberInfo ON tblSales.member_id = tblMemberInfo.member_id AND tblSales.member_no = tblMemberInfo.member_no  WHERE (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " ORDER BY tblSales.sale_date";
				}
				string commandText7 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(qty,0)) from TmpSales ";
				DataRow dataRow7 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow7 != null)
				{
					NetSales = (int)Math.Round(Conversion.Val(dataRow7[0].ToString()));
				}
				else
				{
					NetSales = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpLossesRetail' and xtype in ('U')) drop table TmpLossesRetail ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, 'PhyInv Wastage' AS WastageCode, tblPhysicalInventoryChecks.check_date,  - (tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS Loss  into TmpLossesRetail FROM tblPhysicalInventoryItems INNER JOIN    tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id ON  tblPhysicalInventoryItems.shop_id = tblDefShops.shop_id  INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id and tblPhysicalInventoryChecks.shop_id = tblDefShops.shop_id INNER JOIN   tblDefProducts                         INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON   tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE tblDefShopGroups.field_name <> 'Packing Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) <> 0) and tblPhysicalInventoryChecks.status='Close'";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY WastageCode";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, 'PhyInv Wastage' AS WastageCode, tblPhysicalInventoryChecks.check_date,  -( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) AS Loss  into TmpLossesRetail FROM tblPhysicalInventoryItems INNER JOIN    tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id ON  tblPhysicalInventoryItems.shop_id = tblDefShops.shop_id  INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id  and tblPhysicalInventoryChecks.shop_id = tblDefShops.shop_id INNER JOIN   tblDefProducts                         INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON   tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE tblDefShopGroups.field_name <> 'Packing Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ") AND (( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) <> 0)and tblPhysicalInventoryChecks.status='Close'";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY WastageCode";
				}
				string commandText8 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(Loss,0)) from TmpLossesRetail ";
				DataRow dataRow8 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow8 != null)
				{
					TotLossesRetail = (int)Math.Round(Conversion.Val(dataRow8[0].ToString()));
				}
				else
				{
					TotLossesRetail = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpIntransit' and xtype in ('U')) drop table TmpIntransit ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, SUM(tblStrItems.net_dispatch_qty) AS In_Transit_A into TmpIntransit FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id WHERE tblStrs.receive_status = 'Awaited' AND tblStrs.dispatch_status = 'Dispatched' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " GROUP BY tblDefProducts.Product_number";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, SUM(tblStrItems.net_dispatch_qty) AS In_Transit_A into TmpIntransit FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id WHERE tblStrs.receive_status = 'Awaited' AND tblStrs.dispatch_status = 'Dispatched' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblStrs.dispatch_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')";
					}
					strSQL += " GROUP BY tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code";
				}
				string commandText9 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(In_Transit_A,0)) from TmpIntransit ";
				DataRow dataRow9 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow9 != null)
				{
					InTransit = (int)Math.Round(Conversion.Val(dataRow9[0].ToString()));
				}
				else
				{
					InTransit = 0;
				}
				strSQL = "    if exists(select * from sysobjects where name = 'TmpLossesPacking' and xtype in ('U')) drop table TmpLossesPacking ";
				if (Operators.CompareString(Strings.UCase(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "TRUE", TextCompare: false) == 0)
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, 'PhyInv Wastage' AS WastageCode, tblPhysicalInventoryChecks.check_date,  -( tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity) AS Loss  into TmpLossesPacking FROM tblPhysicalInventoryItems INNER JOIN    tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id ON  tblPhysicalInventoryItems.shop_id = tblDefShops.shop_id INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id INNER JOIN   tblDefProducts                         INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON   tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE tblDefShopGroups.field_name = 'Packing Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "')  ";
					}
					strSQL += " ORDER BY WastageCode";
				}
				else
				{
					strSQL = strSQL + "SELECT tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblProductItem.Product_ID, tblProductItem.Size_ID, tblProductItem.Combinition_ID, tblDefShops.shop_code, 'PhyInv Wastage' AS WastageCode, tblPhysicalInventoryChecks.check_date,  -(tblPhysicalInventoryItems.System_Quantity - tblPhysicalInventoryItems.Physical_Quantity ) AS Loss  into TmpLossesPacking FROM tblPhysicalInventoryItems INNER JOIN    tblDefShopGroups INNER JOIN tblDefShops ON tblDefShopGroups.shop_group_id = tblDefShops.shop_group_id ON  tblPhysicalInventoryItems.shop_id = tblDefShops.shop_id INNER JOIN tblPhysicalInventoryChecks ON tblPhysicalInventoryItems.pcheck_id = tblPhysicalInventoryChecks.pcheck_id INNER JOIN   tblDefProducts                         INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id ON   tblPhysicalInventoryItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE tblDefShopGroups.field_name = 'Packing Shop' AND (tblProductItem.Product_Item_ID = " + Conversions.ToString(lngProductItemID) + ")";
					if (chkApplyDate.Checked)
					{
						strSQL = strSQL + " AND (tblPhysicalInventoryChecks.check_date BETWEEN '" + Strings.Format(date, pbDateFormat) + "' AND '" + Strings.Format(date2, pbDateFormat) + "') ";
					}
					strSQL += " ORDER BY WastageCode";
				}
				string commandText10 = strSQL;
				RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
				strSQL = "Select Sum(isnull(Loss,0)) from TmpLossesPacking ";
				DataRow dataRow10 = new DAL.DALReports().ReturnDataRow(strSQL, sqlTransaction);
				if (dataRow10 != null)
				{
					StrLosses = (int)Math.Round(Conversion.Val(dataRow10[0].ToString()));
				}
				else
				{
					StrLosses = 0;
				}
				sqlTransaction.Commit();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox(ex2.Message);
				sqlTransaction.Rollback();
				ProjectData.ClearProjectError();
			}
			finally
			{
				sqlConnection.Close();
			}
		}
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 365))
			{
				dtpFromDate.Value = dtpFromDate.Value.AddYears(-1);
			}
			chkApplyDate_CheckedChanged(this, null);
			SetButtonImages();
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.StartDateTimePicker = dtpFromDate;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpToDate;
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalePersonWiseSalesReport_Activated(object sender, EventArgs e)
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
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

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
	}

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkApplyDate_CheckedChanged(object sender, EventArgs e)
	{
		dtpFromDate.Enabled = chkApplyDate.Checked;
		dtpToDate.Enabled = chkApplyDate.Checked;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		lngProductItemID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value);
		if (Conversion.Val(lngProductItemID) == 0.0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectPrdValidation"));
			return;
		}
		InsertDataInTempTables();
		FunAddReportPramaters();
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
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 365))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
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
