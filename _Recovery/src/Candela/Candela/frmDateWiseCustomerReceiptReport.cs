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
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDateWiseCustomerReceiptReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridCustomerReceipt
	{
		CustomerReceiptID,
		CustomerCode,
		CustomerName,
		ReceiptNo,
		TransactionDate,
		TransactionType,
		Amount,
		PaymentType,
		CreditCard,
		BankName,
		ChequeNo,
		PaymentTypeID,
		Comments,
		RefNo,
		ShopID,
		CustomerID,
		CreditLimit,
		CreditCardID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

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

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("UiCtrlCustomerCode")]
	private uiCtrlCustomerCode _UiCtrlCustomerCode;

	[AccessedThroughProperty("txtCustomerName")]
	private TextBox _txtCustomerName;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("grpCustomer")]
	private GroupBox _grpCustomer;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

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

	private DateTime VarClosingDate;

	private string strExpense;

	private string strShops;

	private DataTable ObjReportDataTable;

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
			TabControlCancelEventHandler value2 = TabCategoryWiseSalesReport_Selecting;
			if (_TabCategoryWiseSalesReport != null)
			{
				_TabCategoryWiseSalesReport.Selecting -= value2;
			}
			_TabCategoryWiseSalesReport = value;
			if (_TabCategoryWiseSalesReport != null)
			{
				_TabCategoryWiseSalesReport.Selecting += value2;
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

	internal virtual uiCtrlCustomerCode UiCtrlCustomerCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlCustomerCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlCustomerCode.Customer obj = UiCtrlCustomerCode1_GetCustomer;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.GetCustomer -= obj;
			}
			_UiCtrlCustomerCode = value;
			if (_UiCtrlCustomerCode != null)
			{
				_UiCtrlCustomerCode.GetCustomer += obj;
			}
		}
	}

	internal virtual TextBox txtCustomerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerName = value;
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
			EventHandler value2 = btnPrint_Click;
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

	internal virtual GroupBox grpCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomer = value;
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

	[DebuggerNonUserCode]
	public frmDateWiseCustomerReceiptReport()
	{
		base.Resize += frmDateWiseCustomerReceiptReport_Resize;
		base.Activated += frmDateWiseCustomerReceiptReport_Activated;
		base.KeyDown += frmDateWiseCustomerReceiptReport_KeyDown;
		base.Load += frmDateWiseCustomerReceiptReport_Load;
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
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrint = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.lblMDIShopSelection = new System.Windows.Forms.Label();
		this.txtCustomerName = new System.Windows.Forms.TextBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.grpCustomer = new System.Windows.Forms.GroupBox();
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.lstPercent = new Candela.uiListControl();
		this.lstArea = new Candela.uiListControl();
		this.lstCity = new Candela.uiListControl();
		this.lstGroups = new Candela.uiListControl();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlCustomerCode = new Candela.uiCtrlCustomerCode();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.grpCustomer.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnPrevious;
		System.Drawing.Point location = new System.Drawing.Point(66, 0);
		button.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button2 = this.btnPrevious;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button3.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button4 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button5.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button6 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnPrint);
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
		location = new System.Drawing.Point(4, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 19;
		this.btnPrint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button7 = this.btnPrint;
		location = new System.Drawing.Point(714, 1);
		button7.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button8 = this.btnPrint;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrint.TabIndex = 17;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(765, 433);
		button23.Location = location;
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		button24.Margin = margin;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button25 = this.btnGenerateReport;
		size = new System.Drawing.Size(188, 42);
		button25.Size = size;
		this.btnGenerateReport.TabIndex = 9;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(5, 6);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(726, 24);
		label2.Size = size;
		this.Label2.TabIndex = 18;
		this.Label2.Text = "A-09 Date Wise Customer Receipt/Payment Report";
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
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.txtCustomerName);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.grpCustomer);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 3);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox2.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1002, 483);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.lstPercent);
		this.GroupBox3.Controls.Add(this.ddlShop);
		this.GroupBox3.Controls.Add(this.lblMDIShopSelection);
		this.GroupBox3.Controls.Add(this.lstArea);
		this.GroupBox3.Controls.Add(this.lstCity);
		this.GroupBox3.Controls.Add(this.lstGroups);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(16, 146);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(983, 281);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 34;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Customer Filter Criteria";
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
		System.Windows.Forms.TextBox textBox = this.txtCustomerName;
		location = new System.Drawing.Point(208, 105);
		textBox.Location = location;
		this.txtCustomerName.MaxLength = 50;
		this.txtCustomerName.Name = "txtCustomerName";
		this.txtCustomerName.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.txtCustomerName;
		size = new System.Drawing.Size(168, 22);
		textBox2.Size = size;
		this.txtCustomerName.TabIndex = 10;
		this.txtCustomerName.TabStop = false;
		this.txtCustomerName.Tag = "";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(16, 21);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(278, 43);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 7;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(122, 16);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(15, 14);
		label6.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.grpCustomer.Controls.Add(this.UiCtrlCustomerCode);
		System.Windows.Forms.GroupBox groupBox9 = this.grpCustomer;
		location = new System.Drawing.Point(16, 83);
		groupBox9.Location = location;
		this.grpCustomer.Name = "grpCustomer";
		System.Windows.Forms.GroupBox groupBox10 = this.grpCustomer;
		size = new System.Drawing.Size(376, 59);
		groupBox10.Size = size;
		this.grpCustomer.TabIndex = 12;
		this.grpCustomer.TabStop = false;
		this.grpCustomer.Text = "Customer";
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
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
		this.TabCategoryWiseSalesReport.TabIndex = 17;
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
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 23);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 489);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(7, 7);
		groupBox11.Location = location;
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox12.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox13.Padding = margin;
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 479);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 1;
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
		size = new System.Drawing.Size(989, 417);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, -1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1033, 35);
		panel5.Size = size;
		this.Panel2.TabIndex = 20;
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
		this.UiCtrlReportTemplate1.TabIndex = 16;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.lstPercent.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstPercent.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstPercent.BackColor = System.Drawing.Color.Transparent;
		this.lstPercent.disableWhenChecked = false;
		this.lstPercent.FBREnabled = false;
		this.lstPercent.HeadingLabelName = null;
		this.lstPercent.HeadingText = "Member Types";
		Candela.uiListControl obj = this.lstPercent;
		location = new System.Drawing.Point(191, 34);
		obj.Location = location;
		this.lstPercent.Name = "lstPercent";
		this.lstPercent.OnlyActiveShops = false;
		this.lstPercent.OnlyReplicatedShops = false;
		this.lstPercent.ShopOwnerID = null;
		this.lstPercent.ShowAddNewButton = false;
		this.lstPercent.ShowFilterButton = true;
		this.lstPercent.ShowInverse = true;
		this.lstPercent.ShowMagnifierButton = false;
		this.lstPercent.ShowNoCheck = false;
		this.lstPercent.ShowResetAllButton = false;
		this.lstPercent.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstPercent;
		size = new System.Drawing.Size(159, 199);
		obj2.Size = size;
		this.lstPercent.TabIndex = 32;
		this.lstPercent.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstArea.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstArea.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstArea.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstArea.BackColor = System.Drawing.Color.Transparent;
		this.lstArea.disableWhenChecked = true;
		this.lstArea.FBREnabled = false;
		this.lstArea.HeadingLabelName = null;
		this.lstArea.HeadingText = "Area";
		Candela.uiListControl obj3 = this.lstArea;
		location = new System.Drawing.Point(707, 34);
		obj3.Location = location;
		this.lstArea.Name = "lstArea";
		this.lstArea.OnlyActiveShops = false;
		this.lstArea.OnlyReplicatedShops = false;
		this.lstArea.ShopOwnerID = null;
		this.lstArea.ShowAddNewButton = false;
		this.lstArea.ShowFilterButton = true;
		this.lstArea.ShowInverse = true;
		this.lstArea.ShowMagnifierButton = false;
		this.lstArea.ShowNoCheck = false;
		this.lstArea.ShowResetAllButton = false;
		this.lstArea.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstArea;
		size = new System.Drawing.Size(159, 199);
		obj4.Size = size;
		this.lstArea.TabIndex = 2;
		this.lstArea.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCity.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCity.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCity.BackColor = System.Drawing.Color.Transparent;
		this.lstCity.disableWhenChecked = true;
		this.lstCity.FBREnabled = false;
		this.lstCity.HeadingLabelName = null;
		this.lstCity.HeadingText = "City";
		Candela.uiListControl obj5 = this.lstCity;
		location = new System.Drawing.Point(533, 34);
		obj5.Location = location;
		this.lstCity.Name = "lstCity";
		this.lstCity.OnlyActiveShops = false;
		this.lstCity.OnlyReplicatedShops = false;
		this.lstCity.ShopOwnerID = null;
		this.lstCity.ShowAddNewButton = false;
		this.lstCity.ShowFilterButton = true;
		this.lstCity.ShowInverse = true;
		this.lstCity.ShowMagnifierButton = false;
		this.lstCity.ShowNoCheck = false;
		this.lstCity.ShowResetAllButton = false;
		this.lstCity.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCity;
		size = new System.Drawing.Size(159, 199);
		obj6.Size = size;
		this.lstCity.TabIndex = 1;
		this.lstCity.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstGroups.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstGroups.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGroups.BackColor = System.Drawing.Color.Transparent;
		this.lstGroups.disableWhenChecked = true;
		this.lstGroups.FBREnabled = false;
		this.lstGroups.HeadingLabelName = null;
		this.lstGroups.HeadingText = "Group";
		Candela.uiListControl obj7 = this.lstGroups;
		location = new System.Drawing.Point(363, 34);
		obj7.Location = location;
		this.lstGroups.Name = "lstGroups";
		this.lstGroups.OnlyActiveShops = false;
		this.lstGroups.OnlyReplicatedShops = false;
		this.lstGroups.ShopOwnerID = null;
		this.lstGroups.ShowAddNewButton = false;
		this.lstGroups.ShowFilterButton = true;
		this.lstGroups.ShowInverse = true;
		this.lstGroups.ShowMagnifierButton = false;
		this.lstGroups.ShowNoCheck = false;
		this.lstGroups.ShowResetAllButton = false;
		this.lstGroups.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstGroups;
		size = new System.Drawing.Size(159, 199);
		obj8.Size = size;
		this.lstGroups.TabIndex = 0;
		this.lstGroups.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj9 = this.lstShopInfo;
		location = new System.Drawing.Point(765, 20);
		obj9.Location = location;
		Candela.uiListControl obj10 = this.lstShopInfo;
		margin = new System.Windows.Forms.Padding(12, 3, 12, 3);
		obj10.Margin = margin;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = false;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = false;
		Candela.uiListControl obj11 = this.lstShopInfo;
		size = new System.Drawing.Size(221, 185);
		obj11.Size = size;
		this.lstShopInfo.TabIndex = 11;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UiCtrlCustomerCode.Allow_CreditSale_On_AllShops = "False";
		this.UiCtrlCustomerCode.Alternate_Card_No = null;
		this.UiCtrlCustomerCode.ApplyCustomerTypeSecurity = false;
		Candela.uiCtrlCustomerCode obj12 = this.UiCtrlCustomerCode;
		decimal card_Cash_Discount = new decimal(new int[4] { 0, 0, 0, 0 });
		obj12.Card_Cash_Discount = card_Cash_Discount;
		card_Cash_Discount = (this.UiCtrlCustomerCode.Card_Points = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Card_Status = false;
		this.UiCtrlCustomerCode.CustomerAddress = null;
		this.UiCtrlCustomerCode.CustomerCreditLimit = 0L;
		this.UiCtrlCustomerCode.customerEmailAddress = null;
		this.UiCtrlCustomerCode.CustomerID = 0;
		this.UiCtrlCustomerCode.CustomerName = null;
		this.UiCtrlCustomerCode.CustomerTypeID = 0;
		this.UiCtrlCustomerCode.DiscountPercentage = 0.0;
		this.UiCtrlCustomerCode.EnableCustomerCardSecurity = false;
		this.UiCtrlCustomerCode.EnableSecurity = false;
		Candela.uiCtrlCustomerCode obj13 = this.UiCtrlCustomerCode;
		System.DateTime expiryDate = new System.DateTime(0L);
		obj13.ExpiryDate = expiryDate;
		this.UiCtrlCustomerCode.FilterByShopID = 0;
		this.UiCtrlCustomerCode.HaveEndDate = false;
		this.UiCtrlCustomerCode.HelpKeyPressed = false;
		this.UiCtrlCustomerCode.isCreditAllow = false;
		this.UiCtrlCustomerCode.IsHomeDelivery = false;
		this.UiCtrlCustomerCode.IsShopUser = false;
		Candela.uiCtrlCustomerCode obj14 = this.UiCtrlCustomerCode;
		location = new System.Drawing.Point(5, 21);
		obj14.Location = location;
		this.UiCtrlCustomerCode.MAKCustomer_discount = 0.0;
		Candela.uiCtrlCustomerCode obj15 = this.UiCtrlCustomerCode;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		obj15.Margin = margin;
		this.UiCtrlCustomerCode.Min_PointFor_Redemption = 0;
		this.UiCtrlCustomerCode.Mobile_Network = 0;
		this.UiCtrlCustomerCode.MobilePhone = null;
		this.UiCtrlCustomerCode.Name = "UiCtrlCustomerCode";
		this.UiCtrlCustomerCode.NICNO = null;
		this.UiCtrlCustomerCode.NTNNO = null;
		card_Cash_Discount = (this.UiCtrlCustomerCode.One_Point_Value = new decimal(new int[4] { 0, 0, 0, 0 }));
		this.UiCtrlCustomerCode.Pin_Code = null;
		this.UiCtrlCustomerCode.ScanningMode = Candela.uiCtrlCustomerCode.CardsFromat.OldCards;
		this.UiCtrlCustomerCode.SelectedCustomerShopID = 0;
		this.UiCtrlCustomerCode.ShowAddCustomer = false;
		this.UiCtrlCustomerCode.ShowOnlyCreditCustomers = false;
		this.UiCtrlCustomerCode.ShowTerminatedCustomers = true;
		Candela.uiCtrlCustomerCode obj16 = this.UiCtrlCustomerCode;
		size = new System.Drawing.Size(175, 22);
		obj16.Size = size;
		this.UiCtrlCustomerCode.TabIndex = 8;
		this.UiCtrlCustomerCode.Tag = null;
		this.UiCtrlCustomerCode.ValidateByIds = false;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.KeyPreview = true;
		this.Name = "frmDateWiseCustomerReceiptReport";
		this.Text = "A-09 Date Wise Customer Receipt/Payment Report";
		this.Panel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.grpCustomer.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public string FunAddReportCriteria()
	{
		string value = "{tblMemberReceipts.receipt_no} = '" + Conversions.ToString(Convert.ToInt32(grdAllRecords.GetRow().Cells[3].Text)) + "'";
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportCriteria, value);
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
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			hashtable.Add("DataTable", dataTable);
			global::Utility.Utility.gReportDataTable = dataTable;
			hashtable.Add("strCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			if (Operators.CompareString(Label2.Text, "A-09 Date Wise Customer Receipt/Payment Report", TextCompare: false) == 0)
			{
				hashtable.Add("ReportPath", "\\Customer Reports\\CustomerCashReceipt.rpt");
				hashtable.Add("@member_id", grdAllRecords.GetRow().Cells[15].Text);
				hashtable.Add("@shop_id", grdAllRecords.GetRow().Cells[14].Text);
				hashtable.Add("@date", VarClosingDate.ToString("yyyy/MM/dd"));
				hashtable.Add("@cust_name", grdAllRecords.GetRow().Cells[2].Text);
			}
			else
			{
				hashtable.Add("ReportPath", "\\Customer Reports\\rptCustomerReceipt.rpt");
				hashtable.Add("Fromdate", dtpFromDate.Value.ToString("yyyy/MM/dd"));
				hashtable.Add("Todate", dtpToDate.Value.ToString("yyyy/MM/dd"));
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
		grdAllRecords.RootTable.Columns[3].FormatString = "";
		grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdAllRecords.RootTable.Columns[0].Visible = false;
		grdAllRecords.RootTable.Columns[15].Visible = false;
		grdAllRecords.RootTable.Columns[2].Width = 180;
		grdAllRecords.RootTable.Columns[14].Visible = false;
		grdAllRecords.RootTable.Columns[16].Visible = false;
		grdAllRecords.RootTable.Columns[11].Visible = false;
		grdAllRecords.RootTable.Columns[17].Visible = false;
		grdAllRecords.RootTable.Columns[3].Width = 150;
		grdAllRecords.RootTable.Columns[4].Width = 160;
		grdAllRecords.RootTable.Columns[6].Width = 140;
		grdAllRecords.RootTable.Columns[9].Width = 150;
		grdAllRecords.RootTable.Columns[10].Width = 120;
		grdAllRecords.RootTable.Columns[7].Width = 120;
		grdAllRecords.RootTable.Columns[12].Width = 450;
		grdAllRecords.RootTable.Columns[8].Width = 120;
		grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
		grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.None;
		grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
		grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
		grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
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
		try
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

	private void frmDateWiseCustomerReceiptReport_Activated(object sender, EventArgs e)
	{
	}

	private void frmDateWiseCustomerReceiptReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmDateWiseCustomerReceiptReport_Load(object sender, EventArgs e)
	{
		try
		{
			if ((Operators.CompareString(Label2.Text, "A-09 Date Wise Customer Receipt/Payment Report(For Receipt Printer)", TextCompare: false) == 0) | (Operators.CompareString(Label2.Text, "A-09 Date Wise Customer Receipt/Payment Report", TextCompare: false) == 0))
			{
				btnPrint.Visible = false;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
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
			lstShopInfo.ConfigureControl();
			lstShopInfo.Visible = false;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate() && IsValidate())
			{
				ShowResult();
				UiCtrlGridBar1.txtGridTitle.Text = "Date Wise Customer Receipt/Payment Report, From - " + Strings.FormatDateTime(dtpFromDate.Value, DateFormat.ShortDate) + " To - " + Strings.FormatDateTime(dtpToDate.Value, DateFormat.ShortDate);
				if ((grdAllRecords.RecordCount > 0) & (Operators.CompareString(Label2.Text, "A-09 Date Wise Customer Receipt/Payment Report(For Receipt Printer)", TextCompare: false) == 0))
				{
					btnPrint.Visible = true;
				}
				else
				{
					btnPrint.Visible = false;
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
			string text = "SELECT tblMemberReceipts.member_receipt_id AS [Customer Payment ID], RIGHT('000' + tblDefShops.ShopMembershipCode, 3) + '-' + RIGHT('000000' + CONVERT(varchar(6), tblMemberInfo.member_no), 6) + '-' + RIGHT('0' + CONVERT(varchar(2), tblMemberInfo.card_duplicate_no), 2) AS [Customer Code], tblMemberInfo.member_name AS [Customer Name], tblMemberReceipts.receipt_no AS [Transaction #], tblMemberReceipts.transaction_date AS [Transaction Date], substring(tblMemberReceipts.transaction_type,5,len(tblMemberReceipts.transaction_type)) as [Transaction Type], CONVERT(Numeric(20, 0),ROUND(tblMemberReceipts.amount, 0)) * case when(tblMemberReceipts.transaction_type = 'CustPayment') then -1 else 1 end AS [Transaction Amount], cboTableCollection.ENGL_US AS [Payment Type], tblDefCreditCards.field_name AS [Credit Card], tblMemberReceipts.bank_name AS [Bank Name], tblMemberReceipts.cheque_no AS [Cheque No], tblMemberReceipts.payment_type_id AS [Payment Type_ID], tblMemberReceipts.comments AS Comments, case when (charindex('-', reverse(tblMemberReceipts.comments)) > 0) then reverse(left(reverse(tblMemberReceipts.comments), charindex('-', reverse(tblMemberReceipts.comments)) -1)) else '' end as [Ref No], tblMemberReceipts.shop_id AS [Shop ID], tblMemberReceipts.member_id AS [Customer ID], tblMemberInfo.credit_limit AS [Credit Limit], tblMemberReceipts.CreditCard_ID AS [Credit Card ID] FROM dbo.cboTableCollection INNER JOIN dbo.tblMemberReceipts ON dbo.cboTableCollection.cboID = dbo.tblMemberReceipts.payment_type_id INNER JOIN dbo.tblMemberInfo ON dbo.tblMemberReceipts.member_id = dbo.tblMemberInfo.member_id AND dbo.tblMemberReceipts.MemberShop_id = dbo.tblMemberInfo.shop_id INNER JOIN dbo.tblDefShops ON dbo.tblMemberInfo.shop_id = dbo.tblDefShops.shop_id INNER JOIN dbo.tblDefMemberTypes ON dbo.tblMemberInfo.member_type_id = dbo.tblDefMemberTypes.member_type_id LEFT OUTER JOIN dbo.tblDefCreditCards ON dbo.tblMemberReceipts.CreditCard_ID = dbo.tblDefCreditCards.credit_card_id WHERE CboTableName='tblPaymentType' AND dbo.tblMemberReceipts.transaction_date BETWEEN '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + " 23:59:59' ";
			if (Conversions.ToBoolean(Operators.NotObject((Conversions.ToBoolean(string.IsNullOrEmpty(Conversions.ToString(ddlShop.SelectedValue))) || Conversions.ToBoolean(Operators.CompareObjectEqual(ddlShop.SelectedValue, "0", TextCompare: false))) ? ((object)true) : ((object)false))))
			{
				text = Conversions.ToString(Operators.ConcatenateObject(text, Operators.ConcatenateObject(Operators.ConcatenateObject("AND tblMemberReceipts.shop_id = ", ddlShop.SelectedValue), " ")));
			}
			if (!string.IsNullOrEmpty(lstCity.SelectedIDs))
			{
				text = text + "AND tblMemberInfo.city_ID IN (" + lstCity.SelectedIDs + ") ";
			}
			if (!string.IsNullOrEmpty(lstArea.SelectedIDs))
			{
				text = text + "AND tblMemberInfo.City_Area_ID IN (" + lstArea.SelectedIDs + ") ";
			}
			if (!string.IsNullOrEmpty(lstGroups.SelectedIDs))
			{
				text = text + "AND tblMemberInfo.group_id IN (" + lstGroups.SelectedIDs + ") ";
			}
			if (!string.IsNullOrEmpty(lstPercent.SelectedIDs))
			{
				text = text + "AND tblMemberInfo.member_type_id IN (" + lstPercent.SelectedIDs + ") ";
			}
			if (UiCtrlCustomerCode.CustomerID > 0)
			{
				text = text + "AND (tblMemberReceipts.member_id = " + Conversions.ToString(UiCtrlCustomerCode.CustomerID) + ") AND (tblMemberReceipts.MemberShop_id = '" + Conversions.ToString(UiCtrlCustomerCode.SelectedCustomerShopID) + "')";
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.ClearStructure();
			grdAllRecords.RetrieveStructure();
			if (grdAllRecords.RecordCount > 0)
			{
				Cursor = Cursors.Default;
				ApplyGridSettings();
				grdAllRecords.Row = 0;
				UiCtrlGridBar1.txtGridTitle.Text = "Date Wise Customer Receipt/Payment Report";
				double num = 0.0;
				num = Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[13], AggregateFunction.Sum))), global::Utility.Utility.gintAmountRound);
				grdAllRecords.GetTotalRow().Cells[13].Text = Strings.Format(Math.Round(num, global::Utility.Utility.gintAmountRound), Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
				TabCategoryWiseSalesReport.SelectedIndex = 1;
			}
			else
			{
				ApplyGridSettings();
				ModUtlGlobalFunctions.EndProgressBar(this);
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

	private void frmDateWiseCustomerReceiptReport_Resize(object sender, EventArgs e)
	{
	}

	private void UiCtrlCustomerCode1_GetCustomer(uiCtrlCustomerCode sender)
	{
		try
		{
			if (UiCtrlCustomerCode.CustomerID > 0)
			{
				txtCustomerName.Text = UiCtrlCustomerCode.CustomerName;
			}
			else
			{
				txtCustomerName.Text = "";
			}
			if (UiCtrlCustomerCode.Text.Length >= 1)
			{
				string[] array = Strings.Split(UiCtrlCustomerCode.Text, "-", -1, CompareMethod.Text);
				string text = array[0];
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
		{
			grdAllRecords.Row = checked(grdAllRecords.Row - 1);
			return;
		}
		VarClosingDate = new CustomerReceiptDAL().GetLastClosing(Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecords.GetRow().Cells[15].Value)));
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
				UiCtrlCustomerCode.txtCustomerCode.Text = Conversions.ToString(tbl.Rows.Find(UiCtrlCustomerCode.Name)["Key_Values"]);
				txtCustomerName.Text = Conversions.ToString(tbl.Rows.Find(txtCustomerName.Name)["Key_Values"]);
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

	private void btnPrint_Click(object sender, EventArgs e)
	{
		FunAddReportPramaters();
		rptViewer rptViewer2 = new rptViewer();
		rptViewer2.Text = Label2.Text;
		rptViewer2.Show();
	}

	private void TabCategoryWiseSalesReport_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (grdAllRecords.RecordCount <= 0)
		{
			e.Cancel = true;
		}
	}
}
