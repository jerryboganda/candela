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
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Neodynamic.SDK.Barcode;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDiscountCoupon : Form, IGeneral
{
	private enum EnumGridLineItem
	{
		LineItemID,
		LineItemName,
		Percentage
	}

	private enum EnumGridRecords
	{
		CouponCode,
		CouponNo,
		DiscountAmtLimit,
		ValidFrom,
		ValidTo,
		Status,
		Print,
		ID
	}

	private enum EnumTabPages
	{
		TabCoupons,
		TabRecords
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

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCoupon")]
	private TabPage _TabPgCoupon;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtDiscountAmountLimit")]
	private TextBox _txtDiscountAmountLimit;

	[AccessedThroughProperty("txtNoOfCoupons")]
	private TextBox _txtNoOfCoupons;

	[AccessedThroughProperty("txtCouponCode")]
	private TextBox _txtCouponCode;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdLineItems")]
	private GridEX _grdLineItems;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("ValidToDate")]
	private DateTimePicker _ValidToDate;

	[AccessedThroughProperty("ValidFromDate")]
	private DateTimePicker _ValidFromDate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtSearchCode")]
	private TextBox _txtSearchCode;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("ToDate")]
	private DateTimePicker _ToDate;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("btnEqualDiscount")]
	private Button _btnEqualDiscount;

	[AccessedThroughProperty("btnprint")]
	private Button _btnprint;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("FromDateSearch")]
	private DateTimePicker _FromDateSearch;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnCouponSalesReport")]
	private ToolStripMenuItem _btnCouponSalesReport;

	private NameValueCollection mobjControlList;

	private DiscountCoupons mobjModel;

	private DALReports objReportDal;

	private int intPkId;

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
			EventHandler value2 = btnUpdate_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCity = value;
		}
	}

	internal virtual TabPage TabPgCoupon
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCoupon;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCoupon = value;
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

	internal virtual TextBox txtDiscountAmountLimit
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDiscountAmountLimit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtDiscountAmountLimit_KeyPress;
			if (_txtDiscountAmountLimit != null)
			{
				_txtDiscountAmountLimit.KeyPress -= value2;
			}
			_txtDiscountAmountLimit = value;
			if (_txtDiscountAmountLimit != null)
			{
				_txtDiscountAmountLimit.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtNoOfCoupons
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNoOfCoupons;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtNoOfCoupons_KeyPress;
			if (_txtNoOfCoupons != null)
			{
				_txtNoOfCoupons.KeyPress -= value2;
			}
			_txtNoOfCoupons = value;
			if (_txtNoOfCoupons != null)
			{
				_txtNoOfCoupons.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtCouponCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCouponCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCouponCode = value;
		}
	}

	internal virtual TabPage TabPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRecords = value;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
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

	internal virtual GridEX grdLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdLineItems_UpdatingCell;
			if (_grdLineItems != null)
			{
				_grdLineItems.UpdatingCell -= value2;
			}
			_grdLineItems = value;
			if (_grdLineItems != null)
			{
				_grdLineItems.UpdatingCell += value2;
			}
		}
	}

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker ValidToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ValidToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ValidToDate = value;
		}
	}

	internal virtual DateTimePicker ValidFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ValidFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ValidFromDate = value;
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

	internal virtual TextBox txtSearchCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSearchCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSearchCode = value;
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

	internal virtual DateTimePicker ToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToDate = value;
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

	internal virtual Button btnEqualDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEqualDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEqualDiscount_Click;
			if (_btnEqualDiscount != null)
			{
				_btnEqualDiscount.Click -= value2;
			}
			_btnEqualDiscount = value;
			if (_btnEqualDiscount != null)
			{
				_btnEqualDiscount.Click += value2;
			}
		}
	}

	internal virtual Button btnprint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnprint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnprint_Click;
			if (_btnprint != null)
			{
				_btnprint.Click -= value2;
			}
			_btnprint = value;
			if (_btnprint != null)
			{
				_btnprint.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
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

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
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

	internal virtual DateTimePicker FromDateSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _FromDateSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FromDateSearch = value;
		}
	}

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnCouponSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCouponSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCouponSalesReport_Click;
			if (_btnCouponSalesReport != null)
			{
				_btnCouponSalesReport.Click -= value2;
			}
			_btnCouponSalesReport = value;
			if (_btnCouponSalesReport != null)
			{
				_btnCouponSalesReport.Click += value2;
			}
		}
	}

	public frmDiscountCoupon()
	{
		base.FormClosing += frmDiscountCoupon_FormClosing;
		base.Load += frmDiscountCoupon_Load;
		base.KeyDown += frmDiscountCoupon_KeyDown;
		__ENCAddToList(this);
		objReportDal = new DALReports();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDiscountCoupon));
		this.Panel1 = new System.Windows.Forms.Panel();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.btnCouponSalesReport = new System.Windows.Forms.ToolStripMenuItem();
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
		this.btnprint = new System.Windows.Forms.Button();
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCoupon = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grdLineItems = new Janus.Windows.GridEX.GridEX();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.btnEqualDiscount = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtCouponCode = new System.Windows.Forms.TextBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ValidFromDate = new System.Windows.Forms.DateTimePicker();
		this.ValidToDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtNoOfCoupons = new System.Windows.Forms.TextBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.txtDiscountAmountLimit = new System.Windows.Forms.TextBox();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.FromDateSearch = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.ToDate = new System.Windows.Forms.DateTimePicker();
		this.txtSearchCode = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.TabCity.SuspendLayout();
		this.TabPgCoupon.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLineItems).BeginInit();
		this.GroupBox9.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		System.Drawing.Point location = new System.Drawing.Point(8, 560);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(689, 0);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 56;
		this.ToolStrip2.Text = "ToolStrip2";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.btnCouponSalesReport });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.btnCouponSalesReport.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnCouponSalesReport.Name = "btnCouponSalesReport";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnCouponSalesReport;
		size = new System.Drawing.Size(212, 22);
		toolStripMenuItem.Size = size;
		this.btnCouponSalesReport.Text = "C-21 Coupon Sales Report";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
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
		this.btnNew.TabIndex = 0;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnprint.Image = Candela.My.Resources.Resources.Print_Coupans;
		System.Windows.Forms.Button button21 = this.btnprint;
		location = new System.Drawing.Point(654, 8);
		button21.Location = location;
		this.btnprint.Name = "btnprint";
		System.Windows.Forms.Button button22 = this.btnprint;
		size = new System.Drawing.Size(48, 44);
		button22.Size = size;
		this.btnprint.TabIndex = 1;
		this.btnprint.Tag = "HideText";
		this.btnprint.Text = " ";
		this.btnprint.UseVisualStyleBackColor = true;
		this.TabCity.Controls.Add(this.TabPgCoupon);
		this.TabCity.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		location = new System.Drawing.Point(6, 4);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		size = new System.Drawing.Size(1028, 556);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 0;
		this.TabPgCoupon.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCoupon = this.TabPgCoupon;
		location = new System.Drawing.Point(4, 22);
		tabPgCoupon.Location = location;
		System.Windows.Forms.TabPage tabPgCoupon2 = this.TabPgCoupon;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCoupon2.Margin = margin;
		this.TabPgCoupon.Name = "TabPgCoupon";
		System.Windows.Forms.TabPage tabPgCoupon3 = this.TabPgCoupon;
		size = new System.Drawing.Size(1020, 530);
		tabPgCoupon3.Size = size;
		this.TabPgCoupon.TabIndex = 0;
		this.TabPgCoupon.Text = "Discount Coupon";
		this.TabPgCoupon.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox10);
		this.GroupBox1.Controls.Add(this.GroupBox9);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 521);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox10.Controls.Add(this.grdLineItems);
		this.GroupBox10.Controls.Add(this.btnGenerate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox10;
		location = new System.Drawing.Point(6, 145);
		groupBox3.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox10;
		size = new System.Drawing.Size(524, 299);
		groupBox4.Size = size;
		this.GroupBox10.TabIndex = 18;
		this.GroupBox10.TabStop = false;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdLineItems.DesignTimeLayout = gridEXLayout;
		this.grdLineItems.EmptyRows = true;
		this.grdLineItems.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdLineItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdLineItems.GroupByBoxVisible = false;
		this.grdLineItems.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdLineItems;
		location = new System.Drawing.Point(6, 10);
		gridEX.Location = location;
		this.grdLineItems.Name = "grdLineItems";
		this.grdLineItems.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdLineItems;
		size = new System.Drawing.Size(510, 235);
		gridEX2.Size = size;
		this.grdLineItems.TabIndex = 8;
		this.grdLineItems.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		System.Windows.Forms.Button button23 = this.btnGenerate;
		location = new System.Drawing.Point(354, 251);
		button23.Location = location;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button24 = this.btnGenerate;
		size = new System.Drawing.Size(159, 41);
		button24.Size = size;
		this.btnGenerate.TabIndex = 0;
		this.btnGenerate.Text = "Generate";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.GroupBox9.Controls.Add(this.GroupBox11);
		this.GroupBox9.Controls.Add(this.GroupBox5);
		this.GroupBox9.Controls.Add(this.GroupBox8);
		this.GroupBox9.Controls.Add(this.GroupBox6);
		this.GroupBox9.Controls.Add(this.GroupBox7);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox9;
		location = new System.Drawing.Point(6, 9);
		groupBox5.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox9;
		size = new System.Drawing.Size(524, 130);
		groupBox6.Size = size;
		this.GroupBox9.TabIndex = 0;
		this.GroupBox9.TabStop = false;
		this.GroupBox11.Controls.Add(this.btnEqualDiscount);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox11;
		location = new System.Drawing.Point(352, 73);
		groupBox7.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox11;
		size = new System.Drawing.Size(166, 52);
		groupBox8.Size = size;
		this.GroupBox11.TabIndex = 4;
		this.GroupBox11.TabStop = false;
		System.Windows.Forms.Button button25 = this.btnEqualDiscount;
		location = new System.Drawing.Point(5, 9);
		button25.Location = location;
		this.btnEqualDiscount.Name = "btnEqualDiscount";
		System.Windows.Forms.Button button26 = this.btnEqualDiscount;
		size = new System.Drawing.Size(159, 42);
		button26.Size = size;
		this.btnEqualDiscount.TabIndex = 0;
		this.btnEqualDiscount.Text = "Apply 100% Discount";
		this.btnEqualDiscount.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.txtCouponCode);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(6, 19);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(165, 50);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Coupon Code";
		System.Windows.Forms.TextBox textBox = this.txtCouponCode;
		location = new System.Drawing.Point(6, 19);
		textBox.Location = location;
		this.txtCouponCode.MaxLength = 50;
		this.txtCouponCode.Name = "txtCouponCode";
		System.Windows.Forms.TextBox textBox2 = this.txtCouponCode;
		size = new System.Drawing.Size(153, 20);
		textBox2.Size = size;
		this.txtCouponCode.TabIndex = 0;
		this.txtCouponCode.Tag = "IsRequired";
		this.GroupBox8.Controls.Add(this.Label1);
		this.GroupBox8.Controls.Add(this.ValidFromDate);
		this.GroupBox8.Controls.Add(this.ValidToDate);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox8;
		location = new System.Drawing.Point(6, 73);
		groupBox11.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox8;
		size = new System.Drawing.Size(343, 48);
		groupBox12.Size = size;
		this.GroupBox8.TabIndex = 3;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(163, 21);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label1;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label3 = this.Label1;
		size = new System.Drawing.Size(10, 13);
		label3.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "-";
		this.ValidFromDate.Checked = false;
		this.ValidFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker validFromDate = this.ValidFromDate;
		location = new System.Drawing.Point(4, 18);
		validFromDate.Location = location;
		System.Windows.Forms.DateTimePicker validFromDate2 = this.ValidFromDate;
		margin = new System.Windows.Forms.Padding(2);
		validFromDate2.Margin = margin;
		this.ValidFromDate.Name = "ValidFromDate";
		System.Windows.Forms.DateTimePicker validFromDate3 = this.ValidFromDate;
		size = new System.Drawing.Size(154, 20);
		validFromDate3.Size = size;
		this.ValidFromDate.TabIndex = 0;
		this.ValidToDate.Checked = false;
		this.ValidToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker validToDate = this.ValidToDate;
		location = new System.Drawing.Point(177, 18);
		validToDate.Location = location;
		System.Windows.Forms.DateTimePicker validToDate2 = this.ValidToDate;
		margin = new System.Windows.Forms.Padding(2);
		validToDate2.Margin = margin;
		this.ValidToDate.Name = "ValidToDate";
		System.Windows.Forms.DateTimePicker validToDate3 = this.ValidToDate;
		size = new System.Drawing.Size(153, 20);
		validToDate3.Size = size;
		this.ValidToDate.TabIndex = 2;
		this.GroupBox6.Controls.Add(this.txtNoOfCoupons);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox6;
		location = new System.Drawing.Point(177, 17);
		groupBox13.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox6;
		size = new System.Drawing.Size(170, 52);
		groupBox14.Size = size;
		this.GroupBox6.TabIndex = 1;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "No. of Coupons";
		System.Windows.Forms.TextBox textBox3 = this.txtNoOfCoupons;
		location = new System.Drawing.Point(6, 21);
		textBox3.Location = location;
		this.txtNoOfCoupons.MaxLength = 4;
		this.txtNoOfCoupons.Name = "txtNoOfCoupons";
		System.Windows.Forms.TextBox textBox4 = this.txtNoOfCoupons;
		size = new System.Drawing.Size(153, 20);
		textBox4.Size = size;
		this.txtNoOfCoupons.TabIndex = 0;
		this.txtNoOfCoupons.Tag = "IsRequired";
		this.txtNoOfCoupons.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.GroupBox7.Controls.Add(this.txtDiscountAmountLimit);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox7;
		location = new System.Drawing.Point(353, 19);
		groupBox15.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox7;
		size = new System.Drawing.Size(164, 50);
		groupBox16.Size = size;
		this.GroupBox7.TabIndex = 2;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Discount Amount Limit";
		System.Windows.Forms.TextBox textBox5 = this.txtDiscountAmountLimit;
		location = new System.Drawing.Point(6, 19);
		textBox5.Location = location;
		this.txtDiscountAmountLimit.MaxLength = 14;
		this.txtDiscountAmountLimit.Name = "txtDiscountAmountLimit";
		System.Windows.Forms.TextBox textBox6 = this.txtDiscountAmountLimit;
		size = new System.Drawing.Size(153, 20);
		textBox6.Size = size;
		this.txtDiscountAmountLimit.TabIndex = 0;
		this.txtDiscountAmountLimit.Tag = "IsRequired";
		this.txtDiscountAmountLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TabPgRecords.Controls.Add(this.GroupBox3);
		this.TabPgRecords.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabPgRecords3 = this.TabPgRecords;
		size = new System.Drawing.Size(1020, 530);
		tabPgRecords3.Size = size;
		this.TabPgRecords.TabIndex = 1;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.btnprint);
		this.GroupBox3.Controls.Add(this.btnSearch);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		this.GroupBox3.Controls.Add(this.txtSearchCode);
		this.GroupBox3.Controls.Add(this.Label3);
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox3;
		location = new System.Drawing.Point(0, 3);
		groupBox17.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox3;
		size = new System.Drawing.Size(1014, 62);
		groupBox18.Size = size;
		this.GroupBox3.TabIndex = 11;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button27 = this.btnSearch;
		location = new System.Drawing.Point(573, 8);
		button27.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button28 = this.btnSearch;
		size = new System.Drawing.Size(75, 44);
		button28.Size = size;
		this.btnSearch.TabIndex = 6;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.FromDateSearch);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.ToDate);
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox4;
		location = new System.Drawing.Point(324, 8);
		groupBox19.Location = location;
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox20.Margin = margin;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox21.Padding = margin;
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox4;
		size = new System.Drawing.Size(234, 44);
		groupBox22.Size = size;
		this.GroupBox4.TabIndex = 5;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.FromDateSearch.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker fromDateSearch = this.FromDateSearch;
		location = new System.Drawing.Point(6, 18);
		fromDateSearch.Location = location;
		this.FromDateSearch.Name = "FromDateSearch";
		System.Windows.Forms.DateTimePicker fromDateSearch2 = this.FromDateSearch;
		size = new System.Drawing.Size(105, 20);
		fromDateSearch2.Size = size;
		this.FromDateSearch.TabIndex = 3;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label4 = this.Label4;
		location = new System.Drawing.Point(112, 20);
		label4.Location = location;
		System.Windows.Forms.Label label5 = this.Label4;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label5.Margin = margin;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(10, 13);
		label6.Size = size;
		this.Label4.TabIndex = 2;
		this.Label4.Text = "-";
		this.ToDate.Checked = false;
		this.ToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker toDate = this.ToDate;
		location = new System.Drawing.Point(124, 18);
		toDate.Location = location;
		System.Windows.Forms.DateTimePicker toDate2 = this.ToDate;
		margin = new System.Windows.Forms.Padding(2);
		toDate2.Margin = margin;
		this.ToDate.Name = "ToDate";
		System.Windows.Forms.DateTimePicker toDate3 = this.ToDate;
		size = new System.Drawing.Size(105, 20);
		toDate3.Size = size;
		this.ToDate.TabIndex = 1;
		System.Windows.Forms.TextBox textBox7 = this.txtSearchCode;
		location = new System.Drawing.Point(96, 26);
		textBox7.Location = location;
		this.txtSearchCode.MaxLength = 50;
		this.txtSearchCode.Name = "txtSearchCode";
		System.Windows.Forms.TextBox textBox8 = this.txtSearchCode;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtSearchCode.TabIndex = 4;
		this.txtSearchCode.Tag = "";
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(7, 29);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Coupon Code";
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox2;
		location = new System.Drawing.Point(2, 68);
		groupBox23.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 460);
		groupBox24.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout2.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout2;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 419);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmDiscountCoupon";
		this.Text = "Generate Discount Coupons";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.TabCity.ResumeLayout(false);
		this.TabPgCoupon.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdLineItems).EndInit();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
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
		try
		{
			string empty = string.Empty;
			empty = empty + " Where Status = 'Active' And IsLoyaltyCoupan<>1 AND (EnteredDateTime >= '" + Strings.Format(FromDateSearch.Value, "yyyy-MM-dd") + " 00:00:00' AND EnteredDateTime<= '" + Strings.Format(ToDate.Value, "yyyy-MM-dd") + " 23:59:59')";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSearchCode.Text, string.Empty, TextCompare: false) != 0)
			{
				empty = empty + " AND CouponCode = '" + txtSearchCode.Text + "'";
			}
			DataTable allCoupons = new DiscountCouponDAL().GetAllCoupons(empty);
			grdAllRecords.DataSource = allCoupons;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("Records");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, string.Empty, TextCompare: false) == 0)
			{
				grdLineItems.RootTable.Columns[0].Visible = false;
				grdLineItems.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdLineItems.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdLineItems.RootTable.Columns[2].EditType = EditType.TextBox;
				grdLineItems.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdLineItems.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				grdLineItems.RootTable.Columns[2].FormatString = "";
				grdLineItems.RootTable.Columns[1].Width = 300;
				grdLineItems.RootTable.Columns[2].Width = 180;
				grdLineItems.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdLineItems.Name, grdLineItems);
			}
			else
			{
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "####,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[0].Width = 150;
				grdAllRecords.RootTable.Columns[1].Width = 150;
				grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].Width = 150;
				grdAllRecords.RootTable.Columns[6].Width = 60;
				grdAllRecords.RootTable.Columns[3].Width = 180;
				grdAllRecords.RootTable.Columns[4].Width = 180;
				grdAllRecords.RootTable.Columns[6].EditType = EditType.CheckBox;
				grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.CheckBox;
				grdAllRecords.RootTable.Columns[6].ActAsSelector = true;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			btnGenerate.Enabled = true;
			txtCouponCode.Enabled = true;
			txtDiscountAmountLimit.Enabled = true;
			txtNoOfCoupons.Enabled = true;
			btnEqualDiscount.Enabled = true;
			txtCouponCode.Text = string.Empty;
			txtDiscountAmountLimit.Text = string.Empty;
			txtNoOfCoupons.Text = "1";
			ValidFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			ValidToDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(1);
			grdLineItems.DataSource = new DiscountCouponDAL().GetLineItems();
			grdLineItems.RetrieveStructure();
			ApplyGridSettings();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				btnprint.Enabled = false;
			}
			if (mobjControlList["btnGenerate"] == null)
			{
				btnGenerate.Enabled = false;
			}
			btnUpdate.Enabled = false;
			if (Mode == global::Utility.Utility.EnumDataMode.Edit && mobjControlList["btnUpdate"] != null)
			{
				btnUpdate.Enabled = true;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCouponCode.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCouponCode"));
				txtCouponCode.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNoOfCoupons.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoofCoupons"));
				txtNoOfCoupons.Focus();
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDiscountAmountLimit.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDiscLimit"));
				txtDiscountAmountLimit.Focus();
				return false;
			}
			if (DateTime.Compare(ValidFromDate.Value.Date, ValidToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDateDiscount"));
				ValidFromDate.Focus();
				return false;
			}
			DataTable dataTable = (DataTable)grdLineItems.DataSource;
			DataRow[] array = dataTable.Select("[%] > 0 ");
			if (array.Length == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgLineitemsDisc"));
				return false;
			}
			FillModel();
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
		try
		{
			mobjModel = new DiscountCoupons();
			mobjModel.CouponID = intPkId;
			int num = Convert.ToInt32(txtNoOfCoupons.Text);
			List<CouponNoDetail> list = new List<CouponNoDetail>();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, string.Empty, TextCompare: false) == 0)
			{
				int num2 = num;
				int num3 = 1;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					CouponNoDetail couponNoDetail = new CouponNoDetail();
					byte[] value = Guid.NewGuid().ToByteArray();
					object obj = BitConverter.ToUInt32(value, 0) ^ BitConverter.ToUInt32(value, 4) ^ BitConverter.ToUInt32(value, 8) ^ BitConverter.ToUInt32(value, 12);
					couponNoDetail.CouponNo = Strings.Format(RuntimeHelpers.GetObjectValue(obj), "d10");
					list.Add(couponNoDetail);
					num3 = checked(num3 + 1);
				}
			}
			DiscountCoupons discountCoupons = mobjModel;
			discountCoupons.dtLineItems = (DataTable)grdLineItems.DataSource;
			discountCoupons.CouponNo = list;
			discountCoupons.ValidFrom = Conversions.ToDate(ValidFromDate.Text);
			discountCoupons.ValidTo = Conversions.ToDate(ValidToDate.Text);
			discountCoupons.CouponCode = txtCouponCode.Text.Replace("'", "''");
			discountCoupons.Disc_Amt_Limit = Convert.ToDouble(txtDiscountAmountLimit.Text);
			discountCoupons.EnterdByID = ModUtlVariables.gObjUserInfo.UserID;
			discountCoupons.ActivityLog.ShopID = -1;
			discountCoupons.ActivityLog.ScreenTitle = TabPgCoupon.Text;
			discountCoupons.ActivityLog.LogGroup = "Definition";
			discountCoupons.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			discountCoupons = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			txtCouponCode.Focus();
			throw ex2;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmDiscountCoupon_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmDiscountCoupon_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			txtNoOfCoupons.Text = "1";
			FromDateSearch.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			ValidToDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(1);
			grdLineItems.DataSource = new DiscountCouponDAL().GetLineItems();
			grdLineItems.RetrieveStructure();
			ApplyGridSettings();
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgGenerateCoupons"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				for (int num = new DiscountCouponDAL().Add(mobjModel); num > 0; num = new DiscountCouponDAL().AddCoupons(mobjModel))
				{
					mobjModel.CouponNo = GenerateCoupons(num);
				}
				ReSetControls();
				GetAllRecords();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAfterGeneration"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("IX_CouponMaster"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateCoupon"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
	}

	private void btnEqualDiscount_Click(object sender, EventArgs e)
	{
		try
		{
			grdLineItems.DataSource = new DiscountCouponDAL().GetLineItemsEqualDiscount();
			grdLineItems.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public List<CouponNoDetail> GenerateCoupons(int num)
	{
		try
		{
			List<CouponNoDetail> list = new List<CouponNoDetail>();
			int num2 = 1;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				CouponNoDetail couponNoDetail = new CouponNoDetail();
				byte[] value = Guid.NewGuid().ToByteArray();
				object obj = BitConverter.ToUInt32(value, 0) ^ BitConverter.ToUInt32(value, 4) ^ BitConverter.ToUInt32(value, 8) ^ BitConverter.ToUInt32(value, 12);
				couponNoDetail.CouponNo = Strings.Format(RuntimeHelpers.GetObjectValue(obj), "d10");
				list.Add(couponNoDetail);
				num2 = checked(num2 + 1);
			}
			return list;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(FromDateSearch.Value.Date, ToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToDateLessEqlFromDateDiscount"));
				FromDateSearch.Focus();
			}
			else
			{
				GetAllRecords();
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

	private void frmDiscountCoupon_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				Close();
				return;
			}
			if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Generate Discount Coupon");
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
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.U)) && btnUpdate.Enabled)
			{
				btnUpdate_Click(null, null);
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

	private void grdLineItems_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), string.Empty, TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			if (e.Column.Index != 2)
			{
				return;
			}
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = 0;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(e.Value, 100, TextCompare: false))
			{
				e.Value = 0;
			}
			Type typeFromHandle = typeof(Math);
			object[] array = new object[2];
			array[0] = RuntimeHelpers.GetObjectValue(e.Value);
			array[1] = global::Utility.Utility.gintAmountRound;
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, true };
			object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
			if (array3[0])
			{
				e.Value = RuntimeHelpers.GetObjectValue(array2[0]);
			}
			if (array3[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
			}
			e.Value = RuntimeHelpers.GetObjectValue(obj);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnprint_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		try
		{
			sqlConnection.Open();
			SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
			if (grdAllRecords.GetCheckedRows().Length <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCoupons"));
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgprintCoupons"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			DALReports dALReports = new DALReports();
			string strSql = " if exists (select * from sys.tables where name = 'tblRptCoupons') Delete from tblRptCoupons where PosCode = '" + ModUtlVariables.gObjUserInfo.POSCode + "' ";
			dALReports.ExecuteQuery(strSql);
			BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
			barcodeProfessional.Symbology = Symbology.Code128;
			barcodeProfessional.Extended = true;
			barcodeProfessional.AddChecksum = false;
			barcodeProfessional.BarHeight = 0.4000000059604645;
			GridEXRow[] checkedRows = grdAllRecords.GetCheckedRows();
			foreach (GridEXRow gridEXRow in checkedRows)
			{
				string strSql2 = "Exec spGetAllDiscounts @couponNo='" + gridEXRow.Cells["Coupon No."].Text + "'";
				DataTable dataTable = objReportDal.GetDataTable(strSql2);
				double num = Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["disc_per"]));
				bool flag = true;
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(num, row["disc_per"], TextCompare: false))
					{
						flag = false;
						break;
					}
				}
				barcodeProfessional.Code = gridEXRow.Cells["Coupon No."].Text;
				barcodeProfessional.DisplayCode = false;
				byte[] barcodeImage = barcodeProfessional.GetBarcodeImage(ImageFormat.Png);
				SqlParameter[] commandParameters = new SqlParameter[1]
				{
					new SqlParameter("@binaryValue", SqlDbType.VarBinary)
					{
						Value = barcodeImage
					}
				};
				string commandText = " Insert Into tblRptCoupons(CouponNo,ValidFrom,ValidTo,IsSameDiscount,PosCode,barcode) Values('" + gridEXRow.Cells["Coupon No."].Text + "','" + gridEXRow.Cells["Valid From"].Text + "','" + gridEXRow.Cells["Valid To"].Text + "', '" + Conversions.ToString(flag) + "', '" + ModUtlVariables.gObjUserInfo.POSCode + "', (@binaryValue)) ";
				long RecrodAffected = 0L;
				SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, commandParameters, ref RecrodAffected);
			}
			sqlTransaction.Commit();
			PrintReport();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void PrintReport()
	{
		try
		{
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FunAddReportPramaters()
	{
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Customer Reports\\rptDiscountCoupons.rpt");
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyTermsAndConditions", global::Utility.Utility.GetSystemConfigurationValue("Coupon_Terms_Conditions"));
			hashtable.Add("@PosCode", ModUtlVariables.gObjUserInfo.POSCode);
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			intPkId = Conversions.ToInteger(grdAllRecords.GetValue(7).ToString());
			string couponNo = grdAllRecords.GetValue(1).ToString();
			txtCouponCode.Text = grdAllRecords.GetValue(0).ToString();
			txtDiscountAmountLimit.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(2))), global::Utility.Utility.gintAmountRound));
			grdLineItems.DataSource = new DiscountCouponDAL().GetLineItems(couponNo);
			grdLineItems.RetrieveStructure();
			ApplyGridSettings();
			TabCity.SelectedIndex = 0;
			btnGenerate.Enabled = false;
			txtCouponCode.Enabled = false;
			txtNoOfCoupons.Enabled = false;
			DataRow dataRow = new DALReports().ReturnDataRow("select validfrom,validTo from tblcouponmaster where couponCOde='" + grdAllRecords.GetValue(0).ToString() + "'");
			if (dataRow != null)
			{
				ValidFromDate.Value = Conversions.ToDate(dataRow[0]);
				ValidToDate.Value = Conversions.ToDate(dataRow[1]);
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtNoOfCoupons_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if ((Strings.Asc(e.KeyChar) != 13 && Strings.Asc(e.KeyChar) != 8 && !Versioned.IsNumeric(e.KeyChar)) ? true : false)
			{
				e.Handled = true;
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

	private void txtDiscountAmountLimit_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (txtDiscountAmountLimit.Text.Length == 0))
			{
				txtDiscountAmountLimit.Text = "0.";
				e.Handled = true;
				txtDiscountAmountLimit.Select(txtDiscountAmountLimit.Text.Length, 0);
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & !txtDiscountAmountLimit.Text.Contains("."))
			{
				e.Handled = false;
			}
			else if (!char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) != 0) & !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			FillModel("Update");
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes && new DiscountCouponDAL().Update(mobjModel))
			{
				GetAllRecords();
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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

	private void btnCouponSalesReport_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.rptCouponSalesReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
