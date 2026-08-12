using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPurchaseTalkTimeVoucher : Form, IGeneral
{
	private enum EnumGridProducts
	{
		ProductItemId,
		ProductCode,
		ProductName,
		VendorCode,
		Qty,
		Price,
		Total,
		Delete
	}

	private enum EnumGridAllRecords
	{
		Downloadtime,
		Active,
		ProductItemId,
		ProductCode,
		ProductName,
		PurcahseId,
		RefNo,
		UsedAtshopId,
		UsedAtShopname,
		SendToshopId,
		SendToShopname,
		ReadyForSale
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPurchaseTalkTimeVoucher")]
	private TabControl _TabPurchaseTalkTimeVoucher;

	[AccessedThroughProperty("TabPgPurchaseTalkTime")]
	private TabPage _TabPgPurchaseTalkTime;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("gboxProduct")]
	private GroupBox _gboxProduct;

	[AccessedThroughProperty("uiCtrlProductCode1")]
	private uiCtrlProductCode _uiCtrlProductCode1;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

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

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("grdDtlRecords")]
	private GridEX _grdDtlRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("cboVendorCode")]
	private ComboBox _cboVendorCode;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("cboLineitems")]
	private ComboBox _cboLineitems;

	private NameValueCollection mobjControlList;

	private SupplierInvoice mobjModelGRN;

	private List<PurchaseTalktimeVoucher> lstVouchers;

	internal virtual TabControl TabPurchaseTalkTimeVoucher
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPurchaseTalkTimeVoucher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPurchaseTalkTimeVoucher = value;
		}
	}

	internal virtual TabPage TabPgPurchaseTalkTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPurchaseTalkTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPurchaseTalkTime = value;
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

	internal virtual GroupBox gboxProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _gboxProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gboxProduct = value;
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode1_GetProduct;
			if (_uiCtrlProductCode1 != null)
			{
				_uiCtrlProductCode1.GetProduct -= obj;
			}
			_uiCtrlProductCode1 = value;
			if (_uiCtrlProductCode1 != null)
			{
				_uiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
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

	internal virtual GridEX grdDtlRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDtlRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdDtlRecords_ColumnButtonClick;
			ColumnActionEventHandler value3 = grdDtlRecords_CellUpdated;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.ColumnButtonClick -= value2;
				_grdDtlRecords.CellUpdated -= value3;
			}
			_grdDtlRecords = value;
			if (_grdDtlRecords != null)
			{
				_grdDtlRecords.ColumnButtonClick += value2;
				_grdDtlRecords.CellUpdated += value3;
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
		}
	}

	internal virtual ComboBox cboVendorCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboVendorCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboVendorCode = value;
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

	internal virtual ComboBox cboLineitems
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLineitems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboLineitems = value;
		}
	}

	[DebuggerNonUserCode]
	public frmPurchaseTalkTimeVoucher()
	{
		base.KeyDown += frmPurchaseTalkTimeVoucher_KeyDown;
		base.Load += frmPurchaseTalkTimeVoucher_Load;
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
		this.TabPurchaseTalkTimeVoucher = new System.Windows.Forms.TabControl();
		this.TabPgPurchaseTalkTime = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnSearch = new System.Windows.Forms.Button();
		this.cboVendorCode = new System.Windows.Forms.ComboBox();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.grdDtlRecords = new Janus.Windows.GridEX.GridEX();
		this.gboxProduct = new System.Windows.Forms.GroupBox();
		this.cboLineitems = new System.Windows.Forms.ComboBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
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
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.uiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPurchaseTalkTimeVoucher.SuspendLayout();
		this.TabPgPurchaseTalkTime.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).BeginInit();
		this.gboxProduct.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPurchaseTalkTimeVoucher.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPurchaseTalkTimeVoucher.Controls.Add(this.TabPgPurchaseTalkTime);
		System.Windows.Forms.TabControl tabPurchaseTalkTimeVoucher = this.TabPurchaseTalkTimeVoucher;
		System.Drawing.Point location = new System.Drawing.Point(0, -1);
		tabPurchaseTalkTimeVoucher.Location = location;
		System.Windows.Forms.TabControl tabPurchaseTalkTimeVoucher2 = this.TabPurchaseTalkTimeVoucher;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPurchaseTalkTimeVoucher2.Margin = margin;
		this.TabPurchaseTalkTimeVoucher.Name = "TabPurchaseTalkTimeVoucher";
		System.Windows.Forms.TabControl tabPurchaseTalkTimeVoucher3 = this.TabPurchaseTalkTimeVoucher;
		location = new System.Drawing.Point(0, 0);
		tabPurchaseTalkTimeVoucher3.Padding = location;
		this.TabPurchaseTalkTimeVoucher.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPurchaseTalkTimeVoucher4 = this.TabPurchaseTalkTimeVoucher;
		System.Drawing.Size size = new System.Drawing.Size(1018, 554);
		tabPurchaseTalkTimeVoucher4.Size = size;
		this.TabPurchaseTalkTimeVoucher.TabIndex = 1;
		this.TabPgPurchaseTalkTime.Controls.Add(this.GroupBox2);
		this.TabPgPurchaseTalkTime.Controls.Add(this.gboxProduct);
		System.Windows.Forms.TabPage tabPgPurchaseTalkTime = this.TabPgPurchaseTalkTime;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseTalkTime.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseTalkTime2 = this.TabPgPurchaseTalkTime;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPurchaseTalkTime2.Margin = margin;
		this.TabPgPurchaseTalkTime.Name = "TabPgPurchaseTalkTime";
		System.Windows.Forms.TabPage tabPgPurchaseTalkTime3 = this.TabPgPurchaseTalkTime;
		size = new System.Drawing.Size(1010, 528);
		tabPgPurchaseTalkTime3.Size = size;
		this.TabPgPurchaseTalkTime.TabIndex = 0;
		this.TabPgPurchaseTalkTime.Text = "Purchase Talktime Voucher";
		this.TabPgPurchaseTalkTime.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.GroupBox1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.grdDtlRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 42);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1008, 482);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btnSearch);
		this.GroupBox1.Controls.Add(this.cboVendorCode);
		this.GroupBox1.Controls.Add(this.dtpTo);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 223);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1000, 40);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 11;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(229, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(73, 15);
		label2.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Vendor Code";
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(419, 14);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(54, 21);
		button2.Size = size;
		this.btnSearch.TabIndex = 38;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.cboVendorCode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboVendorCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboVendorCode.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboVendorCode;
		location = new System.Drawing.Point(302, 14);
		comboBox.Location = location;
		this.cboVendorCode.Name = "cboVendorCode";
		System.Windows.Forms.ComboBox comboBox2 = this.cboVendorCode;
		size = new System.Drawing.Size(113, 21);
		comboBox2.Size = size;
		this.cboVendorCode.TabIndex = 37;
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(115, 14);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 36;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(3, 14);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 35;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 262);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(996, 219);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 9;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDtlRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdDtlRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDtlRecords.EmptyRows = true;
		this.grdDtlRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDtlRecords.GroupByBoxVisible = false;
		this.grdDtlRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDtlRecords;
		location = new System.Drawing.Point(6, 10);
		gridEX3.Location = location;
		this.grdDtlRecords.Name = "grdDtlRecords";
		this.grdDtlRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDtlRecords;
		size = new System.Drawing.Size(997, 215);
		gridEX4.Size = size;
		this.grdDtlRecords.TabIndex = 8;
		this.grdDtlRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDtlRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.gboxProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gboxProduct.Controls.Add(this.uiCtrlProductCode1);
		this.gboxProduct.Controls.Add(this.UiCtrlGridBar1);
		this.gboxProduct.Controls.Add(this.chkHoldProduct);
		this.gboxProduct.Controls.Add(this.lblProduct);
		this.gboxProduct.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.gboxProduct;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.gboxProduct.Name = "gboxProduct";
		System.Windows.Forms.GroupBox groupBox6 = this.gboxProduct;
		size = new System.Drawing.Size(1021, 40);
		groupBox6.Size = size;
		this.gboxProduct.TabIndex = 1;
		this.gboxProduct.TabStop = false;
		this.cboLineitems.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboLineitems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLineitems.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboLineitems;
		location = new System.Drawing.Point(692, 15);
		comboBox3.Location = location;
		this.cboLineitems.Name = "cboLineitems";
		System.Windows.Forms.ComboBox comboBox4 = this.cboLineitems;
		size = new System.Drawing.Size(113, 21);
		comboBox4.Size = size;
		this.cboLineitems.TabIndex = 38;
		this.cboLineitems.Visible = false;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(277, 16);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 3;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblProduct;
		location = new System.Drawing.Point(8, 18);
		label3.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label4 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblProduct.TabIndex = 10;
		this.lblProduct.Text = "Product Code";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.cboLineitems);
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
		location = new System.Drawing.Point(0, 553);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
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
		this.btnFirst.TabIndex = 6;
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
		this.btnCancel.TabIndex = 4;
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
		this.btnPrevious.TabIndex = 7;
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
		this.btnDelete.TabIndex = 3;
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
		this.btnNext.TabIndex = 8;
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
		this.btnUpdate.TabIndex = 2;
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
		this.btnLast.TabIndex = 9;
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
		this.btnSave.TabIndex = 0;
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
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(485, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(502, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 10;
		this.UiCtrlGridBar2.TabStop = false;
		this.uiCtrlProductCode1.AllowHold = false;
		this.uiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode1.ApplyLineItemFilter = true;
		this.uiCtrlProductCode1.BarcodeType = "";
		this.uiCtrlProductCode1.batchNo = "";
		this.uiCtrlProductCode1.ClearAfterSelection = true;
		this.uiCtrlProductCode1.CombinitionCode = "";
		this.uiCtrlProductCode1.CombinitionID = 0;
		this.uiCtrlProductCode1.CombinitionName = "";
		this.uiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode1.ConFactor = 1.0;
		this.uiCtrlProductCode1.CostPrice = 0.0;
		this.uiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode1.EditMask = null;
		this.uiCtrlProductCode1.EnableMissedSale = false;
		this.uiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode1.FilterByLineItemCombo = this.cboLineitems;
		this.uiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode1.IsNestedBarcode = false;
		this.uiCtrlProductCode1.IsNewRecord = false;
		this.uiCtrlProductCode1.IsOneLoadLineItem = false;
		this.uiCtrlProductCode1.IsWeightedBarcode = false;
		this.uiCtrlProductCode1.KeepFocus = false;
		this.uiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.LastSelectedLineItem = null;
		this.uiCtrlProductCode1.LineItemID = 0;
		this.uiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode1;
		location = new System.Drawing.Point(95, 13);
		obj.Location = location;
		this.uiCtrlProductCode1.Name = "uiCtrlProductCode1";
		this.uiCtrlProductCode1.NestedBarcodeID = 0L;
		this.uiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode1.NewMode = false;
		this.uiCtrlProductCode1.Price = 0.0;
		this.uiCtrlProductCode1.ProdControl = null;
		this.uiCtrlProductCode1.ProductCode = "";
		this.uiCtrlProductCode1.ProductCombinitionID = 0;
		this.uiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.ProductID = 0;
		this.uiCtrlProductCode1.ProductItemID = 0;
		this.uiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.Remarks = "";
		this.uiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode1;
		size = new System.Drawing.Size(170, 20);
		obj2.Size = size;
		this.uiCtrlProductCode1.SizeCode = "";
		this.uiCtrlProductCode1.SizeID = 0;
		this.uiCtrlProductCode1.SizeName = "";
		this.uiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode1.Stock = 0.0;
		this.uiCtrlProductCode1.SupplierID = "";
		this.uiCtrlProductCode1.TabIndex = 1;
		this.uiCtrlProductCode1.Tag = null;
		this.uiCtrlProductCode1.UsingForSessions = false;
		this.uiCtrlProductCode1.VAT = 0.0;
		this.uiCtrlProductCode1.VatType = "";
		this.uiCtrlProductCode1.VatValue = 0.0;
		this.uiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(496, 11);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdDtlRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(507, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1017, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPurchaseTalkTimeVoucher);
		this.KeyPreview = true;
		this.Name = "frmPurchaseTalkTimeVoucher";
		this.Text = "Purchase Talktime Voucher";
		this.TabPurchaseTalkTimeVoucher.ResumeLayout(false);
		this.TabPgPurchaseTalkTime.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdDtlRecords).EndInit();
		this.gboxProduct.ResumeLayout(false);
		this.gboxProduct.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdDtlRecords", TextCompare: false) == 0)
			{
				grdDtlRecords.FilterMode = FilterMode.Automatic;
				grdDtlRecords.FilterRowInfoText = "Search here....";
				grdDtlRecords.RootTable.Columns[4].Selectable = true;
				grdDtlRecords.RootTable.Columns[4].EditType = EditType.TextBox;
				grdDtlRecords.RootTable.Columns[7].FilterEditType = FilterEditType.NoEdit;
				foreach (GridEXColumn column in grdDtlRecords.RootTable.Columns)
				{
					if (column.Index != 4)
					{
						column.EditType = EditType.NoEdit;
					}
					column.FilterEditType = FilterEditType.TextBox;
				}
				grdDtlRecords.EmptyRows = false;
				grdDtlRecords.RootTable.Columns[0].Visible = false;
				grdDtlRecords.RootTable.Columns[1].Width = 140;
				grdDtlRecords.RootTable.Columns[2].Width = 180;
				grdDtlRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdDtlRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdDtlRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdDtlRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdDtlRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdDtlRecords.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
				grdDtlRecords.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
				grdDtlRecords.RootTable.Columns[7].ButtonText = "Delete";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdDtlRecords", grdDtlRecords);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdAllRecords", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				grdAllRecords.FilterMode = FilterMode.Automatic;
				grdAllRecords.FilterRowInfoText = "Search here....";
				grdAllRecords.EditMode = EditMode.EditOff;
				grdAllRecords.RootTable.AllowEdit = InheritableBoolean.False;
				grdAllRecords.RootTable.Columns[0].FormatString = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[0].Width = 170;
				grdAllRecords.RootTable.Columns[3].Width = 140;
				grdAllRecords.RootTable.Columns[4].Width = 180;
				grdAllRecords.RootTable.Columns[10].Width = 150;
				grdAllRecords.RootTable.Columns[8].Width = 150;
				grdAllRecords.RootTable.Columns[11].Width = 90;
				grdAllRecords.RootTable.Columns[5].Caption = "Reference cGrate ";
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnCancel.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
			DataTable vendorCode = new PurchaseTalkTimeVoucherDAL().GetVendorCode();
			DataRow dataRow = vendorCode.NewRow();
			dataRow["other_code"] = 0;
			dataRow["other_code"] = ModUtlVariables.gstrComboZeroIndexString;
			vendorCode.Rows.InsertAt(dataRow, 0);
			cboVendorCode.DataSource = vendorCode;
			cboVendorCode.DisplayMember = "other_code";
			cboVendorCode.ValueMember = "other_code";
			DataTable oneLoadLineItems = new PurchaseTalkTimeVoucherDAL().GetOneLoadLineItems();
			cboLineitems.DataSource = oneLoadLineItems;
			cboLineitems.DisplayMember = "field_Name";
			cboLineitems.ValueMember = "Line_Item_Id";
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreater(cboLineitems.SelectedValue, 0, TextCompare: false))))
			{
				DataRow dataRow2 = oneLoadLineItems.NewRow();
				dataRow2["Line_Item_Id"] = 0;
				dataRow2["field_Name"] = ModUtlVariables.gstrComboZeroIndexString;
				oneLoadLineItems.Rows.InsertAt(dataRow2, 0);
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

	public void FillModel(List<PurchaseTalktimeVoucher> vouchers, string Condition = "")
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				mobjModelGRN = new SupplierInvoice();
				SupplierInvoice supplierInvoice = mobjModelGRN;
				supplierInvoice.shop_id = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time_GRN_Shop"));
				supplierInvoice.invoice_id = (int)Math.Round(CommonDAL.GetInvoiceID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				supplierInvoice.batch_no = (int)Math.Round(CommonDAL.GetNextBatchNo(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, global::Utility.Utility.EnumTransactionType.Purchase) + 1.0);
				supplierInvoice.invoice_no = "TT" + Conversions.ToString(CommonDAL.GetInvoiceID(supplierInvoice.shop_id));
				supplierInvoice.invoice_date = CBOCollectionDAL.GetServerDateTime();
				supplierInvoice.prev_invoice_date = CBOCollectionDAL.GetServerDateTime().Date;
				supplierInvoice.supplier_id = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time_Supplier"));
				supplierInvoice.payment_mode = global::Utility.Utility.EnumSaleTransactionType.Credit.ToString();
				supplierInvoice.due_date = CBOCollectionDAL.GetServerDateTime().Date;
				supplierInvoice.bill_no = string.Empty;
				supplierInvoice.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
				supplierInvoice.bill_date = CBOCollectionDAL.GetServerDateTime().Date.Date;
				supplierInvoice.IsAssembly = true;
				supplierInvoice.po_id = 0;
				supplierInvoice.sales_tax = 0.0;
				supplierInvoice.GRN_Comment = string.Empty;
				supplierInvoice.User = ModUtlVariables.gObjUserInfo;
				supplierInvoice.transaction_time = CBOCollectionDAL.GetServerDateTime();
				supplierInvoice.LoadingExp = 0.0;
				supplierInvoice.FreightExp = 0.0;
				supplierInvoice.OtherExp = 0.0;
				supplierInvoice.pos_code = ModUtlVariables.gObjUserInfo.POSCode;
				dataTable = (DataTable)grdDtlRecords.DataSource;
				FillGRNDetail(ref mobjModelGRN, dataTable, "New", vouchers);
				supplierInvoice.invoice_amount = Conversions.ToDouble(supplierInvoice.CalculateInvoiceAmount());
				supplierInvoice.total_amount = supplierInvoice.invoice_amount;
				supplierInvoice = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time_Supplier").ToString(), "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select talktime supplier in system configuration.");
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time_GRN_Shop").ToString(), "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select talktime GRN shop in system configuration.");
				result = false;
				return result;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("TalkTimeURL").ToString(), "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please enter talktime URL");
				result = false;
				return result;
			}
			grdDtlRecords.UpdateData();
			DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
			int num = 0;
			foreach (DataRow row in dataTable.Rows)
			{
				if (row.RowState != DataRowState.Deleted)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[4])))
					{
						grdDtlRecords.Row = num;
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyMustGreaterThanZero"));
						result = false;
						return result;
					}
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(row[4])) <= 0.0)
					{
						grdDtlRecords.Row = num;
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQtyMustGreaterThanZero"));
						result = false;
						return result;
					}
					num = checked(num + 1);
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
		try
		{
			LoadGrids();
			ShowData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate())
				{
					ModUtlGlobalFunctions.ShowProgressBar("Processing....", this);
					grdDtlRecords.UpdateData();
					string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("OneLoadUserName");
					string password = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("OneLoadPassword"), "f");
					string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("TalkTimeURL");
					bool flag = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Talk_Time").ToUpper(), "CGRATE", TextCompare: false) == 0, true, false));
					double num = 0.0;
					if (HaveInternetConnection())
					{
						lstVouchers = new List<PurchaseTalktimeVoucher>();
						GridEXRow[] rows = grdDtlRecords.GetRows();
						PurchaseTalktimeVoucher purchaseTalktimeVoucher = default(PurchaseTalktimeVoucher);
						foreach (GridEXRow gridEXRow in rows)
						{
							if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(gridEXRow.Cells[4].Value, 0, TextCompare: false) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[3].Value.ToString(), "", TextCompare: false) == 0 || 1 == 0)
							{
								continue;
							}
							int num2 = 0;
							int num3 = Conversions.ToInteger(gridEXRow.Cells[4].Value);
							int num4 = 1;
							while (true)
							{
								int num5 = num4;
								int num6 = num3;
								if (num5 > num6)
								{
									break;
								}
								purchaseTalktimeVoucher = new PurchaseTalktimeVoucher();
								purchaseTalktimeVoucher = PurchaseVoucer(price: (!flag) ? ((double)Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[5].Value))) : ((double)(Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[5].Value)) * 100)), otherCode: gridEXRow.Cells[3].Value.ToString(), userName: systemConfigurationValue, password: password, TalkTimeURL: systemConfigurationValue2, productItemId: Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[0].Value)));
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(purchaseTalktimeVoucher.Value, "0", TextCompare: false) == 0)
								{
									purchaseTalktimeVoucher.DownloadTime = CBOCollectionDAL.GetServerDateTime();
									purchaseTalktimeVoucher.Active = true;
									purchaseTalktimeVoucher.ProductItemId = Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[0].Value));
									purchaseTalktimeVoucher.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
									purchaseTalktimeVoucher.Pin = global::Utility.Utility.SymmetricEncryption.Encrypt(purchaseTalktimeVoucher.Pin, "f");
									purchaseTalktimeVoucher.downloadQty = 1;
									lstVouchers.Add(purchaseTalktimeVoucher);
								}
								num4++;
							}
						}
						if (lstVouchers.Count <= 0)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Unable to process request \r\n" + purchaseTalktimeVoucher.ResponseMessage);
							ModUtlGlobalFunctions.EndProgressBar(this);
						}
						else
						{
							FillModel(lstVouchers);
							if (new PurchaseTalkTimeVoucherDAL().Add(lstVouchers, mobjModelGRN))
							{
								ReSetControls();
							}
							ModUtlGlobalFunctions.EndProgressBar(this);
						}
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Unable to process request, please check internet connection");
						ModUtlGlobalFunctions.EndProgressBar(this);
					}
				}
			}
			catch (WebException ex)
			{
				ProjectData.SetProjectError(ex);
				WebException ex2 = ex;
				if (lstVouchers.Count > 0)
				{
					FillModel(lstVouchers);
					if (new PurchaseTalkTimeVoucherDAL().Add(lstVouchers, mobjModelGRN))
					{
						ClearGrid(lstVouchers);
					}
				}
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage("Record can not be saved because remote server is not responding. " + ex2.Message);
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				if (lstVouchers.Count > 0)
				{
					FillModel(lstVouchers);
					if (new PurchaseTalkTimeVoucherDAL().Add(lstVouchers, mobjModelGRN))
					{
						ClearGrid(lstVouchers);
					}
				}
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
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

	private void LoadGrids()
	{
		try
		{
			grdDtlRecords.DataSource = null;
			DataTable dataTable = new DataTable();
			int rowCount = grdDtlRecords.RowCount;
			if (rowCount <= 0)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "Product Item Id";
				dataTable.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "Product Code";
				dataTable.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(string);
				dataColumn3.ColumnName = "Product Name";
				dataTable.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(string);
				dataColumn4.ColumnName = "Vendor Code";
				dataTable.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn5.ColumnName = "Qty";
				dataTable.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(double);
				dataColumn6.ColumnName = "Price";
				dataTable.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(double);
				dataColumn7.ColumnName = "Total";
				dataTable.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(string);
				dataColumn8.ColumnName = "Delete";
				dataTable.Columns.Add(dataColumn8);
				grdDtlRecords.DataSource = dataTable;
				grdDtlRecords.RetrieveStructure();
				ApplyGridSettings("grdDtlRecords");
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

	private void ShowData()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" select TT.DownLoadTime [Download Time], Case When TT.Active = 1 Then 'True' else 'False' End as [Active], TT.ProductItemId, P.Product_Code, P.Item_Name [Product Name],PurchaseId as [Purchase ID], SerialNumber as [Reference No.], TT.SendToShopId, ");
			stringBuilder.AppendLine(" S.Shop_Name [Send To Shop], TT.UseAtShopid, S2.Shop_Name [Used At Shop],  Case when TT.ReadyForSale = 1 Then 'True' else 'False' End as [Ready for Sale] FROM tblTalkTimePin TT ");
			stringBuilder.AppendLine(" INNER JOIN tblProductItem PI on TT.ProductItemId = PI.Product_Item_Id  ");
			stringBuilder.AppendLine(" INNER JOIN tblDefProducts P on P.Product_id = PI.Product_Id ");
			stringBuilder.AppendLine(" Left Outer JOIN tblDefShops S on S.Shop_ID = SendToShopId  ");
			stringBuilder.AppendLine(" Left Outer Join tblDefShops S2 on S2.Shop_id = UseAtShopId ");
			stringBuilder.AppendLine(" where DownloadTime > '" + Strings.Format(dtpFrom.Value.Date, "yyyy-MM-dd") + " 00:00:00:000' and DownloadTime < '" + Strings.Format(dtpTo.Value.Date, "yyyy-MM-dd") + " 23:59:59:000' ");
			if (cboVendorCode.SelectedIndex > 0)
			{
				stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" and P.Other_Code = '", cboVendorCode.SelectedValue), "' ")));
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("grdAllRecords");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private PurchaseTalktimeVoucher PurchaseVoucer(string otherCode, double price, string userName, string password, string TalkTimeURL, int productItemId)
	{
		bool flag = true;
		string text = string.Empty;
		string s = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>  <soapenv:Envelope xmlns:soapenv=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">  <soapenv:Header>  <wsse:Security xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\" soapenv:mustUnderstand=\"1\">  <wsse:UsernameToken xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\" wsu:Id=\"UsernameToken-1\">  <wsse:Username>" + userName + "</wsse:Username>  <wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">" + password + "</wsse:Password>  </wsse:UsernameToken>  </wsse:Security>  </soapenv:Header>  <soapenv:Body>  <purchaseVoucher xmlns=\"http://konik.cgrate.com\">  <Voucher xmlns=\"\">  <distributionChannel>NODISTRIBUTION</distributionChannel>  <isFixed>true</isFixed>  <receipient>260900000000</receipient>  <serviceProvider>" + otherCode + "</serviceProvider>  <voucherType>Pin-Topup</voucherType>  <voucherValue>" + Conversions.ToString(price) + "</voucherValue>  </Voucher>  </purchaseVoucher>  </soapenv:Body>  </soapenv:Envelope> ";
		string text2 = "<soapenv:Header>";
		text2 += "<wsse:Security xmlns:wsse=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd\" soapenv:mustUnderstand=\"1\">";
		text2 += "    <wsse:UsernameToken xmlns:wsu=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd\" wsu:Id=\"UsernameToken-1\">";
		text2 = text2 + "       <wsse:Username>" + userName + "</wsse:Username>";
		text2 = text2 + "       <wsse:Password Type=\"http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText\">" + password + "</wsse:Password>";
		text2 += "    </wsse:UsernameToken>";
		text2 += " </wsse:Security>";
		text2 += "</soapenv:Header>";
		Stream stream = default(Stream);
		WebResponse response = default(WebResponse);
		StreamReader streamReader = default(StreamReader);
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			WebRequest webRequest = WebRequest.Create(TalkTimeURL);
			webRequest.Headers.Add("SOAPAction", text2);
			webRequest.ContentType = "text/xml; charset=utf-8";
			webRequest.ContentLength = bytes.Length;
			webRequest.Method = "POST";
			stream = webRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
			stream.Close();
			response = webRequest.GetResponse();
			stream = response.GetResponseStream();
			streamReader = new StreamReader(stream);
			string text3 = streamReader.ReadToEnd();
			object instance = XElement.Parse(text3);
			IEnumerable<XElement> source = (IEnumerable<XElement>)NewLateBinding.LateGet(instance, null, "Descendants", new object[1] { "responseCode" }, null, null, null);
			PurchaseTalktimeVoucher purchaseTalktimeVoucher = new PurchaseTalktimeVoucher();
			PurchaseTalktimeVoucher purchaseTalktimeVoucher2 = new PurchaseTalktimeVoucher();
			IEnumerable<XElement> enumerable = (IEnumerable<XElement>)NewLateBinding.LateGet(instance, null, "Descendants", new object[0], null, null, null);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Candela.My.InternalXmlHelper.get_Value(source), "0", TextCompare: false) == 0)
			{
				text += "value = 0";
				foreach (XElement item in enumerable)
				{
					if (item.Name == "purchaseId")
					{
						purchaseTalktimeVoucher.PurchaseId = item.Value;
					}
					else if (item.Name == "voucherPinNumber")
					{
						purchaseTalktimeVoucher.Pin = item.Value;
					}
					else if (item.Name == "voucherSerialNumber")
					{
						purchaseTalktimeVoucher.SerialNumber = item.Value;
					}
					else if (item.Name == "responseMessage")
					{
						purchaseTalktimeVoucher.ResponseMessage = item.Value;
					}
				}
				text = "value = 0 and temp pins not saved";
				purchaseTalktimeVoucher.Value = Candela.My.InternalXmlHelper.get_Value(source);
				purchaseTalktimeVoucher2 = purchaseTalktimeVoucher;
				purchaseTalktimeVoucher2.ProductItemId = productItemId;
				purchaseTalktimeVoucher2.DownloadTime = CBOCollectionDAL.GetServerDateTime();
				new PurchaseTalkTimeVoucherDAL().AddTempPins(purchaseTalktimeVoucher2);
				text = "value = 0 and temp pins saved.";
				stream.Close();
				streamReader.Close();
				response.Close();
				return purchaseTalktimeVoucher;
			}
			text = "value <> 1";
			foreach (XElement item2 in enumerable)
			{
				if (item2.Name == "purchaseId")
				{
					purchaseTalktimeVoucher.PurchaseId = item2.Value;
				}
				else if (item2.Name == "voucherPinNumber")
				{
					purchaseTalktimeVoucher.Pin = item2.Value;
				}
				else if (item2.Name == "voucherSerialNumber")
				{
					purchaseTalktimeVoucher.SerialNumber = item2.Value;
				}
				else if (item2.Name == "responseMessage")
				{
					purchaseTalktimeVoucher.ResponseMessage = item2.Value;
				}
			}
			text = "value <> 1 and temp pins not saved.";
			purchaseTalktimeVoucher.Value = Candela.My.InternalXmlHelper.get_Value(source);
			purchaseTalktimeVoucher2 = purchaseTalktimeVoucher;
			purchaseTalktimeVoucher2.ProductItemId = productItemId;
			purchaseTalktimeVoucher2.DownloadTime = CBOCollectionDAL.GetServerDateTime();
			new PurchaseTalkTimeVoucherDAL().AddTempPins(purchaseTalktimeVoucher2);
			text = "value <> 1 and temp pins saved.";
			stream.Close();
			streamReader.Close();
			response.Close();
			throw new Exception("Exception Occured: " + purchaseTalktimeVoucher2.ResponseMessage + " ");
		}
		catch (WebException ex)
		{
			ProjectData.SetProjectError(ex);
			WebException ex2 = ex;
			stream.Close();
			throw new WebException(ex2.Message + "\r\n\r\n" + text);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			stream.Close();
			streamReader.Close();
			response.Close();
			throw new Exception(ex4.Message + "\r\n\r\n" + text);
		}
	}

	public bool HaveInternetConnection()
	{
		bool result;
		try
		{
			result = MyProject.Computer.Network.Ping("www.google.com");
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public void FillGRNDetail(ref SupplierInvoice mObjModel, DataTable dtSet, string RowState, List<PurchaseTalktimeVoucher> vouchers)
	{
		checked
		{
			try
			{
				SupplierInvoice supplierInvoice = mObjModel;
				int num = dtSet.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					supplierInvoice.ProInv = new ProductionInventory();
					supplierInvoice.ProInv.transaction_date = CBOCollectionDAL.GetServerDateTime().Date;
					supplierInvoice.ProInv.shop_id = mObjModel.shop_id;
					supplierInvoice.ProInv.Product_Item_ID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(dtSet.Rows[num2][0]));
					int num5 = 0;
					foreach (PurchaseTalktimeVoucher voucher in vouchers)
					{
						if (voucher.ProductItemId == supplierInvoice.ProInv.Product_Item_ID)
						{
							num5++;
						}
					}
					supplierInvoice.ProInv.transfer_quantity = num5;
					supplierInvoice.ProInv.comments = string.Empty;
					supplierInvoice.ProInv.Batch_No = supplierInvoice.batch_no;
					supplierInvoice.ProInv.batch_type = global::Utility.Utility.EnumTransactionType.Purchase.ToString();
					string commandText = "SELECT     Avg_Cost_Price  FROM         tblProductItem WHERE     (Product_Item_ID = " + Conversions.ToString(supplierInvoice.ProInv.Product_Item_ID) + ")  ";
					double value = Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					supplierInvoice.ProInv.Gross_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.Product_Unit_Price = Math.Round(value, global::Utility.Utility.gintAmountRound);
					supplierInvoice.ProInv.product_ref_no = string.Empty;
					supplierInvoice.ProInv.Product_distcount = 0.0;
					supplierInvoice.ProInv.Product_Sampling = 0.0;
					supplierInvoice.ProInv.Product_scheme = 0.0;
					supplierInvoice.ProInv.product_batch_no = "";
					supplierInvoice.ProInv.Purchase_qty = supplierInvoice.ProInv.transfer_quantity;
					supplierInvoice.ProInv.Purchase_Unit = string.Empty;
					supplierInvoice.ProInv.Purchase_factor = 1.0;
					supplierInvoice.ProInv.Sale_Tax = 0.0;
					supplierInvoice.ProInv.Product_Discount_amount = 0.0;
					supplierInvoice.ProInv.Sale_Tax_Amount = 0.0;
					supplierInvoice.ProInv.Tax_At_Retail_Price = 0.0;
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()], "[Product Item ID] = " + Conversions.ToString(supplierInvoice.ProInv.Product_Item_ID));
					if (filterDataFromDataTable.Count > 0)
					{
						ProductionInventory proInv = supplierInvoice.ProInv;
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2]
						{
							RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"])), 0, RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Price"]))),
							global::Utility.Utility.gintAmountRound
						};
						bool[] array2 = new bool[2] { false, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle, "Round", array, null, null, array2);
						if (array2[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						proInv.price = Conversions.ToDouble(value2);
					}
					supplierInvoice.ProInv.N_Rate = supplierInvoice.ProInv.price;
					supplierInvoice.ProInv.pro_Weight = 0;
					supplierInvoice.ProInv.RowState = RowState;
					if (supplierInvoice.ProInv.transfer_quantity > 0.0)
					{
						supplierInvoice.lstProInventory.Add(supplierInvoice.ProInv);
					}
					num2++;
				}
				supplierInvoice = null;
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

	private void uiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		checked
		{
			try
			{
				string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select Product_ID from tblDefProducts where line_item_id = ", cboLineitems.SelectedValue), " and Product_id = "), uiCtrlProductCode1.ProductID), " "));
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Selected product does not belong to talktime line item.");
					return;
				}
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				int num = dataTable.Rows.Count;
				DataRow dataRow2 = dataTable.NewRow();
				double qty = uiCtrlProductCode1.Qty;
				if (num > 0)
				{
					int num2 = num - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3][0], uiCtrlProductCode1.ProductItemID, TextCompare: false))
						{
							grdDtlRecords.Row = num3;
							num = num3;
							break;
						}
						num3++;
					}
				}
				if (num == dataTable.Rows.Count)
				{
					dataRow2[0] = uiCtrlProductCode1.ProductItemID;
					dataRow2[1] = uiCtrlProductCode1.ProductCode;
					dataRow2[2] = uiCtrlProductCode1.ProductName;
					dataRow2[3] = uiCtrlProductCode1.OtherCode;
					dataRow2[4] = qty;
					dataRow2[5] = uiCtrlProductCode1.Price;
					dataRow2[6] = qty * uiCtrlProductCode1.Price;
					dataRow2[7] = "Delete";
					dataTable.Rows.InsertAt(dataRow2, num);
				}
				else
				{
					int num6 = dataTable.Rows.Count - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						if (num7 == num)
						{
							qty = Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(4))) + qty;
							grdDtlRecords.SetValue(4, qty);
							grdDtlRecords.SetValue(6, Convert.ToDouble(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(5))) * qty);
							grdDtlRecords.UpdateData();
							break;
						}
						num7++;
					}
				}
				ApplyGridSettings("grdDtlRecords");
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

	private void frmPurchaseTalkTimeVoucher_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmPurchaseTalkTimeVoucher_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			FillCombos();
			LoadGrids();
			ShowData();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void FillModel1(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel1
		this.FillModel1(Condition);
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode1.AllowHold = chkHoldProduct.Checked;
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
			ShowData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDtlRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 4)
			{
				double num = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(4))), 0, RuntimeHelpers.GetObjectValue(grdDtlRecords.GetValue(4))));
				grdDtlRecords.SetValue(6, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(num, grdDtlRecords.GetValue(5)));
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

	private void grdDtlRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdDtlRecords.AllowDelete = InheritableBoolean.True;
			if (grdDtlRecords.RecordCount == 1)
			{
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				dataTable.Rows.Clear();
				grdDtlRecords.DataSource = dataTable;
			}
			else
			{
				grdDtlRecords.Delete();
				grdDtlRecords.Update();
				grdDtlRecords.Refetch();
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

	private void ClearGrid(List<PurchaseTalktimeVoucher> objVoucher)
	{
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)grdDtlRecords.DataSource;
				int num = 0;
				int num2 = 0;
				int num3 = dataTable.Rows.Count - 1;
				while (true)
				{
					int num4 = num3;
					int num5 = 0;
					if (num4 < num5)
					{
						break;
					}
					foreach (PurchaseTalktimeVoucher item in objVoucher)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[num3]["Product Item ID"], item.ProductItemId, TextCompare: false))
						{
							num2 += item.downloadQty;
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(num2, dataTable.Rows[num3]["Qty"], TextCompare: false))
					{
						dataTable.Rows.Remove(dataTable.Rows[num3]);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(num2, dataTable.Rows[num3]["Qty"], TextCompare: false))
					{
						dataTable.Rows[num3]["Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataTable.Rows[num3]["Qty"], num2);
					}
					num2 = 0;
					num3 += -1;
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
}
