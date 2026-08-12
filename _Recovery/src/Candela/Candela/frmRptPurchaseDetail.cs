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
public class frmRptPurchaseDetail : Form, IGeneral
{
	public enum EnumGridPurchase
	{
		Shop,
		ShopID,
		Supplier,
		BatchNo,
		InvoiceDate,
		CostPrice,
		InvoiceQty,
		Discount,
		SalesTax,
		GrossAmt,
		AdvanceTax,
		LoadingExp,
		FreightExp,
		OtherExp,
		AdjustmentAmt,
		InvoiceAmount,
		GRN_Insertion_Date,
		GRN_LastUpdation_Date,
		InvoiceNo,
		BillNo,
		BillDate,
		DueDate,
		PONo,
		PODate,
		Comments
	}

	public enum EnumGridReturn
	{
		Shop,
		ShopID,
		Supplier,
		ReturnDate,
		ReturnNo,
		ReturnBatchNo,
		Comments,
		RtnQty,
		RtnAmount
	}

	public enum EnumGridItems
	{
		ShopID,
		BatchNo,
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		PackQty,
		Qty,
		PRate,
		Disc,
		STax,
		NPRate,
		RPrice,
		FOC,
		PAmt,
		STaxAmt,
		ProductItemID,
		ProductBatch,
		ProductExpiry
	}

	public enum EnumGridGRNWise
	{
		Shop,
		Supplier,
		InvoiceDate,
		InvoiceNo,
		BillNo,
		BillDate,
		DueDate,
		ShopID,
		BatchNo,
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		PackQty,
		Qty,
		PRate,
		Disc,
		STax,
		NPRate,
		RPrice,
		FOC,
		PAmt,
		STaxAmt
	}

	public enum EnumGridReturnWise
	{
		Shop,
		ShopID,
		Supplier,
		ReturnDate,
		ReturnNo,
		BatchNo,
		ProductNo,
		ProductCode,
		ProductName,
		Color,
		Size,
		PackQty,
		Qty,
		PRate,
		Disc,
		STax,
		NPRate,
		RPrice,
		FOC,
		PAmt,
		STaxAmt
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpReportOption")]
	private GroupBox _grpReportOption;

	[AccessedThroughProperty("optGRN")]
	private RadioButton _optGRN;

	[AccessedThroughProperty("optItem")]
	private RadioButton _optItem;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkCredit")]
	private CheckBox _chkCredit;

	[AccessedThroughProperty("chkCash")]
	private CheckBox _chkCash;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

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

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("OptReturn")]
	private RadioButton _OptReturn;

	[AccessedThroughProperty("OptPurchase")]
	private RadioButton _OptPurchase;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private StringBuilder strSQL;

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

	internal virtual GroupBox grpReportOption
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpReportOption;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpReportOption = value;
		}
	}

	internal virtual RadioButton optGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _optGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optGRN = value;
		}
	}

	internal virtual RadioButton optItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _optItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optItem = value;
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

	internal virtual CheckBox chkCredit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCredit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCredit = value;
		}
	}

	internal virtual CheckBox chkCash
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkCash = value;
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
			_chkProductDetail = value;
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

	internal virtual RadioButton OptReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptReturn = value;
		}
	}

	internal virtual RadioButton OptPurchase
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptPurchase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptPurchase = value;
		}
	}

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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
	public frmRptPurchaseDetail()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.KeyDown += frmDefCity_KeyDown;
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
		this.Label3 = new System.Windows.Forms.Label();
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.lblName = new System.Windows.Forms.Label();
		this.grpReportOption = new System.Windows.Forms.GroupBox();
		this.optGRN = new System.Windows.Forms.RadioButton();
		this.optItem = new System.Windows.Forms.RadioButton();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkCredit = new System.Windows.Forms.CheckBox();
		this.chkCash = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.OptReturn = new System.Windows.Forms.RadioButton();
		this.OptPurchase = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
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
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpReportOption.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label3;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		System.Drawing.Size size = new System.Drawing.Size(542, 24);
		label2.Size = size;
		this.Label3.TabIndex = 10;
		this.Label3.Text = "F-05 Purchase Detail Report";
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 33);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 11;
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
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 456);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 448);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 425);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 13;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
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
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.cboSupplier);
		this.GroupBox3.Controls.Add(this.lblName);
		this.GroupBox3.Controls.Add(this.grpReportOption);
		this.GroupBox3.Controls.Add(this.GroupBox6);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 110);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.cboSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(338, 74);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(166, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 5;
		this.cboSupplier.Tag = "";
		System.Windows.Forms.Label label3 = this.lblName;
		location = new System.Drawing.Point(260, 77);
		label3.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label4 = this.lblName;
		size = new System.Drawing.Size(84, 15);
		label4.Size = size;
		this.lblName.TabIndex = 4;
		this.lblName.Text = "Supplier";
		this.grpReportOption.BackColor = System.Drawing.SystemColors.Control;
		this.grpReportOption.Controls.Add(this.optGRN);
		this.grpReportOption.Controls.Add(this.optItem);
		System.Windows.Forms.GroupBox groupBox5 = this.grpReportOption;
		location = new System.Drawing.Point(9, 61);
		groupBox5.Location = location;
		this.grpReportOption.Name = "grpReportOption";
		System.Windows.Forms.GroupBox groupBox6 = this.grpReportOption;
		size = new System.Drawing.Size(241, 43);
		groupBox6.Size = size;
		this.grpReportOption.TabIndex = 3;
		this.grpReportOption.TabStop = false;
		this.grpReportOption.Text = "Report Option";
		this.optGRN.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optGRN;
		location = new System.Drawing.Point(14, 14);
		radioButton.Location = location;
		this.optGRN.Name = "optGRN";
		System.Windows.Forms.RadioButton radioButton2 = this.optGRN;
		size = new System.Drawing.Size(98, 21);
		radioButton2.Size = size;
		this.optGRN.TabIndex = 0;
		this.optGRN.TabStop = true;
		this.optGRN.Text = "GRN/Return wise";
		this.optGRN.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optItem;
		location = new System.Drawing.Point(127, 15);
		radioButton3.Location = location;
		this.optItem.Name = "optItem";
		System.Windows.Forms.RadioButton radioButton4 = this.optItem;
		size = new System.Drawing.Size(96, 19);
		radioButton4.Size = size;
		this.optItem.TabIndex = 1;
		this.optItem.Text = "Item wise";
		this.optItem.UseVisualStyleBackColor = true;
		this.GroupBox6.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox6.Controls.Add(this.chkCredit);
		this.GroupBox6.Controls.Add(this.chkCash);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(510, 9);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(248, 43);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 3;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Payment Mode";
		this.chkCredit.Checked = true;
		this.chkCredit.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCredit;
		location = new System.Drawing.Point(123, 19);
		checkBox3.Location = location;
		this.chkCredit.Name = "chkCredit";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCredit;
		size = new System.Drawing.Size(109, 17);
		checkBox4.Size = size;
		this.chkCredit.TabIndex = 1;
		this.chkCredit.Text = "Credit";
		this.chkCredit.UseVisualStyleBackColor = true;
		this.chkCash.Checked = true;
		this.chkCash.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox5 = this.chkCash;
		location = new System.Drawing.Point(6, 19);
		checkBox5.Location = location;
		this.chkCash.Name = "chkCash";
		System.Windows.Forms.CheckBox checkBox6 = this.chkCash;
		size = new System.Drawing.Size(108, 17);
		checkBox6.Size = size;
		this.chkCash.TabIndex = 0;
		this.chkCash.Text = "Cash";
		this.chkCash.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.OptReturn);
		this.GroupBox5.Controls.Add(this.OptPurchase);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(263, 9);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(241, 43);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Transaction Type";
		System.Windows.Forms.RadioButton optReturn = this.OptReturn;
		location = new System.Drawing.Point(127, 16);
		optReturn.Location = location;
		this.OptReturn.Name = "OptReturn";
		System.Windows.Forms.RadioButton optReturn2 = this.OptReturn;
		size = new System.Drawing.Size(86, 20);
		optReturn2.Size = size;
		this.OptReturn.TabIndex = 3;
		this.OptReturn.Text = "Return";
		this.OptReturn.UseVisualStyleBackColor = true;
		this.OptPurchase.Checked = true;
		System.Windows.Forms.RadioButton optPurchase = this.OptPurchase;
		location = new System.Drawing.Point(14, 16);
		optPurchase.Location = location;
		this.OptPurchase.Name = "OptPurchase";
		System.Windows.Forms.RadioButton optPurchase2 = this.OptPurchase;
		size = new System.Drawing.Size(94, 20);
		optPurchase2.Size = size;
		this.OptPurchase.TabIndex = 2;
		this.OptPurchase.TabStop = true;
		this.OptPurchase.Text = "Purchase";
		this.OptPurchase.UseVisualStyleBackColor = true;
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
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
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
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(5, 122);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(767, 367);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 339);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 499);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox15.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox16.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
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
		size = new System.Drawing.Size(999, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.CheckBox checkBox7 = this.chkProductDetail;
		location = new System.Drawing.Point(877, 28);
		checkBox7.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox8 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 18);
		checkBox8.Size = size;
		this.chkProductDetail.TabIndex = 2;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(865, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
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
		this.UiCtrlReportTemplate1.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(780, 34);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(242, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 13;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(4, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 28);
		panel5.Size = size;
		this.Panel2.TabIndex = 14;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 608);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmRptPurchaseDetail";
		this.Text = "F-05 Purchase Detail Report";
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.grpReportOption.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (OptPurchase.Checked)
				{
					if (!optGRN.Checked)
					{
						grdAllRecords.RootTable.Columns[8].FormatString = string.Empty;
						grdAllRecords.RootTable.Columns[0].Visible = true;
						grdAllRecords.RootTable.Columns[7].Visible = false;
						grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						if (ModUtlVariables.gObjUserInfo.IsCostUser)
						{
							grdAllRecords.RootTable.Columns[16].Visible = true;
							grdAllRecords.RootTable.Columns[19].Visible = true;
							grdAllRecords.RootTable.Columns[22].Visible = true;
						}
						else
						{
							grdAllRecords.RootTable.Columns[16].Visible = false;
							grdAllRecords.RootTable.Columns[19].Visible = false;
							grdAllRecords.RootTable.Columns[22].Visible = false;
						}
						grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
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
						chkProductDetail_CheckedChanged(chkProductDetail, null);
						chkProductDetail.CheckedChanged += chkProductDetail_CheckedChanged;
						grdAllRecords.RootTable.ColumnSetRowCount = 1;
						grdAllRecords.RootTable.CellLayoutMode = CellLayoutMode.UseColumns;
						grdAllRecords.RootTable.ColumnSetHeaderLines = 2;
						GridEXColumnSet gridEXColumnSet = grdAllRecords.RootTable.ColumnSets.Add();
						gridEXColumnSet.Caption = "Master Information";
						gridEXColumnSet.ColumnCount = 7;
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[1], 0, 0);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[2], 0, 1);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[3], 0, 2);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[4], 0, 3);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[5], 0, 4);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[6], 0, 5);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[8], 0, 6);
						gridEXColumnSet.HeaderAlignment = TextAlignment.Center;
						gridEXColumnSet.HeaderStyle.FontBold = Janus.Windows.GridEX.TriState.True;
						gridEXColumnSet = grdAllRecords.RootTable.ColumnSets.Add();
						gridEXColumnSet.Caption = "Detail Information";
						gridEXColumnSet.ColumnCount = 15;
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[9], 0, 0);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[10], 0, 1);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[11], 0, 2);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[12], 0, 3);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[13], 0, 4);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[14], 0, 5);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[15], 0, 6);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[16], 0, 7);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[17], 0, 8);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[18], 0, 9);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[19], 0, 10);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[20], 0, 11);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[21], 0, 12);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[22], 0, 13);
						gridEXColumnSet.Add(grdAllRecords.RootTable.Columns[23], 0, 14);
						gridEXColumnSet.HeaderAlignment = TextAlignment.Center;
						gridEXColumnSet.HeaderStyle.FontBold = Janus.Windows.GridEX.TriState.True;
						return;
					}
					grdAllRecords.RootTable.Columns[0].Visible = true;
					grdAllRecords.RootTable.Columns[1].Visible = false;
					grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[13].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[13].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[22].FormatString = "";
					grdAllRecords.RootTable.Columns[19].FormatString = "";
					grdAllRecords.RootTable.Columns[18].FormatString = "";
					grdAllRecords.RootTable.Columns[3].FormatString = "";
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[5].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[5].Visible = false;
					}
					grdAllRecords.RootTable.Columns[16].Visible = true;
					grdAllRecords.RootTable.Columns[17].Visible = true;
					grdAllRecords.RootTable.Columns[16].Caption = "GRN Creation Date";
					grdAllRecords.RootTable.Columns[17].Caption = "GRN Last Modified Date";
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				}
				else
				{
					if (!optGRN.Checked)
					{
						grdAllRecords.RootTable.Columns[5].FormatString = string.Empty;
						grdAllRecords.RootTable.Columns[0].Visible = true;
						grdAllRecords.RootTable.Columns[1].Visible = false;
						grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[12].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[12].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						if (ModUtlVariables.gObjUserInfo.IsCostUser)
						{
							grdAllRecords.RootTable.Columns[13].Visible = true;
							grdAllRecords.RootTable.Columns[16].Visible = true;
							grdAllRecords.RootTable.Columns[19].Visible = true;
						}
						else
						{
							grdAllRecords.RootTable.Columns[13].Visible = false;
							grdAllRecords.RootTable.Columns[16].Visible = false;
							grdAllRecords.RootTable.Columns[19].Visible = false;
						}
						grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[14].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
						grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[20].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[20].AggregateFunction = AggregateFunction.Sum;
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
									GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[array2[num6].ToString()]);
									gridEXGroup2.GroupPrefix = string.Empty;
									grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
									grdAllRecords.RootTable.Columns[array2[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
									num6++;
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
						chkProductDetail.CheckedChanged -= chkProductDetail_CheckedChanged;
						chkProductDetail_CheckedChanged(chkProductDetail, null);
						chkProductDetail.CheckedChanged += chkProductDetail_CheckedChanged;
						return;
					}
					grdAllRecords.RootTable.Columns[0].Visible = true;
					grdAllRecords.RootTable.Columns[1].Visible = false;
					grdAllRecords.RootTable.Columns[4].FormatString = "";
					grdAllRecords.RootTable.Columns[5].FormatString = "";
					grdAllRecords.RootTable.Columns[7].Position = grdAllRecords.RootTable.Columns[5].Position + 1;
					grdAllRecords.RootTable.Columns[8].Position = grdAllRecords.RootTable.Columns[7].Position + 1;
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
					if (ModUtlVariables.gObjUserInfo.IsCostUser)
					{
						grdAllRecords.RootTable.Columns[8].Visible = true;
					}
					else
					{
						grdAllRecords.RootTable.Columns[8].Visible = false;
					}
				}
				grdAllRecords.RootTable.ChildTables[0].Columns[2].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[0].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[1].Visible = false;
				grdAllRecords.RootTable.ChildTables[0].Columns[1].FormatString = string.Empty;
				grdAllRecords.RootTable.ChildTables[0].Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[9].Visible = true;
					grdAllRecords.RootTable.ChildTables[0].Columns[12].Visible = true;
					grdAllRecords.RootTable.ChildTables[0].Columns[15].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[9].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[12].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[15].Visible = false;
				}
				grdAllRecords.RootTable.ChildTables[0].Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[13].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[13].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.ChildTables[0].Columns[13].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.ChildTables[0].Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[14].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[14].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[15].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.ChildTables[0].Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.ChildTables[0].Columns[16].AggregateFunction = AggregateFunction.Sum;
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array3 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num8 = array3.Length - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 <= num4)
						{
							GridEXGroup gridEXGroup3 = new GridEXGroup(grdAllRecords.RootTable.ChildTables[0].Columns[array3[num9].ToString()]);
							gridEXGroup3.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.ChildTables[0].Groups.Add(gridEXGroup3);
							grdAllRecords.RootTable.ChildTables[0].Columns[array3[num9].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num9++;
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
				if (!OptReturn.Checked)
				{
					grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
					grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				}
				chkProductDetail_CheckedChanged(chkProductDetail, null);
				chkProductDetail.CheckedChanged += chkProductDetail_CheckedChanged;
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
			SupplierDAL supplierDAL = new SupplierDAL();
			DataTable all = supplierDAL.GetAll();
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DisplayMember = "Supplier Name";
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = "---Select---";
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DataSource = all;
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
		try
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
			if ((!chkCash.Checked && !chkCredit.Checked) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				chkCash.Focus();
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
		chkProductDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			if ((chkProductGroup.Checked && chkProductGroup.Visible) ? true : false)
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
			Application.DoEvents();
			string text = ctrlProductSelection.WhereString.Replace("tblDefProducts", "prod").Replace("AND tblDefProductPrice.end_date Is Null", " ");
			if (OptPurchase.Checked)
			{
				string text2 = "";
				if (chkCash.Checked | chkCredit.Checked)
				{
					Application.DoEvents();
					if (chkCash.Checked)
					{
						text2 = "'Cash'";
					}
					if (chkCredit.Checked)
					{
						text2 = ((text2.Length <= 0) ? "'Credit'" : (text2 + ",'Credit'"));
					}
				}
				if (optGRN.Checked)
				{
					Application.DoEvents();
					Application.DoEvents();
					if (!flag)
					{
						stringBuilder.AppendLine("SELECT   distinct tblDefShops.shop_name as Shop, tblSupplierInvoice.shop_id, tblDefSuppliers.field_name as Supplier, tblSupplierInvoice.invoice_date [Invoice Date],tblSupplierInvoice.GRN_Insertion_Date,tblSupplierInvoice.GRN_LastUpdation_Date, tblSupplierInvoice.invoice_no [Invoice No] , ");
						stringBuilder.AppendLine("tblSupplierInvoice.bill_no [Bill No], tblSupplierInvoice.bill_date [Bill Date], tblSupplierInvoice.due_date [Due Date], tblSupplierInvoice.batch_no [Batch No], tblSupplierInvoice.LoadingExp [Loading Exp], ");
						stringBuilder.AppendLine("tblSupplierInvoice.FreightExp [Freight Exp], tblSupplierInvoice.OtherExp [Other Exp], tblSupplierInvoice.sales_tax [S-Tax], tblSupplierInvoice.adjustment_amount [Adj Amt], ");
						stringBuilder.AppendLine("IsNULL(tblSupplierInvoice.invoice_amount,0)+IsNULL(tblSupplierInvoice.LoadingExp,0)+IsNULL(tblSupplierInvoice.FreightExp,0)+IsNULL(tblSupplierInvoice.OtherExp,0)+IsNULL(tblSupplierInvoice.sales_tax,0)+IsNULL(tblSupplierInvoice.adjustment_amount,0) as [Net Purchase],");
						stringBuilder.AppendLine("tblPurchaseOrders.po_no [PO No], tblPurchaseOrders.po_date [PO Date], tblSupplierInvoice.GRN_Comment [Comments]");
						stringBuilder.AppendLine(", SUM(tblProductionInventory.transfer_quantity) AS Quantity, tblSupplierInvoice.invoice_amount AS [Invoice Amount] ");
						stringBuilder.AppendLine("FROM         tblDefSuppliers INNER JOIN");
						stringBuilder.AppendLine("   tblSupplierInvoice ON tblDefSuppliers.supplier_id = tblSupplierInvoice.supplier_id left outer join");
						stringBuilder.AppendLine("   tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id inner join");
						stringBuilder.AppendLine("tblProductionInventory ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND ");
						stringBuilder.AppendLine(" tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no inner join");
						stringBuilder.AppendLine(" tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductionInventory.Product_Item_ID inner join");
						stringBuilder.AppendLine(" tblProductItem on tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID inner join");
						stringBuilder.AppendLine(" tbldefProducts on tbldefProducts.Product_Id = tblProductItem.Product_ID inner join");
						stringBuilder.AppendLine(" tblDefShops ON tblDefShops.shop_id = tblSupplierInvoice.shop_id ");
						stringBuilder.AppendLine("where invoice_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ");
						if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
						{
							stringBuilder.AppendLine("and payment_mode in (" + text2 + ")");
						}
					}
					else
					{
						stringBuilder.AppendLine("SELECT   distinct tblDefShops.shop_name as Shop, tblSupplierInvoice.shop_id, tblDefSuppliers.field_name as Supplier, tblSupplierInvoice.batch_no [Batch No], tblSupplierInvoice.invoice_date [Invoice Date], isnull(PurQty.CostPrice,0) [Cost Price], isnull(PurQty.Quantity,0) [Quantity], isnull(PurQty.Discount,0) as Discount, isnull(PurQty.SalesTax,0) as [P-Tax], isnull(PurQty.Invoice_Amount,0) as [Gross Amount], tblSupplierInvoice.sales_tax [Advance Tax] ");
						stringBuilder.AppendLine(", tblSupplierInvoice.LoadingExp [Loading Exp], tblSupplierInvoice.FreightExp [Freight Exp],tblSupplierInvoice.OtherExp [Other Exp], tblSupplierInvoice.adjustment_amount [Adj Amt], IsNULL(PurQty.Invoice_Amount,0)+IsNULL(tblSupplierInvoice.LoadingExp,0)+IsNULL(tblSupplierInvoice.FreightExp,0)+IsNULL(tblSupplierInvoice.OtherExp,0)+IsNULL(tblSupplierInvoice.sales_tax,0)+IsNULL(tblSupplierInvoice.adjustment_amount,0) as [Net Purchase],  tblSupplierInvoice.GRN_Insertion_Date,tblSupplierInvoice.GRN_LastUpdation_Date, tblSupplierInvoice.invoice_no [Invoice No] , tblSupplierInvoice.bill_no [Bill No], tblSupplierInvoice.bill_date [Bill Date], tblSupplierInvoice.due_date [Due Date], ");
						stringBuilder.AppendLine("tblPurchaseOrders.po_no [PO No], tblPurchaseOrders.po_date [PO Date], tblSupplierInvoice.GRN_Comment [Comments]");
						stringBuilder.AppendLine("FROM         tblDefSuppliers INNER JOIN");
						stringBuilder.AppendLine("   tblSupplierInvoice ON tblDefSuppliers.supplier_id = tblSupplierInvoice.supplier_id left outer join");
						stringBuilder.AppendLine("   tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id and tblSupplierInvoice.Shop_ID = tblPurchaseOrders.Shop_ID and tblSupplierInvoice.UserType = tblPurchaseOrders.UserType inner join");
						stringBuilder.AppendLine("tblProductionInventory ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND ");
						stringBuilder.AppendLine(" tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no inner join");
						stringBuilder.AppendLine(" tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductionInventory.Product_Item_ID inner join");
						stringBuilder.AppendLine(" tblProductItem on tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID inner join");
						stringBuilder.AppendLine(" tbldefProducts on tbldefProducts.Product_Id = tblProductItem.Product_ID");
						stringBuilder.AppendLine("LEFT OUTER JOIN (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS Quantity,");
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" SUM(product_unit_price * transfer_quantity ) AS Invoice_Amount, Sum(case when Purchase_factor>0 then Gross_unit_price * Purchase_qty else Gross_unit_price * transfer_quantity end) As CostPrice, Sum(case when Purchase_factor>0 then ((Product_Discount_amount * Purchase_qty)) else product_discount_amount * transfer_quantity end) as Discount, ", Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0, "Sum(sale_tax_amount*Purchase_qty) ", "SUM(sale_tax_amount * ((Purchase_qty+((isnull(Product_Sampling,0)+isnull(Product_scheme,0))/case when Purchase_Factor=0 then 1 else Purchase_Factor end))))")), " as SalesTax FROM tblProductionInventory pi")));
						stringBuilder.AppendLine(" INNER JOIN tblProductItem pit on pi.product_Item_id = pit.Product_item_id INNER JOIN tblDefProducts prod on ");
						stringBuilder.AppendLine(" pit.Product_Id = prod.Product_Id INNER JOIN tblDefLineItems line on prod.Line_item_id = line.Line_item_id ");
						stringBuilder.AppendLine(" WHERE (pi.batch_type = 'Purchase') and " + text + " ");
						stringBuilder.AppendLine("GROUP BY shop_id, Batch_No) AS PurQty ON tblSupplierInvoice.batch_no = PurQty.Batch_No AND tblSupplierInvoice.shop_id = PurQty.shop_id");
						stringBuilder.AppendLine(" inner join tblDefShops ON tblSupplierInvoice.shop_id = tblDefShops.shop_id ");
						stringBuilder.AppendLine("where invoice_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ");
						if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
						{
							stringBuilder.AppendLine("and payment_mode in (" + text2 + ")");
						}
					}
					Application.DoEvents();
					if (cboSupplier.SelectedIndex > 0)
					{
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("and tblDefSuppliers.supplier_id  = ", cboSupplier.SelectedValue), " ")));
					}
					stringBuilder.AppendLine("and tblSupplierInvoice.shop_id in (" + lstShopInfo.SelectedIDs + ")");
					stringBuilder.AppendLine("and tblProductionInventory.batch_Type = 'Purchase'");
					stringBuilder.AppendLine("and " + ctrlProductSelection.WhereString + "AND tblSupplierInvoice.invoice_no <> 'ClosingInv'");
					stringBuilder.AppendLine("order by tblDefSuppliers.field_name");
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					grdAllRecords.DataSource = null;
					Application.DoEvents();
					Application.DoEvents();
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine(" SELECT   tblProductionInventory.shop_id, tblProductionInventory.batch_no [Batch No],   tblDefProducts.Product_number [Product No] ,");
					stringBuilder.AppendLine(" CASE WHEN (tbldeflineitems.isassortmentenabled = 1) ");
					stringBuilder.AppendLine(" THEN tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_code END AS [Product Code], ");
					stringBuilder.AppendLine(" tblDefProducts.item_name [Product Name], tblDefCombinitions.field_name AS Color, tblDefSizes.field_name AS Size, ");
					stringBuilder.AppendLine(" tblProductionInventory.Purchase_qty [Pack Qty], tblProductionInventory.transfer_quantity [Qty],  ");
					stringBuilder.AppendLine(" tblProductionInventory.Gross_Unit_Price [P Rate] , tblProductionInventory.Product_Discount_amount [Disc], tblProductionInventory.Sale_Tax_Amount [P-Tax],  ");
					stringBuilder.AppendLine(" tblProductionInventory.Product_Unit_Price [N P Rate] , tblProductionInventory.price [R Price] , tblProductionInventory.Product_Sampling +  ");
					stringBuilder.AppendLine(" tblProductionInventory.Product_scheme as [Foc], tblProductionInventory.Product_Unit_Price * tblProductionInventory.transfer_quantity as [P Amt], ");
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(" (tblProductionInventory.Sale_Tax_Amount * tblProductionInventory.Purchase_qty) [P-Tax Amt], tblproductitem.Product_item_ID ");
					}
					else
					{
						stringBuilder.AppendLine(" (tblProductionInventory.Sale_Tax_Amount * (tblProductionInventory.Purchase_qty + ((tblProductionInventory.Product_Sampling + tblProductionInventory.Product_scheme)/ ");
						stringBuilder.AppendLine("case when(tblProductionInventory.Purchase_Factor is null or tblProductionInventory.Purchase_Factor = 0) then 1 else tblProductionInventory.Purchase_Factor end))) [P-Tax Amt], tblproductitem.Product_item_ID ");
					}
					stringBuilder.AppendLine(", tblProductionInventory.product_batch_no as [Product Batch], tblProductionInventory.Expiry_Date as [Expiry Date]");
					stringBuilder.AppendLine(" FROM         tblProductionInventory INNER JOIN ");
					stringBuilder.AppendLine("   tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
					stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
					stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
					stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
					stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ");
					stringBuilder.AppendLine(" tblSupplierInvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no inner join");
					stringBuilder.AppendLine(" tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductItem.Product_Item_ID");
					stringBuilder.AppendLine("where invoice_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'  ");
					Application.DoEvents();
					if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
					{
						stringBuilder.AppendLine("and payment_mode in (" + text2 + ")");
					}
					Application.DoEvents();
					stringBuilder.AppendLine("and tblProductionInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")");
					stringBuilder.AppendLine("and tblProductionInventory.batch_Type = 'Purchase'");
					stringBuilder.AppendLine("and " + ctrlProductSelection.WhereString + "AND tblSupplierInvoice.invoice_no <> 'ClosingInv'");
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						dataTable2 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable2, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
						dataTable2.Columns.Remove("Product_Item_ID");
					}
					else
					{
						dataTable2.Columns.Remove("Product_Item_ID");
					}
					Application.DoEvents();
					DataSet dataSet = new DataSet("PurchaseDetailDataSet");
					dataSet.Tables.Add(dataTable);
					dataTable.TableName = Conversions.ToString(Interaction.IIf(OptPurchase.Checked, "Purchases", "Returns"));
					dataSet.Tables.Add(dataTable2);
					dataTable2.TableName = Conversions.ToString(Interaction.IIf(OptPurchase.Checked, "Purchase Items", "Return Items"));
					DataColumn[] parentColumns = new DataColumn[2]
					{
						dataTable.Columns[1],
						dataTable.Columns["Batch No"]
					};
					DataColumn[] childColumns = new DataColumn[2]
					{
						dataTable2.Columns[0],
						dataTable2.Columns[1]
					};
					Application.DoEvents();
					dataSet.Relations.Add(Conversions.ToString(Interaction.IIf(OptPurchase.Checked, "Purchase Items", "Return Items")), parentColumns, childColumns, createConstraints: false);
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
							Application.DoEvents();
							UiCtrlGridBar1.txtGridTitle.Text = string.Format("Purchase Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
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
				Application.DoEvents();
				strSQL = new StringBuilder();
				stringBuilder.AppendLine("SELECT tblDefShops.shop_name as Shop, tblDefSuppliers.Field_Name as Supplier, tblSupplierInvoice.invoice_date [Invoice Date], ");
				stringBuilder.AppendLine(" tblSupplierInvoice.invoice_no [Invoice No] , tblSupplierInvoice.bill_no [Bill No],  ");
				stringBuilder.AppendLine(" tblSupplierInvoice.bill_date [Bill Date], tblSupplierInvoice.due_date [Due Date],   ");
				stringBuilder.AppendLine(" tblProductionInventory.shop_id, tblProductionInventory.Batch_NO as [Batch No], ");
				stringBuilder.AppendLine(" tblDefProducts.Product_number [Product No] , ");
				stringBuilder.AppendLine(" CASE WHEN (tbldeflineitems.isassortmentenabled = 1)  ");
				stringBuilder.AppendLine(" THEN tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_code END AS [Product Code],  ");
				stringBuilder.AppendLine(" tblDefProducts.item_name [Product Name], tblDefCombinitions.field_name AS Color, tblDefSizes.field_name AS Size,  ");
				stringBuilder.AppendLine(" tblProductionInventory.Purchase_qty [Pack Qty], tblProductionInventory.transfer_quantity [Qty],   ");
				stringBuilder.AppendLine(" tblProductionInventory.Gross_Unit_Price [P Rate] , tblProductionInventory.Product_Discount_amount [Disc], tblProductionInventory.Sale_Tax_Amount [S-Tax],   ");
				stringBuilder.AppendLine(" tblProductionInventory.Product_Unit_Price [N P Rate] , tblProductionInventory.price [R Price] , tblProductionInventory.Product_Sampling +   ");
				stringBuilder.AppendLine(" tblProductionInventory.Product_scheme as [Foc], tblProductionInventory.Product_Unit_Price * tblProductionInventory.transfer_quantity as [P Amt],  ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("DisableFOCTax").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" (tblProductionInventory.Sale_Tax_Amount * tblProductionInventory.Purchase_qty) [P-Tax Amt], tblproductitem.Product_item_ID ");
				}
				else
				{
					stringBuilder.AppendLine(" (tblProductionInventory.Sale_Tax_Amount * (tblProductionInventory.Purchase_qty + ((tblProductionInventory.Product_Sampling + tblProductionInventory.Product_scheme)/ ");
					stringBuilder.AppendLine("case when(tblProductionInventory.Purchase_Factor is null or tblProductionInventory.Purchase_Factor = 0) then 1 else tblProductionInventory.Purchase_Factor end))) [P-Tax Amt], tblproductitem.Product_item_ID  ");
				}
				stringBuilder.AppendLine(", tblProductionInventory.product_batch_no as [Product Batch], tblProductionInventory.Expiry_Date as [Expiry Date]");
				stringBuilder.AppendLine(" FROM         tblProductionInventory INNER JOIN  ");
				stringBuilder.AppendLine(" tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN  ");
				stringBuilder.AppendLine(" tblSupplierInvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no inner join ");
				stringBuilder.AppendLine(" tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductItem.Product_Item_ID inner join tblDefSuppliers  ");
				stringBuilder.AppendLine(" on TblSupplierInvoice.Supplier_ID = tblDefSuppliers.Supplier_ID ");
				stringBuilder.AppendLine("INNER JOIN tblDefShops ON tblDefShops.shop_id = tblSupplierInvoice.shop_id ");
				stringBuilder.AppendLine("where invoice_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'  ");
				Application.DoEvents();
				if (Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("and payment_mode in (" + text2 + ")");
				}
				if (cboSupplier.SelectedIndex > 0)
				{
					stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("and tblDefSuppliers.supplier_id  = ", cboSupplier.SelectedValue), " ")));
				}
				Application.DoEvents();
				stringBuilder.AppendLine("and tblProductionInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")");
				stringBuilder.AppendLine("and tblProductionInventory.batch_Type = 'Purchase'");
				stringBuilder.AppendLine("and " + ctrlProductSelection.WhereString + "AND tblSupplierInvoice.invoice_no <> 'ClosingInv'");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable3 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable3 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable3, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
					dataTable3.Columns.Remove("Product_Item_ID");
				}
				else
				{
					dataTable3.Columns.Remove("Product_Item_ID");
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable3;
				grdAllRecords.RetrieveStructure();
				if (dataTable3 != null)
				{
					if (dataTable3.Rows.Count > 0)
					{
						TabShopSalesReport.SelectTab(TabPgResult);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ApplyGridSettings();
						Application.DoEvents();
						UiCtrlGridBar1.txtGridTitle.Text = string.Format("Purchase Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					}
				}
				return;
			}
			if (optGRN.Checked)
			{
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine("SELECT    distinct tblDefShops.shop_name AS Shop, tblSuppPurchaseReturn.shop_id, tblDefSuppliers.field_name as Supplier, tblSuppPurchaseReturn.return_date [Return Date], tblSuppPurchaseReturn.return_no [Return No] , ");
				stringBuilder.AppendLine("  tblSuppPurchaseReturn.return_batchno [Return Batch No],    ");
				stringBuilder.AppendLine(" tblSuppPurchaseReturn.Comments [Comments]");
				stringBuilder.AppendLine(", RetQty.ReturnQty as [Return Qty],RetQty.Invoice_Amount AS [Invoice Amount]");
				stringBuilder.AppendLine("FROM         tblDefSuppliers INNER JOIN");
				stringBuilder.AppendLine("   tblSuppPurchaseReturn ON tblDefSuppliers.supplier_id = tblSuppPurchaseReturn.supplier_id  ");
				stringBuilder.AppendLine("INNER JOIN tblSupplierAccounts ON tblSuppPurchaseReturn.return_id = tblSupplierAccounts.transaction_id AND tblSuppPurchaseReturn.shop_id = tblSupplierAccounts.shop_id");
				stringBuilder.AppendLine("LEFT OUTER JOIN (SELECT     shop_id, Batch_No, SUM(transfer_quantity) AS ReturnQty,");
				stringBuilder.AppendLine(" SUM(product_unit_price * isnull(-1*ABS( case ");
				stringBuilder.AppendLine(" when ( pi.Purchase_qty is null or pi.Purchase_qty = 0 ) ");
				stringBuilder.AppendLine(" then ");
				stringBuilder.AppendLine(" Convert(numeric(18, 4), pi.transfer_quantity / ");
				stringBuilder.AppendLine(" case ");
				stringBuilder.AppendLine(" when( pi.Purchase_factor is null or pi.Purchase_factor = 0) ");
				stringBuilder.AppendLine(" then 1 ");
				stringBuilder.AppendLine(" else pi.Purchase_factor end) ");
				stringBuilder.AppendLine(" else Convert(numeric(18, 4),pi.Purchase_qty) end  ), transfer_quantity) ) AS Invoice_Amount FROM tblProductionInventory pi");
				stringBuilder.AppendLine(" INNER JOIN tblProductItem pit on pi.product_Item_id = pit.Product_item_id INNER JOIN tblDefProducts prod on ");
				stringBuilder.AppendLine(" pit.Product_Id = prod.Product_Id INNER JOIN tblDefLineItems line on prod.Line_item_id = line.Line_item_id ");
				stringBuilder.AppendLine(" WHERE (pi.batch_type = 'Return') and (" + text + ") ");
				stringBuilder.AppendLine("GROUP BY shop_id, Batch_No) AS RetQty ON tblSuppPurchaseReturn.return_batchno = RetQty.Batch_No AND tblSuppPurchaseReturn.shop_id = RetQty.shop_id");
				stringBuilder.AppendLine(" inner join tblProductionInventory ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno ");
				stringBuilder.AppendLine(" inner join tblproductitem on tblProductItem.product_item_id=tblProductionInventory.product_item_id ");
				stringBuilder.AppendLine(" inner join tbldefproducts on tbldefproducts.product_id=tblproductitem.product_id ");
				stringBuilder.AppendLine(" inner join tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductionInventory.Product_Item_ID ");
				stringBuilder.AppendLine(" inner join tblDefShops ON tblSuppPurchaseReturn.shop_id = tblDefShops.shop_id ");
				stringBuilder.AppendLine("where return_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'");
				Application.DoEvents();
				if (cboSupplier.SelectedIndex > 0)
				{
					stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("and tblDefSuppliers.supplier_id  = ", cboSupplier.SelectedValue), " ")));
				}
				stringBuilder.AppendLine("and tblSuppPurchaseReturn.shop_id in (" + lstShopInfo.SelectedIDs + ")");
				stringBuilder.AppendLine(" and tblproductioninventory.Batch_type='Return' ");
				stringBuilder.AppendLine("and " + ctrlProductSelection.WhereString + "");
				stringBuilder.AppendLine("order by tblDefSuppliers.field_name");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable4 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				dataTable4.TableName = "Retrn";
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" SELECT  tblProductionInventory.shop_id, tblProductionInventory.batch_no ,   tblDefProducts.Product_number [Product No] ,");
				stringBuilder.AppendLine(" CASE WHEN (tbldeflineitems.isassortmentenabled = 1) ");
				stringBuilder.AppendLine(" THEN tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_code END AS [Product Code], ");
				stringBuilder.AppendLine(" tblDefProducts.item_name [Product Name], tblDefCombinitions.field_name AS Color, tblDefSizes.field_name AS Size, ");
				stringBuilder.AppendLine(" ABS( ");
				stringBuilder.AppendLine("case  ");
				stringBuilder.AppendLine("when ( dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0 )  ");
				stringBuilder.AppendLine("then  ");
				stringBuilder.AppendLine("Convert(numeric(18, 4), dbo.tblProductionInventory.transfer_quantity /  ");
				stringBuilder.AppendLine("case  ");
				stringBuilder.AppendLine("when( dbo.tblproductioninventory.Purchase_factor is null or dbo.tblproductioninventory.Purchase_factor = 0)  ");
				stringBuilder.AppendLine("then 1  ");
				stringBuilder.AppendLine("else dbo.tblproductioninventory.Purchase_factor end)  ");
				stringBuilder.AppendLine("else convert(numeric(18, 4),dbo.tblProductionInventory.Purchase_qty) end  ) AS [packy Qty]");
				stringBuilder.AppendLine(", tblProductionInventory.transfer_quantity [Qty],  ");
				stringBuilder.AppendLine(" isnull(tblProductionInventory.Gross_Unit_Price, 0) [P Rate] , isnull(tblProductionInventory.Product_Discount_amount, 0) [Disc], isnull(tblProductionInventory.Sale_Tax_Amount, 0) [S-Tax],  ");
				stringBuilder.AppendLine(" tblProductionInventory.Product_Unit_Price [N P Rate] , tblProductionInventory.price [R Price] , tblProductionInventory.Product_Sampling +  ");
				stringBuilder.AppendLine(" tblProductionInventory.Product_scheme as [Foc], tblProductionInventory.Product_Unit_Price * isnull(");
				stringBuilder.AppendLine("-1*ABS( ");
				stringBuilder.AppendLine("case ");
				stringBuilder.AppendLine("when ( dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0 )  ");
				stringBuilder.AppendLine("then  ");
				stringBuilder.AppendLine("Convert(numeric(18, 4), dbo.tblProductionInventory.transfer_quantity /  ");
				stringBuilder.AppendLine("case  ");
				stringBuilder.AppendLine("when( dbo.tblproductioninventory.Purchase_factor is null or dbo.tblproductioninventory.Purchase_factor = 0)  ");
				stringBuilder.AppendLine("then 1  ");
				stringBuilder.AppendLine("else dbo.tblproductioninventory.Purchase_factor end)  ");
				stringBuilder.AppendLine("else dbo.tblProductionInventory.Purchase_qty end) ");
				stringBuilder.AppendLine(",tblProductionInventory.transfer_quantity) as [P Amt], ");
				stringBuilder.AppendLine(" isnull(tblProductionInventory.Sale_Tax_Amount, 0) * ABS( case  when ( dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0 )then  ");
				stringBuilder.AppendLine(" Convert(numeric(18, 4), dbo.tblProductionInventory.transfer_quantity / case  when( dbo.tblproductioninventory.Purchase_factor is null or dbo.tblproductioninventory.Purchase_factor = 0)  then 1   ");
				stringBuilder.AppendLine(" else dbo.tblproductioninventory.Purchase_factor end)  else dbo.tblProductionInventory.Purchase_qty end  )[P-Tax Amt] , tblproductitem.Product_item_ID");
				stringBuilder.AppendLine(" FROM         tblProductionInventory INNER JOIN ");
				stringBuilder.AppendLine("   tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ");
				stringBuilder.AppendLine(" tblSuppPurchaseReturn ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno inner join");
				stringBuilder.AppendLine(" tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductItem.Product_Item_ID");
				stringBuilder.AppendLine("where return_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'");
				stringBuilder.AppendLine("and tblProductionInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")");
				stringBuilder.AppendLine("and tblProductionInventory.batch_Type = 'Return'");
				stringBuilder.AppendLine("and " + ctrlProductSelection.WhereString);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable5 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					dataTable5 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable5, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
					dataTable5.Columns.Remove("Product_Item_ID");
				}
				else
				{
					dataTable5.Columns.Remove("Product_Item_ID");
				}
				Application.DoEvents();
				DataSet dataSet2 = new DataSet("PurchaseDetailDataSet");
				dataSet2.Tables.Add(dataTable4);
				dataSet2.Tables.Add(dataTable5);
				DataColumn[] parentColumns2 = new DataColumn[2]
				{
					dataTable4.Columns["shop_id"],
					dataTable4.Columns["Return Batch No"]
				};
				DataColumn[] childColumns2 = new DataColumn[2]
				{
					dataTable5.Columns["shop_id"],
					dataTable5.Columns["batch_no"]
				};
				Application.DoEvents();
				dataSet2.Relations.Add(Conversions.ToString(Interaction.IIf(OptPurchase.Checked, "Purchase Items", "Return Items")), parentColumns2, childColumns2, createConstraints: false);
				Application.DoEvents();
				grdAllRecords.DataSource = dataSet2;
				grdAllRecords.DataMember = dataSet2.Tables[0].TableName;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				if (dataTable4 != null)
				{
					if (dataTable4.Rows.Count > 0)
					{
						TabShopSalesReport.SelectTab(TabPgResult);
						Application.DoEvents();
						Application.DoEvents();
						Application.DoEvents();
						ApplyGridSettings();
						Application.DoEvents();
						UiCtrlGridBar1.txtGridTitle.Text = string.Format("Purchase Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					}
				}
				return;
			}
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT tblDefShops.shop_name as Shop,  tblProductionInventory.shop_id, tblDefSuppliers.field_name as Supplier, tblSuppPurchaseReturn.return_date [Return Date], tblSuppPurchaseReturn.return_no [Return No] , tblProductionInventory.batch_no [Batch No] ,   tblDefProducts.Product_number [Product No] ,");
			stringBuilder.AppendLine(" CASE WHEN (tbldeflineitems.isassortmentenabled = 1) ");
			stringBuilder.AppendLine(" THEN tblDefProducts.Product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_code END AS [Product Code], ");
			stringBuilder.AppendLine(" tblDefProducts.item_name [Product Name], tblDefCombinitions.field_name AS Color, tblDefSizes.field_name AS Size, ");
			stringBuilder.AppendLine(" case when (convert(numeric(18,4),tblProductionInventory.Purchase_qty) is null or convert(numeric(18,4),tblProductionInventory.Purchase_qty) = 0) ");
			stringBuilder.AppendLine(" then (convert(numeric(18,4),tblProductionInventory.transfer_quantity)/isnull(convert(numeric(18,4),tblProductionInventory.purchase_factor),1))*-1 ");
			stringBuilder.AppendLine(" else convert(numeric(18,4),tblProductionInventory.Purchase_qty) end [Pack Qty],convert(numeric(18,4),tblProductionInventory.transfer_quantity) [Qty], ");
			stringBuilder.AppendLine(" isnull(tblProductionInventory.Gross_Unit_Price,tblProductionInventory.Product_Unit_Price) [P Rate] , isnull(tblProductionInventory.Product_Discount_amount,0) [Disc], isnull(tblProductionInventory.Sale_Tax_Amount,0) [S-Tax],  ");
			stringBuilder.AppendLine(" tblProductionInventory.Product_Unit_Price [N P Rate] , tblProductionInventory.price [R Price] , tblProductionInventory.Product_Sampling +  ");
			stringBuilder.AppendLine(" tblProductionInventory.Product_scheme as [Foc], tblProductionInventory.Product_Unit_Price * isnull(-1*");
			stringBuilder.AppendLine("ABS( ");
			stringBuilder.AppendLine("case ");
			stringBuilder.AppendLine("when ( dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0 )  ");
			stringBuilder.AppendLine("then  ");
			stringBuilder.AppendLine("Convert(numeric(18, 4), dbo.tblProductionInventory.transfer_quantity /  ");
			stringBuilder.AppendLine("case  ");
			stringBuilder.AppendLine("when( dbo.tblproductioninventory.Purchase_factor is null or dbo.tblproductioninventory.Purchase_factor = 0)  ");
			stringBuilder.AppendLine("then 1  ");
			stringBuilder.AppendLine("else dbo.tblproductioninventory.Purchase_factor end)  ");
			stringBuilder.AppendLine("else dbo.tblProductionInventory.Purchase_qty end) ");
			stringBuilder.AppendLine(",tblProductionInventory.transfer_quantity) as [P Amt], ");
			stringBuilder.AppendLine(" isnull(tblProductionInventory.Sale_Tax_Amount, 0) * ABS( case  when ( dbo.tblProductionInventory.Purchase_qty is null or dbo.tblProductionInventory.Purchase_qty = 0 )then  ");
			stringBuilder.AppendLine(" Convert(numeric(18, 4), dbo.tblProductionInventory.transfer_quantity / case  when( dbo.tblproductioninventory.Purchase_factor is null or dbo.tblproductioninventory.Purchase_factor = 0)  then 1   ");
			stringBuilder.AppendLine(" else dbo.tblproductioninventory.Purchase_factor end)  else dbo.tblProductionInventory.Purchase_qty end  )[P-Tax Amt] , tblproductitem.Product_item_ID");
			stringBuilder.AppendLine(" FROM         tblProductionInventory INNER JOIN ");
			stringBuilder.AppendLine("   tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
			stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ");
			stringBuilder.AppendLine(" tblSuppPurchaseReturn ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno inner join");
			stringBuilder.AppendLine(" tbldefproductPrice ON tbldefproductPrice.Product_Item_ID = tblProductItem.Product_Item_ID");
			stringBuilder.AppendLine(" inner join tblDefSuppliers ON tbldefSuppliers.Supplier_ID = tblSuppPurchaseReturn.Supplier_ID");
			stringBuilder.AppendLine(" inner join tblDefShops ON tblProductionInventory.shop_id = tblDefShops.shop_id ");
			stringBuilder.AppendLine("where return_Date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'");
			stringBuilder.AppendLine("and tblProductionInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")");
			stringBuilder.AppendLine("and tblProductionInventory.batch_Type = 'Return'");
			stringBuilder.AppendLine("and " + ctrlProductSelection.WhereString);
			Application.DoEvents();
			if (cboSupplier.SelectedIndex > 0)
			{
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("and tblDefSuppliers.supplier_id  = ", cboSupplier.SelectedValue), " ")));
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable6 = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable6 = ModUtlGlobalFunctions.MergeProductAttribute(dataTable6, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				dataTable6.Columns.Remove("Product_Item_ID");
			}
			else
			{
				dataTable6.Columns.Remove("Product_Item_ID");
			}
			grdAllRecords.DataSource = dataTable6;
			grdAllRecords.RetrieveStructure();
			if (dataTable6 != null)
			{
				if (dataTable6.Rows.Count > 0)
				{
					TabShopSalesReport.SelectTab(TabPgResult);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					Application.DoEvents();
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Purchase Detail Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex4;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			lstShopInfo.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			FillCombos();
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) != 0)
			{
				return;
			}
			if (optGRN.Checked)
			{
				grdAllRecords.RootTable.ChildTables[0].Columns[4].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = checkBox.Checked;
					grdAllRecords.RootTable.ChildTables[0].Columns[5].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.ChildTables[0].Columns[6].Visible = false;
					grdAllRecords.RootTable.ChildTables[0].Columns[5].Visible = false;
				}
			}
			else if (OptPurchase.Checked)
			{
				grdAllRecords.RootTable.Columns[11].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[13].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[12].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[13].Visible = false;
					grdAllRecords.RootTable.Columns[12].Visible = false;
				}
			}
			else
			{
				grdAllRecords.RootTable.Columns[8].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "False", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[10].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[9].Visible = checkBox.Checked;
				}
				else
				{
					grdAllRecords.RootTable.Columns[10].Visible = false;
					grdAllRecords.RootTable.Columns[9].Visible = false;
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
