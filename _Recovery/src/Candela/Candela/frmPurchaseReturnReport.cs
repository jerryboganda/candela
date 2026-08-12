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
public class frmPurchaseReturnReport : Form, IGeneral
{
	public enum EnumPurchaseReturnReport
	{
		SupplierName,
		SupplierNo,
		shop_name,
		LineItemName,
		po_no,
		po_date,
		TotalPOCost,
		TotalRetailPrice,
		shop_id,
		batch_no,
		TotalPOQty,
		RecvDate,
		ReturnDate,
		GRNNo,
		BillNo,
		CostexclGSTGRN,
		GSTGRN,
		CostInclGSTGRN,
		TotalRetailValGRN,
		ReceivedQtyGRN,
		PurchaseReturnNo,
		CostexclGST,
		GST,
		CostInclGST,
		TotalRetailVal,
		ReceivedQty
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPurchaseOrder")]
	private TabControl _TabPurchaseOrder;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblhidden")]
	private Label _lblhidden;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtReturnNo")]
	private TextBox _txtReturnNo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtGRNNo")]
	private TextBox _txtGRNNo;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtOrderNo")]
	private TextBox _txtOrderNo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpGToDate")]
	private DateTimePicker _dtpGToDate;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("dtpGFromDate")]
	private DateTimePicker _dtpGFromDate;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpRFromDate")]
	private DateTimePicker _dtpRFromDate;

	[AccessedThroughProperty("dtpRToDate")]
	private DateTimePicker _dtpRToDate;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("chkIncReturnDate")]
	private CheckBox _chkIncReturnDate;

	[AccessedThroughProperty("chkInclGRNDate")]
	private CheckBox _chkInclGRNDate;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPurchaseOrder = value;
		}
	}

	internal virtual TabPage TabPgPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPurchaseOrder = value;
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

	internal virtual Label lblhidden
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblhidden;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblhidden = value;
		}
	}

	internal virtual TabPage TabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgRecords = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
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

	internal virtual TextBox txtReturnNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReturnNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtOrderNo_KeyPress;
			if (_txtReturnNo != null)
			{
				_txtReturnNo.KeyPress -= value2;
			}
			_txtReturnNo = value;
			if (_txtReturnNo != null)
			{
				_txtReturnNo.KeyPress += value2;
			}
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

	internal virtual TextBox txtGRNNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGRNNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtOrderNo_KeyPress;
			if (_txtGRNNo != null)
			{
				_txtGRNNo.KeyPress -= value2;
			}
			_txtGRNNo = value;
			if (_txtGRNNo != null)
			{
				_txtGRNNo.KeyPress += value2;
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

	internal virtual TextBox txtOrderNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOrderNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtOrderNo_KeyPress;
			if (_txtOrderNo != null)
			{
				_txtOrderNo.KeyPress -= value2;
			}
			_txtOrderNo = value;
			if (_txtOrderNo != null)
			{
				_txtOrderNo.KeyPress += value2;
			}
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

	internal virtual DateTimePicker dtpGToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpGToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpGToDate = value;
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

	internal virtual DateTimePicker dtpGFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpGFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpGFromDate = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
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

	internal virtual DateTimePicker dtpRFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpRFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpRFromDate = value;
		}
	}

	internal virtual DateTimePicker dtpRToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpRToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpRToDate = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual CheckBox chkIncReturnDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncReturnDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIncReturnDate_CheckedChanged;
			if (_chkIncReturnDate != null)
			{
				_chkIncReturnDate.CheckedChanged -= value2;
			}
			_chkIncReturnDate = value;
			if (_chkIncReturnDate != null)
			{
				_chkIncReturnDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkInclGRNDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInclGRNDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkInclGRNDate_CheckedChanged;
			if (_chkInclGRNDate != null)
			{
				_chkInclGRNDate.CheckedChanged -= value2;
			}
			_chkInclGRNDate = value;
			if (_chkInclGRNDate != null)
			{
				_chkInclGRNDate.CheckedChanged += value2;
			}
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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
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

	[DebuggerNonUserCode]
	public frmPurchaseReturnReport()
	{
		base.KeyDown += frmPurchaseReturnReport_KeyDown;
		base.Load += frmPurchaseReturnReport_Load;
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
		this.TabPurchaseOrder = new System.Windows.Forms.TabControl();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkIncReturnDate = new System.Windows.Forms.CheckBox();
		this.chkInclGRNDate = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpRFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpRToDate = new System.Windows.Forms.DateTimePicker();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpGFromDate = new System.Windows.Forms.DateTimePicker();
		this.dtpGToDate = new System.Windows.Forms.DateTimePicker();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.txtReturnNo = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtGRNNo = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtOrderNo = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblhidden = new System.Windows.Forms.Label();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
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
		this.Label9 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.TabPurchaseOrder.SuspendLayout();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPurchaseOrder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPurchaseOrder.Controls.Add(this.TabPgPurchaseOrder);
		this.TabPurchaseOrder.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabPurchaseOrder = this.TabPurchaseOrder;
		System.Drawing.Point location = new System.Drawing.Point(1, 34);
		tabPurchaseOrder.Location = location;
		System.Windows.Forms.TabControl tabPurchaseOrder2 = this.TabPurchaseOrder;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPurchaseOrder2.Margin = margin;
		this.TabPurchaseOrder.Name = "TabPurchaseOrder";
		System.Windows.Forms.TabControl tabPurchaseOrder3 = this.TabPurchaseOrder;
		location = new System.Drawing.Point(0, 0);
		tabPurchaseOrder3.Padding = location;
		this.TabPurchaseOrder.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPurchaseOrder4 = this.TabPurchaseOrder;
		System.Drawing.Size size = new System.Drawing.Size(1028, 522);
		tabPurchaseOrder4.Size = size;
		this.TabPurchaseOrder.TabIndex = 11;
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox1);
		this.TabPgPurchaseOrder.Controls.Add(this.lblhidden);
		System.Windows.Forms.TabPage tabPgPurchaseOrder = this.TabPgPurchaseOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseOrder.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseOrder2 = this.TabPgPurchaseOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseOrder2.Margin = margin;
		this.TabPgPurchaseOrder.Name = "TabPgPurchaseOrder";
		System.Windows.Forms.TabPage tabPgPurchaseOrder3 = this.TabPgPurchaseOrder;
		size = new System.Drawing.Size(1020, 496);
		tabPgPurchaseOrder3.Size = size;
		this.TabPgPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Text = "Criteria";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.cboSupplier);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.grpShopInfo);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 487);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(275, 55);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(119, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 15;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 442);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(238, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 8;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShopInfo;
		location = new System.Drawing.Point(770, 11);
		groupBox3.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 424);
		groupBox4.Size = size;
		this.grpShopInfo.TabIndex = 7;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(9, 16);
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
		size = new System.Drawing.Size(225, 405);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox2.Controls.Add(this.chkIncReturnDate);
		this.GroupBox2.Controls.Add(this.chkInclGRNDate);
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.txtReturnNo);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.txtGRNNo);
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.txtOrderNo);
		this.GroupBox2.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(5, 11);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(394, 203);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Criteria";
		this.chkIncReturnDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkIncReturnDate;
		location = new System.Drawing.Point(8, 127);
		checkBox.Location = location;
		this.chkIncReturnDate.Name = "chkIncReturnDate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIncReturnDate;
		size = new System.Drawing.Size(122, 17);
		checkBox2.Size = size;
		this.chkIncReturnDate.TabIndex = 14;
		this.chkIncReturnDate.Text = "Include Return Date";
		this.chkIncReturnDate.UseVisualStyleBackColor = true;
		this.chkInclGRNDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkInclGRNDate;
		location = new System.Drawing.Point(9, 73);
		checkBox3.Location = location;
		this.chkInclGRNDate.Name = "chkInclGRNDate";
		System.Windows.Forms.CheckBox checkBox4 = this.chkInclGRNDate;
		size = new System.Drawing.Size(114, 17);
		checkBox4.Size = size;
		this.chkInclGRNDate.TabIndex = 12;
		this.chkInclGRNDate.Text = "Include GRN Date";
		this.chkInclGRNDate.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.dtpRFromDate);
		this.GroupBox4.Controls.Add(this.dtpRToDate);
		this.GroupBox4.Controls.Add(this.Label7);
		this.GroupBox4.Controls.Add(this.Label8);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(5, 142);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(386, 35);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 13;
		this.GroupBox4.TabStop = false;
		this.dtpRFromDate.Enabled = false;
		this.dtpRFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpRFromDate;
		location = new System.Drawing.Point(62, 10);
		dateTimePicker.Location = location;
		this.dtpRFromDate.Name = "dtpRFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpRFromDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker2.Size = size;
		this.dtpRFromDate.TabIndex = 9;
		this.dtpRToDate.Enabled = false;
		this.dtpRToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpRToDate;
		location = new System.Drawing.Point(266, 10);
		dateTimePicker3.Location = location;
		this.dtpRToDate.Name = "dtpRToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpRToDate;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker4.Size = size;
		this.dtpRToDate.TabIndex = 11;
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label = this.Label7;
		location = new System.Drawing.Point(1, 12);
		label.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label2 = this.Label7;
		size = new System.Drawing.Size(59, 13);
		label2.Size = size;
		this.Label7.TabIndex = 8;
		this.Label7.Text = "From Date:";
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label8;
		location = new System.Drawing.Point(190, 12);
		label3.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label4 = this.Label8;
		size = new System.Drawing.Size(49, 13);
		label4.Size = size;
		this.Label8.TabIndex = 10;
		this.Label8.Text = "To Date:";
		this.GroupBox3.Controls.Add(this.dtpGFromDate);
		this.GroupBox3.Controls.Add(this.dtpGToDate);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(5, 84);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(386, 41);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 12;
		this.GroupBox3.TabStop = false;
		this.dtpGFromDate.Enabled = false;
		this.dtpGFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpGFromDate;
		location = new System.Drawing.Point(62, 15);
		dateTimePicker5.Location = location;
		this.dtpGFromDate.Name = "dtpGFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpGFromDate;
		size = new System.Drawing.Size(120, 20);
		dateTimePicker6.Size = size;
		this.dtpGFromDate.TabIndex = 9;
		this.dtpGToDate.Enabled = false;
		this.dtpGToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpGToDate;
		location = new System.Drawing.Point(266, 15);
		dateTimePicker7.Location = location;
		this.dtpGToDate.Name = "dtpGToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpGToDate;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker8.Size = size;
		this.dtpGToDate.TabIndex = 11;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(1, 17);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(59, 13);
		label6.Size = size;
		this.Label5.TabIndex = 8;
		this.Label5.Text = "From Date:";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(190, 17);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(49, 13);
		label8.Size = size;
		this.Label6.TabIndex = 10;
		this.Label6.Text = "To Date:";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(194, 47);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(75, 13);
		label10.Size = size;
		this.Label4.TabIndex = 6;
		this.Label4.Text = "Vendor Name:";
		System.Windows.Forms.TextBox textBox = this.txtReturnNo;
		location = new System.Drawing.Point(269, 14);
		textBox.Location = location;
		this.txtReturnNo.MaxLength = 20;
		this.txtReturnNo.Name = "txtReturnNo";
		this.txtReturnNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox2 = this.txtReturnNo;
		size = new System.Drawing.Size(119, 20);
		textBox2.Size = size;
		this.txtReturnNo.TabIndex = 5;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(194, 17);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(59, 13);
		label12.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Return No:";
		System.Windows.Forms.TextBox textBox3 = this.txtGRNNo;
		location = new System.Drawing.Point(64, 44);
		textBox3.Location = location;
		this.txtGRNNo.MaxLength = 20;
		this.txtGRNNo.Name = "txtGRNNo";
		this.txtGRNNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox4 = this.txtGRNNo;
		size = new System.Drawing.Size(125, 20);
		textBox4.Size = size;
		this.txtGRNNo.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(7, 47);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(51, 13);
		label14.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "GRN No:";
		System.Windows.Forms.TextBox textBox5 = this.txtOrderNo;
		location = new System.Drawing.Point(64, 14);
		textBox5.Location = location;
		this.txtOrderNo.MaxLength = 20;
		this.txtOrderNo.Name = "txtOrderNo";
		this.txtOrderNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox6 = this.txtOrderNo;
		size = new System.Drawing.Size(125, 20);
		textBox6.Size = size;
		this.txtOrderNo.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label1;
		location = new System.Drawing.Point(7, 17);
		label15.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label16 = this.Label1;
		size = new System.Drawing.Size(53, 13);
		label16.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Order No:";
		this.lblhidden.AutoSize = true;
		System.Windows.Forms.Label label17 = this.lblhidden;
		location = new System.Drawing.Point(15, 207);
		label17.Location = location;
		this.lblhidden.Name = "lblhidden";
		System.Windows.Forms.Label label18 = this.lblhidden;
		size = new System.Drawing.Size(0, 13);
		label18.Size = size;
		this.lblhidden.TabIndex = 23;
		this.lblhidden.Visible = false;
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		size = new System.Drawing.Size(1020, 496);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Records";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(6, 6);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(1009, 484);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 11;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.None;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 438);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1002, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(982, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 4;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 2;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label9.BackColor = System.Drawing.Color.Transparent;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(1, 4);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(697, 24);
		label20.Size = size;
		this.Label9.TabIndex = 14;
		this.Label9.Text = "F-17 PO Receiving/Return Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		location = new System.Drawing.Point(782, 27);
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
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 15;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this.TabPurchaseOrder);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmPurchaseReturnReport";
		this.Text = "F-17 PO Receiving/Return Report";
		this.TabPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.TabPgPurchaseOrder.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[9].Visible = false;
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].FormatString = "";
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].FormatString = "";
			grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[22].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].HeaderAlignment = TextAlignment.Far;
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DisplayMember = "Supplier Name";
			cboSupplier.ValueMember = "Supplier ID";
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
		bool result = default(bool);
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
			if (lstShopInfo.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return;
			}
			if (chkInclGRNDate.Checked && DateTime.Compare(dtpGFromDate.Value.Date, dtpGToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDateValidation"));
				return;
			}
			if (chkIncReturnDate.Checked && DateTime.Compare(dtpRFromDate.Value.Date, dtpRToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDateValidation"));
				return;
			}
			string empty = string.Empty;
			empty = " SELECT     tblDefSuppliers.field_name AS [Supplier Name], tblDefSuppliers.field_code AS [Supplier No],  tblDefShops.shop_name as [Shop Name],tblLineItem.[Line Item Name], tblPurchaseOrders.po_no as [PO No.],   tblPurchaseOrders.po_date as [PO Date], SUM(isnull(tblPurchaseOrderDetail.po_qty,0) * isnull(tblPurchaseOrderDetail.Product_Unit_Price,0) +  isnull(tblPurchaseOrderDetail.Total_ST_Amount,0))  AS [Total PO Cost], SUM(isnull(tblPurchaseOrderDetail.Product_Retail_Price,0) *  (isnull(tblPurchaseOrderDetail.po_qty,0)* isnull(tblPurchaseOrderDetail.Purchase_factor,1))) AS [Total Retail Price], tblSupplierInvoice.shop_id,  tblSupplierInvoice.batch_no,  SUM(isnull(tblPurchaseOrderDetail.po_qty,0)) AS [Total PO Qty], tblSupplierInvoice.invoice_date    as [Receive Date], tblSuppPurchaseReturn.return_date as [Return Date]  , tblSupplierInvoice.Batch_No AS [GRN No.],tblSupplierInvoice.bill_No as [Bill No.],(isnull(GRNDetail.Cost-GRNDetail.GST,0)) as [Cost excl GST(GRN)],isnull(GRNDetail.GST,0) as [GST(GRN)],(isnull(GRNDetail.Cost,0))  as [Cost Incl GST(GRN)],Max(isNull(GRNDetail.TotalRVal,0)) as [Total Retail Value(GRN)],Max(isNull(GRNDetail.GRNQty,0)) as [Received Qty(GRN)], tblSuppPurchaseReturn.return_no AS [Purchase Return No.],  (isnull((ReturnDetail.Cost-ReturnDetail.GST) * -1,0)) as [Cost excl GST(Return)]  ,isnull(ReturnDetail.GST * -1,0) as [GST(Return)],  (isnull(ReturnDetail.Cost * -1,0))  as [Cost Incl GST(Return)],Max(isNull(ReturnDetail.TotalRVal * -1,0)) as [Total Retail Value(Return)],Max(isNull(ReturnDetail.ReturnQty * -1,0)) as [Received Qty(Return)]   FROM         tblSupplierInvoice INNER JOIN  tblDefSuppliers ON  tblSupplierInvoice.supplier_id = tblDefSuppliers.supplier_id INNER JOIN  tblDefShops ON tblSupplierInvoice.shop_id = tblDefShops.shop_id  LEFT OUTER JOIN  tblPurchaseOrderDetail INNER JOIN  tblPurchaseOrders ON tblPurchaseOrderDetail.po_id = tblPurchaseOrders.po_id  AND tblPurchaseOrderDetail.shop_id = tblPurchaseOrders.shop_id ON   tblSupplierInvoice.UserType = tblPurchaseOrders.UserType   AND tblSupplierInvoice.po_id = tblPurchaseOrders.po_id AND   tblSupplierInvoice.shop_id = tblPurchaseOrders.shop_id  LEFT OUTER JOIN  tblSuppPurchaseReturn ON tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id AND    tblSupplierInvoice.batch_no = tblSuppPurchaseReturn.invoice_id  inner join  (SELECT  * FROM  (SELECT ROW_NUMBER() OVER (PARTITION BY tblSupplierInvoice.batch_no,tblSupplierInvoice.shop_id  ORDER BY tblSupplierInvoice.batch_no, tblSupplierInvoice.shop_id ASC) AS Row,field_name as [Line Item Name],  tblSupplierInvoice.batch_no, tblSupplierInvoice.shop_id FROM         tblProductionInventory INNER JOIN  tblSupplierInvoice  ON tblSupplierInvoice.batch_no = tblProductionInventory.Batch_No AND tblSupplierInvoice.shop_id = tblProductionInventory.shop_id  INNER JOIN  tblProductItem ON tblProductionInventory.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts  ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ";
			if (chkInclGRNDate.Checked)
			{
				empty = empty + " and tblsupplierinvoice.invoice_date between '" + dtpGFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpGToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			empty += " )  as tbl  WHERE Row = 1";
			empty += "  ) as tblLineItem on tblsupplierInvoice.batch_No=tblLineItem.batch_No and tblsupplierInvoice.shop_id=tblLineItem.shop_id   inner join (SELECT     SUM(isnull(Purchase_Qty,0)) AS GRNQty, Batch_No, shop_id, Sum(isnull(transfer_quantity,0) * (isnull(Product_Unit_Price,0))) as [Cost]  ,SUM(isnull(Sale_Tax_Amount,0)*isnull(Purchase_qty,0)) as GST,SUM(((isnull(Price,0))*(isnull(Purchase_qty,0) * isnull(Purchase_factor,1)))) as [TotalRVal]   FROM tblProductionInventory";
			empty += " WHERE     (batch_type = 'Purchase')  ";
			if (chkInclGRNDate.Checked)
			{
				empty = empty + " and transaction_date between '" + dtpGFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpGToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			empty += " GROUP BY Batch_No, shop_id  ) as GRNDetail on GRNDetail.batch_no=tblsupplierinvoice.batch_no and GRNDetail.shop_id=tblsupplierinvoice.shop_id  Left Outer Join (SELECT     SUM(isnull(Purchase_Qty,0)) AS ReturnQty, Batch_No, shop_id, Sum(isnull(Purchase_Qty,0) * (isnull(Product_Unit_Price,0))) as [Cost]  ,SUM(isnull(Sale_Tax_Amount,0)*isnull(Purchase_qty,0)) as GST,SUM(((isnull(Price,0))*(isnull(Purchase_qty,0) * isnull(Purchase_factor,1)))) as [TotalRVal]   FROM tblProductionInventory  ";
			empty += " WHERE     (batch_type = 'Return')  ";
			if (chkInclGRNDate.Checked)
			{
				empty = empty + " and transaction_date between '" + dtpGFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpGToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			empty = empty + " GROUP BY Batch_No, shop_id  ) as ReturnDetail on ReturnDetail.batch_no=tblSuppPurchaseReturn.return_id and ReturnDetail.shop_id=tblSuppPurchaseReturn.shop_id  where tblSupplierInvoice.shop_id in (" + lstShopInfo.SelectedIDs + ")";
			if (chkInclGRNDate.Checked)
			{
				empty = empty + " and tblsupplierinvoice.invoice_date between '" + dtpGFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpGToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			if (chkIncReturnDate.Checked)
			{
				empty = empty + " and tblsupppurchasereturn.return_date between '" + dtpRFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpRToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ";
			}
			if (Operators.ConditionalCompareObjectGreater(cboSupplier.SelectedValue, 0, TextCompare: false))
			{
				empty = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(empty + " and tblsupplierinvoice.supplier_id=", cboSupplier.SelectedValue), " "));
			}
			if (txtOrderNo.Text.Length > 0)
			{
				empty = empty + " and tblPurchaseOrders.po_id=" + txtOrderNo.Text + " ";
			}
			if (txtReturnNo.Text.Length > 0)
			{
				empty = empty + " and tblsuppPurchaseReturn.return_id=" + txtReturnNo.Text + " ";
			}
			if (txtGRNNo.Text.Length > 0)
			{
				empty = empty + " and tblsupplierinvoice.Batch_no=" + txtGRNNo.Text + " ";
			}
			empty += " GROUP BY tblSupplierInvoice.batch_no, tblSupplierInvoice.shop_id, tblPurchaseOrders.po_no, tblPurchaseOrders.po_date, tblDefSuppliers.field_name,    tblDefSuppliers.field_code, tblDefShops.shop_name, tblSuppPurchaseReturn.return_date, tblSupplierInvoice.invoice_date,  tblSupplierInvoice.bill_No,  tblSuppPurchaseReturn.return_no,tblSupplierInvoice.invoice_amount ,tblLineItem.[Line Item Name],GRNDetail.Cost,GRNDetail.GST,ReturnDetail.Cost,ReturnDetail.GST ";
			DataTable dataTable = new DALReports().GetDataTable(empty);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (chkInclGRNDate.Checked)
			{
				UiCtrlGridBar2.txtGridTitle.Text = "F-17 PO Receiving/Return Report Dated( " + dtpGFromDate.Value.Date.ToString("dd-MMM-yyyy") + " To " + dtpGToDate.Value.Date.ToString("dd-MMM-yyyy") + " )";
			}
			else
			{
				UiCtrlGridBar2.txtGridTitle.Text = "F-17 PO Receiving/Return Report";
			}
			if (dataTable.Rows.Count > 0)
			{
				TabPurchaseOrder.SelectedIndex = 1;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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

	private void frmPurchaseReturnReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmPurchaseReturnReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			lstShopInfo.ConfigureControl();
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			txtOrderNo.Focus();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpGFromDate, 30))
			{
				dtpGFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpRFromDate, 30))
			{
				dtpRFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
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

	private void chkInclGRNDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkInclGRNDate.Checked)
			{
				dtpGFromDate.Enabled = true;
				dtpGToDate.Enabled = true;
			}
			else
			{
				dtpGFromDate.Enabled = false;
				dtpGToDate.Enabled = false;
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

	private void chkIncReturnDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIncReturnDate.Checked)
			{
				dtpRFromDate.Enabled = true;
				dtpRToDate.Enabled = true;
			}
			else
			{
				dtpRFromDate.Enabled = false;
				dtpRToDate.Enabled = false;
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

	private void txtOrderNo_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			TextBox textBox = (TextBox)sender;
			if (!char.IsDigit(e.KeyChar) & (e.KeyChar != '-'))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				txtOrderNo.Text = string.Empty;
				txtReturnNo.Text = string.Empty;
				txtGRNNo.Text = string.Empty;
				cboSupplier.SelectedIndex = 0;
				chkInclGRNDate.Checked = false;
				chkIncReturnDate.Checked = false;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpGFromDate, 30))
				{
					dtpGFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpRFromDate, 30))
				{
					dtpRFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpGToDate.Value = CBOCollectionDAL.GetServerDateTime();
				dtpRToDate.Value = CBOCollectionDAL.GetServerDateTime();
			}
			else
			{
				txtOrderNo.Text = Conversions.ToString(tbl.Rows.Find(txtOrderNo.Name)["Key_Values"]);
				txtReturnNo.Text = Conversions.ToString(tbl.Rows.Find(txtReturnNo.Name)["Key_Values"]);
				txtGRNNo.Text = Conversions.ToString(tbl.Rows.Find(txtGRNNo.Name)["Key_Values"]);
				cboSupplier.SelectedIndex = Conversions.ToInteger(tbl.Rows.Find(cboSupplier.Name)["Key_Values"]);
				chkInclGRNDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkInclGRNDate.Name)["Key_Values"]);
				chkIncReturnDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkIncReturnDate.Name)["Key_Values"]);
				dtpGFromDate.Value = Conversions.ToDate(tbl.Rows.Find(dtpGFromDate.Name)["Key_Values"]);
				dtpGToDate.Value = Conversions.ToDate(tbl.Rows.Find(dtpGToDate.Name)["Key_Values"]);
				dtpRFromDate.Value = Conversions.ToDate(tbl.Rows.Find(dtpRFromDate.Name)["Key_Values"]);
				dtpRToDate.Value = Conversions.ToDate(tbl.Rows.Find(dtpRToDate.Name)["Key_Values"]);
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
