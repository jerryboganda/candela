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
public class frmRptStockMasterReportForMultiStore : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopID,
		ShopCode,
		Shop,
		NetSales,
		Inventory
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpEnd")]
	private DateTimePicker _dtpEnd;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("cmbColors")]
	private ComboBox _cmbColors;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("dtpYear")]
	private DateTimePicker _dtpYear;

	[AccessedThroughProperty("btnFill")]
	private Button _btnFill;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	private NameValueCollection mobjControlList;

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

	internal virtual DateTimePicker dtpEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEnd = value;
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

	internal virtual ComboBox cmbColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbColors = value;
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

	internal virtual DateTimePicker dtpYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpYear = value;
		}
	}

	internal virtual Button btnFill
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFill_Click;
			if (_btnFill != null)
			{
				_btnFill.Click -= value2;
			}
			_btnFill = value;
			if (_btnFill != null)
			{
				_btnFill.Click += value2;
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

	[DebuggerNonUserCode]
	public frmRptStockMasterReportForMultiStore()
	{
		base.Resize += frmShopSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cmbColors = new System.Windows.Forms.ComboBox();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.dtpYear = new System.Windows.Forms.DateTimePicker();
		this.btnFill = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(3, 1);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(381, 24);
		label2.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "D-29 Stock Master Report for Multi Store";
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpEnd);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(135, 26);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(251, 41);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(117, 14);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEnd;
		location = new System.Drawing.Point(136, 14);
		dateTimePicker.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEnd;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker2.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(6, 14);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 0;
		this.GroupBox2.Controls.Add(this.cmbColors);
		this.GroupBox2.Controls.Add(this.UiCtrlProductCode1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(392, 26);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(437, 41);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 3;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Select Prodcut / Combinition";
		this.cmbColors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbColors.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbColors;
		location = new System.Drawing.Point(242, 14);
		comboBox.Location = location;
		this.cmbColors.Name = "cmbColors";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbColors;
		size = new System.Drawing.Size(189, 21);
		comboBox2.Size = size;
		this.cmbColors.TabIndex = 4;
		this.cmbColors.Tag = "IsRequired";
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
		this.UiCtrlProductCode1.ConFactor = 0.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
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
		location = new System.Drawing.Point(6, 15);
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
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(230, 20);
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
		this.GroupBox3.Controls.Add(this.dtpYear);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(7, 24);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(120, 41);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Year Sale Start date";
		this.dtpYear.CustomFormat = "dd/MMM/yyyy";
		this.dtpYear.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpYear;
		location = new System.Drawing.Point(6, 14);
		dateTimePicker5.Location = location;
		this.dtpYear.Name = "dtpYear";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpYear;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker6.Size = size;
		this.dtpYear.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnFill;
		location = new System.Drawing.Point(845, 33);
		button.Location = location;
		this.btnFill.Name = "btnFill";
		System.Windows.Forms.Button button2 = this.btnFill;
		size = new System.Drawing.Size(171, 32);
		button2.Size = size;
		this.btnFill.TabIndex = 4;
		this.btnFill.Text = "Generate Report>>>>>";
		this.btnFill.UseVisualStyleBackColor = true;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		this.Panel2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(7, 73);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(1013, 483);
		panel2.Size = size;
		this.Panel2.TabIndex = 6;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(7, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(997, 30);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupTotals = Janus.Windows.GridEX.GroupTotals.Always;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 34);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(998, 441);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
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
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel5 = this.Panel3;
		size = new System.Drawing.Size(1019, 50);
		panel5.Size = size;
		this.Panel3.TabIndex = 27;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(958, 0);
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
		location = new System.Drawing.Point(2, 0);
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
		location = new System.Drawing.Point(56, 0);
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
		location = new System.Drawing.Point(110, 0);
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
		location = new System.Drawing.Point(164, 0);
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
		this.Panel1.Controls.Add(this.Panel2);
		this.Panel1.Controls.Add(this.btnFill);
		this.Panel1.Controls.Add(this.GroupBox3);
		this.Panel1.Controls.Add(this.GroupBox2);
		this.Panel1.Controls.Add(this.GroupBox1);
		this.Panel1.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel6 = this.Panel1;
		location = new System.Drawing.Point(0, 1);
		panel6.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel7 = this.Panel1;
		size = new System.Drawing.Size(1020, 552);
		panel7.Size = size;
		this.Panel1.TabIndex = 28;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel3);
		this.KeyPreview = true;
		this.Name = "frmRptStockMasterReportForMultiStore";
		this.Text = "D-29 Stock Master Report for Multi Store";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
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
			string strSql = "SELECT distinct '(' + tblDefCombinitions.field_code + ') ' +  tblDefCombinitions.field_name as ColorName , tblDefCombinitions.combinition_id FROM         tblProductItem INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE tblProductItem.Product_ID = " + Conversions.ToString(UiCtrlProductCode1.ProductID) + " order by colorname";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[1] = 0;
			dataTable.Rows.InsertAt(dataRow, 0);
			cmbColors.DisplayMember = "ColorName";
			cmbColors.ValueMember = "combinition_id";
			cmbColors.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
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
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.EmptyRows = false;
				grdAllRecords.RootTable.Columns[3].Caption = "Sale";
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].Caption = "Shop";
				grdAllRecords.RootTable.Columns[4].Caption = "Total Stock";
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].CellStyle.BackColor = Color.Pink;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = Color.Aqua;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].CellStyle.BackColor = Color.Pink;
				int num = Enum.GetNames(typeof(EnumGrid)).Length;
				int num2 = grdAllRecords.RootTable.Columns.Count - 2;
				int num3 = num;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num3].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[num3].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					num3++;
				}
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.GroupByBoxVisible = false;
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
		btnFirst.Enabled = false;
		btnNext.Enabled = false;
		btnPrevious.Enabled = false;
		btnLast.Enabled = false;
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
			dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
			if (DateTime.Compare(dtpFrom.Value.Date, dtpEnd.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFrom.Focus();
				return false;
			}
			if (DateTime.Compare(dtpYear.Value, dtpEnd.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Year sale date should be less than to date");
				dtpYear.Focus();
				return false;
			}
			if (UiCtrlProductCode1.ProductID == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectProductCode"));
				UiCtrlProductCode1.txtProductCode.Focus();
				return false;
			}
			if (cmbColors.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectProCombination"));
				cmbColors.Focus();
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
				string text = "Where 1=1";
				text = text + " and tblProductItem.Product_ID = " + Conversions.ToString(UiCtrlProductCode1.ProductID);
				if (cmbColors.SelectedIndex > 0)
				{
					text = Conversions.ToString(Operators.ConcatenateObject(text + " and tblProductItem.Combinition_ID = ", cmbColors.SelectedValue));
				}
				else
				{
					uiListControl uiListControl2 = new uiListControl();
					uiListControl2.ListItem.ValueMember = cmbColors.ValueMember;
					uiListControl2.ListItem.DisplayMember = cmbColors.DisplayMember;
					DataTable dataTable = ((DataTable)cmbColors.DataSource).Copy();
					dataTable.Rows.RemoveAt(0);
					uiListControl2.ListItem.DataSource = dataTable;
					uiListControl2.SelectAll();
					text = text + " and tblProductItem.Combinition_ID in (" + uiListControl2.SelectedIDs + ")";
				}
				if (!IsValidate())
				{
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				string strSql = "SELECT distinct    PI.Product_Item_ID  FROM   dbo.tblProductItem PI INNER JOIN   dbo.tblDefProducts ON PI.Product_ID = tblDefProducts.product_id  INNER JOIN dbo.tblDefProductPrice ON PI.Product_Item_ID = dbo.tblDefProductPrice.product_item_id  " + text.Replace("tblProductItem", "PI") + " AND tblDefProductPrice.end_date Is Null";
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable2 = new DALReports().GetDataTable(strSql);
				int num = dataTable2.Rows.Count - 1;
				int num2 = 0;
				string text2 = default(string);
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					text2 = Conversions.ToString(Operators.ConcatenateObject(text2 + ",", dataTable2.Rows[num2]["Product_Item_id"]));
					num2++;
				}
				if (Strings.Len(text2) > 0)
				{
					text2 = Strings.Mid(text2, 2, Strings.Len(text2));
				}
				uiListControl uiListControl3 = new uiListControl();
				uiListControl3.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
				uiListControl3.ConfigureControl();
				uiListControl3.SelectAll();
				strSql = "Exec SP_Get_ItemClosingBalance_MultipleShops '" + Strings.Format(dtpEnd.Value, "yyyy-MM-dd 23:59:59") + "', '" + uiListControl3.SelectedIDs + "'," + Conversions.ToString(uiListControl3.ListItem.SelectedItems.Count) + ", 'All'";
				DataTable dataTable3 = new DALReports().GetDataTable(strSql);
				dataTable3.TableName = "objInv";
				DataColumn[] columns = new DataColumn[2]
				{
					dataTable3.Columns["Product_Item_ID"],
					dataTable3.Columns["ShopID"]
				};
				dataTable3.Constraints.Add("PK", columns, primaryKey: true);
				DataView defaultView = dataTable3.DefaultView;
				Application.DoEvents();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[Product_Item_ID] in (" + text2 + ")");
				DataTable dataTable4 = new DataTable();
				dataTable4 = filterDataFromDataTable.ToTable();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable5 = CreateShopsANDSizes(uiListControl3);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				strSql = "select shopid, shop, sum(sales) as Sales, sum(salereturns) as SalesReturns from  (SELECT     dbo.tblSales.shop_id AS ShopID, '(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,    dbo.tblSalesLineItems.Product_Item_ID, NULL AS sales, SUM(dbo.tblSalesLineItems.qty) * - 1 AS SaleReturns  FROM         dbo.tblProductItem INNER JOIN dbo.tblDefProductPrice ON   dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND   dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id  " + text.Replace("PI", "tblProductItem") + " and (tblSales.sale_date BETWEEN '" + Strings.Format(dtpFrom.Value.Date, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(dtpEnd.Value.Date, "yyyy-MM-dd") + " 23:59:59') AND (tblSalesLineItems.is_return_item <> 0) AND tblDefProductPrice.end_date Is Null GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name ";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				strSql += "Union ";
				strSql = strSql + "  SELECT     tblSales.shop_id AS ShopID,'(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,  tblSalesLineItems.Product_Item_ID, SUM(tblSalesLineItems.qty) AS Sales, null as saleReturns  FROM         dbo.tblProductItem INNER JOIN   dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN  dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id   " + text.Replace("PI", "tblProductItem") + "   and  (tblSales.sale_date BETWEEN '" + Strings.Format(dtpFrom.Value.Date, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpEnd.Value.Date, "yyyy-MM-dd") + " 23:59:59') AND                      (tblSalesLineItems.is_return_item = 0) AND tblDefProductPrice.end_date Is Null GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name   ) a group by shopid, shop";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable6 = new DALReports().GetDataTable(strSql);
				if (dataTable6.Rows.Count > 0)
				{
					UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable6.Columns["ShopID"], isPrimaryKey: true);
					dataTable6.Constraints.Add(constraint);
				}
				strSql = "select shopid, shop, sum(sales) as Sales, sum(salereturns) as SalesReturns from  (SELECT     dbo.tblSales.shop_id AS ShopID, '(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,    dbo.tblSalesLineItems.Product_Item_ID, NULL AS sales, SUM(dbo.tblSalesLineItems.qty) * - 1 AS SaleReturns  FROM         dbo.tblProductItem INNER JOIN dbo.tblDefProductPrice ON   dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN   dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND   dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id   " + text.Replace("PI", "tblProductItem") + " and (tblSales.sale_date BETWEEN '" + Strings.Format(dtpYear.Value.Date, "yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(dtpEnd.Value.Date, "yyyy-MM-dd") + " 23:59:59') AND (tblSalesLineItems.is_return_item <> 0) AND tblDefProductPrice.end_date Is Null  GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name ";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				strSql += "Union ";
				strSql = strSql + "  SELECT     tblSales.shop_id AS ShopID,'(' + dbo.tblDefShops.shop_code + ')   ' + dbo.tblDefShops.shop_name AS Shop,  tblSalesLineItems.Product_Item_ID, SUM(tblSalesLineItems.qty) AS Sales, null as saleReturns   FROM         dbo.tblProductItem INNER JOIN   dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id INNER JOIN  dbo.tblSales INNER JOIN  dbo.tblSalesLineItems ON dbo.tblSales.sale_id = dbo.tblSalesLineItems.sale_id AND dbo.tblSales.shop_id = dbo.tblSalesLineItems.shop_id ON   dbo.tblProductItem.Product_Item_ID = dbo.tblSalesLineItems.Product_Item_ID INNER JOIN  dbo.tblDefShops ON dbo.tblSales.shop_id = dbo.tblDefShops.shop_id   " + text.Replace("PI", "tblProductItem") + "   and   (tblSales.sale_date BETWEEN '" + Strings.Format(dtpYear.Value.Date, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpEnd.Value.Date, "yyyy-MM-dd") + " 23:59:59') AND                      (tblSalesLineItems.is_return_item = 0) AND tblDefProductPrice.end_date Is Null  GROUP BY dbo.tblSales.shop_id, dbo.tblSalesLineItems.Product_Item_ID, dbo.tblDefShops.shop_code, dbo.tblDefShops.shop_name   ) a group by shopid, shop";
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable7 = new DALReports().GetDataTable(strSql);
				if (dataTable7.Rows.Count > 0)
				{
					UniqueConstraint constraint2 = new UniqueConstraint("ShopID", dataTable7.Columns["ShopID"], isPrimaryKey: true);
					dataTable7.Constraints.Add(constraint2);
				}
				DataColumn column = new DataColumn("NetSales", typeof(double));
				dataTable5.Columns.Add(column);
				DataColumn column2 = new DataColumn("Stock", typeof(double));
				dataTable5.Columns.Add(column2);
				string strSql2 = "SELECT distinct tblDefSizes.field_code as SizeCode ,  tblDefSizes.field_name as SizeName FROM         tblProductItem INNER JOIN tblDefSizes ON tblProductItem.Size_id = tblDefSizes.Size_id  WHERE tblProductItem.Product_ID = " + Conversions.ToString(UiCtrlProductCode1.ProductID) + " order by SizeName";
				DataTable dataTable8 = new DALReports().GetDataTable(strSql2);
				foreach (DataRow row in dataTable8.Rows)
				{
					DataColumn column3 = new DataColumn(Conversions.ToString(row["SizeCode"]), typeof(double));
					dataTable5.Columns.Add(column3);
				}
				DataColumn column4 = new DataColumn("Year to date sale", typeof(double));
				dataTable5.Columns.Add(column4);
				int num5 = dataTable5.Rows.Count - 1;
				int num6 = 0;
				object[] array5;
				bool[] array6;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					Application.DoEvents();
					if (dataTable6.Rows.Count > 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable6.Rows[0]["ShopID"])))
					{
						DataRow dataRow2 = dataTable6.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable5.Rows[num6]["ShopID"]));
						if (dataRow2 != null)
						{
							Application.DoEvents();
							if (dataRow2["Sales"] == DBNull.Value)
							{
								dataTable5.Rows[num6]["NetSales"] = 0;
							}
							else
							{
								dataTable5.Rows[num6]["NetSales"] = RuntimeHelpers.GetObjectValue(dataRow2["Sales"]);
							}
							if (dataRow2["SalesReturns"] != DBNull.Value)
							{
								dataTable5.Rows[num6]["NetSales"] = Operators.SubtractObject(dataTable5.Rows[num6]["NetSales"], dataRow2["SalesReturns"]);
							}
						}
					}
					if (dataTable7.Rows.Count > 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable7.Rows[0]["ShopID"])))
					{
						DataRow dataRow3 = dataTable7.Rows.Find(RuntimeHelpers.GetObjectValue(dataTable5.Rows[num6]["ShopID"]));
						if (dataRow3 != null)
						{
							Application.DoEvents();
							if (dataRow3["Sales"] == DBNull.Value)
							{
								dataTable5.Rows[num6]["Year to date sale"] = 0;
							}
							else
							{
								dataTable5.Rows[num6]["Year to date sale"] = RuntimeHelpers.GetObjectValue(dataRow3["Sales"]);
							}
							if (dataRow3["SalesReturns"] != DBNull.Value)
							{
								dataTable5.Rows[num6]["Year to date sale"] = Operators.SubtractObject(dataTable5.Rows[num6]["Year to date sale"], dataRow3["SalesReturns"]);
							}
						}
					}
					Application.DoEvents();
					double num8 = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable4.Compute("Sum( " + dataTable4.Columns["ClosingQty"].ToString() + ")", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ShopID=", dataTable5.Rows[num6]["ShopID"]), ""))))), 0, RuntimeHelpers.GetObjectValue(dataTable4.Compute("Sum( " + dataTable4.Columns["ClosingQty"].ToString() + ")", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("ShopID=", dataTable5.Rows[num6]["ShopID"]), ""))))));
					dataTable5.Rows[num6]["Stock"] = num8;
					DataView defaultView2 = dataTable4.DefaultView;
					defaultView2.RowFilter = "";
					defaultView2.RowFilter = Conversions.ToString(Operators.ConcatenateObject("ShopID = ", dataTable5.Rows[num6]["ShopID"]));
					if (defaultView2.Count > 0)
					{
						foreach (DataRowView item in defaultView2)
						{
							DataRow instance = dataTable5.Rows[num6];
							object[] array = new object[2];
							object[] array2 = array;
							DataColumnCollection columns2 = dataTable5.Columns;
							object[] array3 = new object[1];
							object[] array4 = array3;
							DataRowView dataRowView2 = item;
							string property = "Size";
							array4[0] = RuntimeHelpers.GetObjectValue(dataRowView2[property]);
							array5 = array3;
							object[] arguments = array5;
							array6 = new bool[1] { true };
							object obj = NewLateBinding.LateGet(columns2, null, "IndexOf", arguments, null, null, array6);
							if (array6[0])
							{
								dataRowView2[property] = RuntimeHelpers.GetObjectValue(array5[0]);
							}
							array2[0] = RuntimeHelpers.GetObjectValue(obj);
							array[1] = RuntimeHelpers.GetObjectValue(item["ClosingQTy"]);
							NewLateBinding.LateSet(instance, null, "Item", array, null, null);
						}
					}
					num6++;
				}
				dataTable5.Columns.Add(new DataColumn("Sale to stock %", typeof(double), "NetSales / Stock * 100"));
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = dataTable5;
				grdAllRecords.RetrieveStructure();
				Cursor = Cursors.Default;
				ApplyGridSettings();
				TextBox txtGridTitle = UiCtrlGridBar1.txtGridTitle;
				string left = string.Concat(string.Concat(string.Concat("Stock master report for multi stores of product: " + UiCtrlProductCode1.ProductCode, " and color: "), cmbColors.Text), " from ");
				object instance2 = dtpFrom.Value;
				object[] array7 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array8 = new bool[1] { true };
				object right = NewLateBinding.LateGet(instance2, null, "ToString", array7, null, null, array8);
				if (array8[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array7[0]);
				}
				object left2 = Operators.ConcatenateObject(Operators.ConcatenateObject(left, right), " and ");
				object instance3 = dtpEnd.Value;
				array5 = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				object[] arguments2 = array5;
				array6 = new bool[1] { true };
				object right2 = NewLateBinding.LateGet(instance3, null, "ToString", arguments2, null, null, array6);
				if (array6[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array5[0]);
				}
				txtGridTitle.Text = Conversions.ToString(Operators.ConcatenateObject(left2, right2));
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private DataTable CreateShopsANDSizes(uiListControl list)
	{
		DataTable dataTable = new DataTable();
		if (dataTable.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("ShopID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("ShopCode", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("ShopName", typeof(string));
			dataTable.Columns.Add(column3);
		}
		UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		foreach (object selectedItem in list.ListItem.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			DataRow dataRow = dataTable.NewRow();
			DataRowView dataRowView = (DataRowView)objectValue;
			dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
			dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
			dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView[0]);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			DateTime serverDateTime = CBOCollectionDAL.GetServerDateTime();
			if (serverDateTime.Month > 6)
			{
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpYear))
				{
					DateTimePicker dateTimePicker = dtpYear;
					DateTime value = new DateTime(serverDateTime.Year, 7, 1);
					dateTimePicker.Value = value;
				}
			}
			else if (serverDateTime.Month <= 6 && !ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpYear))
			{
				DateTimePicker dateTimePicker2 = dtpYear;
				DateTime value2 = new DateTime(serverDateTime.AddYears(-1).Year, 7, 1);
				dateTimePicker2.Value = value2;
			}
			dtpEnd.Value = serverDateTime;
			dtpFrom.Value = serverDateTime;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			GetAllRecords();
			FillCombos();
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnFill_Click(object sender, EventArgs e)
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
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
}
