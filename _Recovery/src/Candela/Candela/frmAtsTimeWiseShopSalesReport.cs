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
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmAtsTimeWiseShopSalesReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity,
		Rate,
		Amount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("GroupBox13")]
	private GroupBox _GroupBox13;

	[AccessedThroughProperty("optQty")]
	private RadioButton _optQty;

	[AccessedThroughProperty("optValue")]
	private RadioButton _optValue;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("optSalesReturn")]
	private RadioButton _optSalesReturn;

	[AccessedThroughProperty("optReturn")]
	private RadioButton _optReturn;

	[AccessedThroughProperty("optSales")]
	private RadioButton _optSales;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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

	[AccessedThroughProperty("btnRptPrint")]
	private Button _btnRptPrint;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpTimeTo")]
	private DateTimePicker _dtpTimeTo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpTimeFrom")]
	private DateTimePicker _dtpTimeFrom;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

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

	internal virtual GroupBox GroupBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox13 = value;
		}
	}

	internal virtual RadioButton optQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _optQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optQty = value;
		}
	}

	internal virtual RadioButton optValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _optValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optValue = value;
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

	internal virtual RadioButton optSalesReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSalesReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSalesReturn = value;
		}
	}

	internal virtual RadioButton optReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _optReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optReturn = value;
		}
	}

	internal virtual RadioButton optSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSales = value;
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
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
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

	internal virtual Button btnRptPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRptPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRptPrint_Click;
			if (_btnRptPrint != null)
			{
				_btnRptPrint.Click -= value2;
			}
			_btnRptPrint = value;
			if (_btnRptPrint != null)
			{
				_btnRptPrint.Click += value2;
			}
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

	internal virtual DateTimePicker dtpTimeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTimeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTimeTo = value;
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

	internal virtual DateTimePicker dtpTimeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTimeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTimeFrom = value;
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

	public frmAtsTimeWiseShopSalesReport()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnRptPrint = new System.Windows.Forms.Button();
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
		this.GroupBox13 = new System.Windows.Forms.GroupBox();
		this.optQty = new System.Windows.Forms.RadioButton();
		this.optValue = new System.Windows.Forms.RadioButton();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.optSalesReturn = new System.Windows.Forms.RadioButton();
		this.optReturn = new System.Windows.Forms.RadioButton();
		this.optSales = new System.Windows.Forms.RadioButton();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.dtpTimeTo = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpTimeFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox13.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(4, 1);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(544, 24);
		label2.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "C-64 Clock Wise Shop Sales Report";
		this.Panel1.Controls.Add(this.btnRptPrint);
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
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
		System.Windows.Forms.Button button = this.btnRptPrint;
		location = new System.Drawing.Point(911, 1);
		button.Location = location;
		this.btnRptPrint.Name = "btnRptPrint";
		System.Windows.Forms.Button button2 = this.btnRptPrint;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnRptPrint.TabIndex = 10;
		this.btnRptPrint.Tag = "HideText";
		this.btnRptPrint.Text = " ";
		this.btnRptPrint.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 10;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox13);
		this.TabPgCriteria.Controls.Add(this.GroupBox12);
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
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 461);
		button23.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button24.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox13.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox13.Controls.Add(this.optQty);
		this.GroupBox13.Controls.Add(this.optValue);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox13;
		location = new System.Drawing.Point(413, 462);
		groupBox.Location = location;
		this.GroupBox13.Name = "GroupBox13";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox13;
		size = new System.Drawing.Size(357, 38);
		groupBox2.Size = size;
		this.GroupBox13.TabIndex = 4;
		this.GroupBox13.TabStop = false;
		this.GroupBox13.Text = "View Option";
		System.Windows.Forms.RadioButton radioButton = this.optQty;
		location = new System.Drawing.Point(205, 11);
		radioButton.Location = location;
		this.optQty.Name = "optQty";
		System.Windows.Forms.RadioButton radioButton2 = this.optQty;
		size = new System.Drawing.Size(128, 24);
		radioButton2.Size = size;
		this.optQty.TabIndex = 1;
		this.optQty.Text = "By Qty";
		this.optQty.UseVisualStyleBackColor = true;
		this.optValue.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optValue;
		location = new System.Drawing.Point(26, 15);
		radioButton3.Location = location;
		this.optValue.Name = "optValue";
		System.Windows.Forms.RadioButton radioButton4 = this.optValue;
		size = new System.Drawing.Size(136, 18);
		radioButton4.Size = size;
		this.optValue.TabIndex = 0;
		this.optValue.TabStop = true;
		this.optValue.Text = "By Value";
		this.optValue.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.optSalesReturn);
		this.GroupBox12.Controls.Add(this.optReturn);
		this.GroupBox12.Controls.Add(this.optSales);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox12;
		location = new System.Drawing.Point(5, 462);
		groupBox3.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox12;
		size = new System.Drawing.Size(404, 38);
		groupBox4.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.optSalesReturn.Checked = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optSalesReturn;
		location = new System.Drawing.Point(6, 11);
		radioButton5.Location = location;
		this.optSalesReturn.Name = "optSalesReturn";
		System.Windows.Forms.RadioButton radioButton6 = this.optSalesReturn;
		size = new System.Drawing.Size(118, 24);
		radioButton6.Size = size;
		this.optSalesReturn.TabIndex = 0;
		this.optSalesReturn.TabStop = true;
		this.optSalesReturn.Text = "Sales &&  Return";
		this.optSalesReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optReturn;
		location = new System.Drawing.Point(281, 11);
		radioButton7.Location = location;
		this.optReturn.Name = "optReturn";
		System.Windows.Forms.RadioButton radioButton8 = this.optReturn;
		size = new System.Drawing.Size(112, 24);
		radioButton8.Size = size;
		this.optReturn.TabIndex = 2;
		this.optReturn.Text = "Returns Only";
		this.optReturn.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optSales;
		location = new System.Drawing.Point(147, 11);
		radioButton9.Location = location;
		this.optSales.Name = "optSales";
		System.Windows.Forms.RadioButton radioButton10 = this.optSales;
		size = new System.Drawing.Size(112, 24);
		radioButton10.Size = size;
		this.optSales.TabIndex = 1;
		this.optSales.Text = "Sales Only";
		this.optSales.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox5.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 450);
		groupBox6.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 436);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(765, 64);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.dtpTimeTo);
		this.GroupBox5.Controls.Add(this.Label3);
		this.GroupBox5.Controls.Add(this.dtpTimeFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(263, 9);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(233, 43);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Time Range";
		this.dtpTimeTo.CustomFormat = "hh tt";
		this.dtpTimeTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTimeTo;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpTimeTo.Name = "dtpTimeTo";
		this.dtpTimeTo.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTimeTo;
		size = new System.Drawing.Size(98, 20);
		dateTimePicker2.Size = size;
		this.dtpTimeTo.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(105, 16);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpTimeFrom.CustomFormat = "hh tt";
		this.dtpTimeFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTimeFrom;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpTimeFrom.Name = "dtpTimeFrom";
		this.dtpTimeFrom.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTimeFrom;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpTimeFrom.TabIndex = 0;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker5.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker6.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker7.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker8.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(5, 76);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(767, 380);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 355);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 503);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox15.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox16.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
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
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(786, 30);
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
		this.UiCtrlReportTemplate1.TabIndex = 0;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 28);
		panel5.Size = size;
		this.Panel2.TabIndex = 13;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 746);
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
		this.Name = "frmAtsTimeWiseShopSalesReport";
		this.Text = "C-64 Clock Wise Shop Sales Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox13.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
		btnRptPrint.ImageList = ModUtlVariables.gobjMyBigImageListForOperationBar;
		btnRptPrint.ImageKey = "Print";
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
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfo.ListItem.DataSource = new AtsInventorySnapshotDal().GetShops(ModUtlVariables.gObjUserInfo);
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
				if (column.Index > 0)
				{
					column.AggregateFunction = AggregateFunction.Sum;
					column.HeaderAlignment = TextAlignment.Far;
					column.TextAlignment = TextAlignment.Far;
					if (optQty.Checked)
					{
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					}
					else
					{
						column.FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						column.TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					}
				}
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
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
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (!(dtpTimeFrom.Value.TimeOfDay > dtpTimeTo.Value.TimeOfDay))
			{
				if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					ctrlProductSelection.lstLineItems.ListItem.Focus();
					return false;
				}
				if (lstShopInfo.ListItem.SelectedItems.Count == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					lstShopInfo.ListItem.Focus();
					return false;
				}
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
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		checked
		{
			try
			{
				AtsTimeWiseShopSalesReportDal atsTimeWiseShopSalesReportDal = new AtsTimeWiseShopSalesReportDal();
				int num = grdAllRecords.RowCount - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					GridEXRow row = grdAllRecords.GetRow(num2);
					if (row.RowType == RowType.Record)
					{
						string text = Conversions.ToString(row.Cells[0].Value);
						int num5 = grdAllRecords.RootTable.Columns.Count - 2;
						int num6 = 1;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							if (Conversion.Val(RuntimeHelpers.GetObjectValue(row.Cells[num6].Value)) != 0.0)
							{
								DateTime dateTime = Conversions.ToDate(grdAllRecords.RootTable.Columns[num6].Caption);
								double num8 = Conversions.ToDouble(row.Cells[num6].Value);
								string commandText = " INSERT INTO tblSalesReport(shopname, [Month], Sales, StartDate, EndDate) VALUES     ('Group','" + Conversions.ToString(dateTime) + "','" + Conversions.ToString(num8) + "','" + dtpFromDate.Value.Date.ToString("yyyy-MMM-dd") + "', '" + dtpToDate.Value.Date.ToString("yyyy-MMM-dd") + "') ";
								long RecrodAffected = 0L;
								SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
							}
							num6++;
						}
					}
					row = null;
					num2++;
				}
				sqlTransaction.Commit();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				throw ex2;
			}
			return true;
		}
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
		hashtable.Add("ReportPath", "\\Sales Reports\\rptShopClockWiseSales.rpt");
		hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		hashtable.Add("ShowHeader", "True");
		hashtable.Add("ShowAddress", "True");
		hashtable.Add("ExportRights", "True");
		hashtable.Add("PrintRights", "True");
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void OldShowResult()
	{
		checked
		{
			try
			{
				int num = (int)DateAndTime.DateDiff(DateInterval.Month, dtpFromDate.Value, dtpToDate.Value);
				DateTime dateTime = dtpFromDate.Value.Date;
				int num2 = num;
				int num3 = 1;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 <= num5)
					{
						Interaction.MsgBox(dateTime.ToString("MMM") + "-" + Conversions.ToString(dateTime.Year));
						dateTime = dateTime.AddMonths(1);
						num3++;
						continue;
					}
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
	}

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			AtsTimeWiseShopSalesReportDal atsTimeWiseShopSalesReportDal = new AtsTimeWiseShopSalesReportDal();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = new DataTable();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			string text = "SELECT     TOP 100 PERCENT dbo.tblDefShops.shop_id, dbo.tblDefShops.shop_name,ltrim(left(right(convert(varchar, dbo.tblSales.sale_date,100),7),2)) +' '+ right(convert(varchar, dbo.tblSales.sale_date,100),2)  AS SalesDate,  SUM(ISNULL(dbo.tblSalesLineItems.product_discount_amount, 0) * ISNULL(dbo.tblSalesLineItems.qty, 0)) AS Discount,  SUM(ISNULL(dbo.tblSalesLineItems.qty, 0)) AS qty, SUM(ISNULL(dbo.tblSalesLineItems.Unit_price * dbo.tblSalesLineItems.qty, 0)) AS SalesAmt,  SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0)) AS Mem_Discount,  SUM(ISNULL(dbo.tblSalesLineItems.product_mkt_Discount, 0)) AS mark_discount, SUM(ISNULL(dbo.tblSalesLineItems.product_adj_Discount, 0))  AS adjustment_amount FROM         dbo.tblDefProducts INNER JOIN dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND  dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id INNER JOIN dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id INNER JOIN dbo.tblProductItem ON dbo.tblSalesLineItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID ON  dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID  INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id WHERE     tblSales.shop_id in (" + lstShopInfo.SelectedIDs + ")  and ( dbo.tblSales.sale_date >= '" + dtpFromDate.Value.Date.ToString("dd/MMM/yyyy") + " 00:00:00.000') AND (  dbo.tblSales.sale_date <= '" + dtpToDate.Value.Date.ToString("dd/MMM/yyyy") + " 23:59:59.000') ";
			if (ctrlProductSelection.WhereString.Length > 0)
			{
				text = text + " and " + ctrlProductSelection.WhereString.ToString();
			}
			if (optReturn.Checked)
			{
				text += " AND tblsaleslineitems.qty < 0 ";
			}
			else if (optSales.Checked)
			{
				text += " AND tblsaleslineitems.qty > 0 ";
			}
			Application.DoEvents();
			text += "GROUP BY dbo.tblDefShops.shop_id, dbo.tblDefShops.shop_name, ltrim(left(right(convert(varchar, dbo.tblSales.sale_date,100),7),2)) +' '+ right(convert(varchar, dbo.tblSales.sale_date,100),2)  ORDER BY dbo.tblDefShops.shop_name desc ";
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Rows.Clear();
			}
			Application.DoEvents();
			Application.DoEvents();
			dataTable = atsTimeWiseShopSalesReportDal.GetDataTable(text);
			text = "";
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			dataTable = atsTimeWiseShopSalesReportDal.MakeDAteAsColumn(dataTable, dtpTimeFrom.Value, dtpTimeTo.Value, Conversions.ToString(Interaction.IIf(optQty.Checked, "Qty", "Value")));
			grdAllRecords.DataSource = null;
			if (grdAllRecords.RootTable != null)
			{
				grdAllRecords.RootTable.Columns.Clear();
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabCategoryWiseSalesReport.SelectTab(TabPgResult);
					Cursor = Cursors.Default;
					btnRptPrint.Enabled = true;
					Application.DoEvents();
					ApplyGridSettings();
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Clock Wise Shop Sales Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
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
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			btnRptPrint.Enabled = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			SetButtonImages();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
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
			else if (e.Control & (e.KeyCode == Keys.P))
			{
				if (btnRptPrint.Enabled)
				{
					EventArgs e2 = new EventArgs();
					btnRptPrint_Click(btnRptPrint, e2);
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

	private void btnRptPrint_Click(object sender, EventArgs e)
	{
		if (IsValidate())
		{
			string strSql = "DELETE FROM tblSalesReport";
			AtsTimeWiseShopSalesReportDal atsTimeWiseShopSalesReportDal = new AtsTimeWiseShopSalesReportDal();
			if (atsTimeWiseShopSalesReportDal.ExecuteQuery(strSql) && Save())
			{
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				optSalesReturn.Checked = true;
				optValue.Checked = true;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 365))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddYears(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
				dtpTimeFrom.Value = Conversions.ToDate("17-Dec-14 10:12 AM");
				dtpTimeTo.Value = Conversions.ToDate("17-Dec-14 11:12 PM");
			}
			else
			{
				optSalesReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSalesReturn.Name)["Key_Values"]);
				optSales.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSales.Name)["Key_Values"]);
				optReturn.Checked = Conversions.ToBoolean(tbl.Rows.Find(optReturn.Name)["Key_Values"]);
				optValue.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSalesReturn.Name)["Key_Values"]);
				optQty.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSalesReturn.Name)["Key_Values"]);
				dtpTimeFrom.Value = Conversions.ToDate(tbl.Rows.Find(dtpTimeFrom.Name)["Key_Values"]);
				dtpTimeTo.Value = Conversions.ToDate(tbl.Rows.Find(dtpTimeTo.Name)["Key_Values"]);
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
