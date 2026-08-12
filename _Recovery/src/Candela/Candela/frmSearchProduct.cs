using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Candela.HOWebService;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSearchProduct : Form, IGeneral
{
	public enum EnumGridSearchProducts
	{
		ShopName,
		Phone1,
		ProductCode,
		ProductName,
		Size,
		Colour,
		Quantity
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("btnConnect")]
	private Button _btnConnect;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("lblConnStatus")]
	private Label _lblConnStatus;

	[AccessedThroughProperty("txtTimer")]
	private TextBox _txtTimer;

	[AccessedThroughProperty("grpBoxGrid")]
	private GroupBox _grpBoxGrid;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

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

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblServerName")]
	private Label _lblServerName;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("timInterval")]
	private Timer _timInterval;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnSearchNow")]
	private Button _btnSearchNow;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("optProductWise")]
	private RadioButton _optProductWise;

	[AccessedThroughProperty("optSKUWise")]
	private RadioButton _optSKUWise;

	private NameValueCollection mobjControlList;

	private SearchProduct mobjModel;

	private int intPkId;

	private DateTime startTime;

	private Stopwatch stopWatch;

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
		}
	}

	internal virtual Button btnConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConnect_Click;
			if (_btnConnect != null)
			{
				_btnConnect.Click -= value2;
			}
			_btnConnect = value;
			if (_btnConnect != null)
			{
				_btnConnect.Click += value2;
			}
		}
	}

	internal virtual TextBox txtServerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServerName = value;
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
			uiCtrlProductCode.KeyDownEventHandler obj = UiCtrlProductCode1_KeyDown;
			uiCtrlProductCode.Product obj2 = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.KeyDown -= obj;
				_UiCtrlProductCode1.GetProduct -= obj2;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.KeyDown += obj;
				_UiCtrlProductCode1.GetProduct += obj2;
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

	internal virtual Label lblConnStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblConnStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblConnStatus = value;
		}
	}

	internal virtual TextBox txtTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTimer = value;
		}
	}

	internal virtual GroupBox grpBoxGrid
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxGrid;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxGrid = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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

	internal virtual Label lblServerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblServerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblServerName = value;
		}
	}

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual Timer timInterval
	{
		[DebuggerNonUserCode]
		get
		{
			return _timInterval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = timInterval_Tick;
			if (_timInterval != null)
			{
				_timInterval.Tick -= value2;
			}
			_timInterval = value;
			if (_timInterval != null)
			{
				_timInterval.Tick += value2;
			}
		}
	}

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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

	internal virtual Button btnSearchNow
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearchNow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearchNow_Click;
			if (_btnSearchNow != null)
			{
				_btnSearchNow.Click -= value2;
			}
			_btnSearchNow = value;
			if (_btnSearchNow != null)
			{
				_btnSearchNow.Click += value2;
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

	internal virtual RadioButton optProductWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optProductWise = value;
		}
	}

	internal virtual RadioButton optSKUWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSKUWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSKUWise_CheckedChanged;
			if (_optSKUWise != null)
			{
				_optSKUWise.CheckedChanged -= value2;
			}
			_optSKUWise = value;
			if (_optSKUWise != null)
			{
				_optSKUWise.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmSearchProduct()
	{
		base.Activated += frmSearchProduct_Activated;
		base.FormClosing += frmSearchProduct_FormClosing;
		base.KeyDown += frmSearchProduct_KeyDown;
		base.Load += frmSearchProduct_Load;
		base.Resize += frmSearchProduct_Resize;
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
		this.components = new System.ComponentModel.Container();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optProductWise = new System.Windows.Forms.RadioButton();
		this.optSKUWise = new System.Windows.Forms.RadioButton();
		this.btnSearchNow = new System.Windows.Forms.Button();
		this.txtTimer = new System.Windows.Forms.TextBox();
		this.lblConnStatus = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblProduct = new System.Windows.Forms.Label();
		this.btnConnect = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.lblServerName = new System.Windows.Forms.Label();
		this.grpBoxGrid = new System.Windows.Forms.GroupBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.timInterval = new System.Windows.Forms.Timer(this.components);
		this.lblTitle = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpBoxGrid.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.grpBoxSearchCriteria.Controls.Add(this.GroupBox1);
		this.grpBoxSearchCriteria.Controls.Add(this.btnSearchNow);
		this.grpBoxSearchCriteria.Controls.Add(this.txtTimer);
		this.grpBoxSearchCriteria.Controls.Add(this.lblConnStatus);
		this.grpBoxSearchCriteria.Controls.Add(this.UiCtrlProductCode1);
		this.grpBoxSearchCriteria.Controls.Add(this.lblProduct);
		this.grpBoxSearchCriteria.Controls.Add(this.btnConnect);
		this.grpBoxSearchCriteria.Controls.Add(this.txtServerName);
		this.grpBoxSearchCriteria.Controls.Add(this.lblServerName);
		System.Windows.Forms.GroupBox groupBox = this.grpBoxSearchCriteria;
		System.Drawing.Point location = new System.Drawing.Point(12, 49);
		groupBox.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox2 = this.grpBoxSearchCriteria;
		System.Drawing.Size size = new System.Drawing.Size(1004, 78);
		groupBox2.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 0;
		this.grpBoxSearchCriteria.TabStop = false;
		this.GroupBox1.Controls.Add(this.optProductWise);
		this.GroupBox1.Controls.Add(this.optSKUWise);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(348, 8);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(208, 29);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 11;
		this.GroupBox1.TabStop = false;
		this.optProductWise.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optProductWise;
		location = new System.Drawing.Point(105, 7);
		radioButton.Location = location;
		this.optProductWise.Name = "optProductWise";
		System.Windows.Forms.RadioButton radioButton2 = this.optProductWise;
		size = new System.Drawing.Size(89, 17);
		radioButton2.Size = size;
		this.optProductWise.TabIndex = 1;
		this.optProductWise.TabStop = true;
		this.optProductWise.Text = "Product Wise";
		this.optProductWise.UseVisualStyleBackColor = true;
		this.optSKUWise.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSKUWise;
		location = new System.Drawing.Point(10, 8);
		radioButton3.Location = location;
		this.optSKUWise.Name = "optSKUWise";
		System.Windows.Forms.RadioButton radioButton4 = this.optSKUWise;
		size = new System.Drawing.Size(74, 17);
		radioButton4.Size = size;
		this.optSKUWise.TabIndex = 0;
		this.optSKUWise.TabStop = true;
		this.optSKUWise.Text = "SKU Wise";
		this.optSKUWise.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnSearchNow;
		location = new System.Drawing.Point(348, 47);
		button.Location = location;
		this.btnSearchNow.Name = "btnSearchNow";
		System.Windows.Forms.Button button2 = this.btnSearchNow;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnSearchNow.TabIndex = 10;
		this.btnSearchNow.Text = "Search";
		this.btnSearchNow.UseVisualStyleBackColor = true;
		this.txtTimer.BackColor = System.Drawing.SystemColors.MenuBar;
		this.txtTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.txtTimer.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.TextBox textBox = this.txtTimer;
		location = new System.Drawing.Point(742, 47);
		textBox.Location = location;
		this.txtTimer.Name = "txtTimer";
		System.Windows.Forms.TextBox textBox2 = this.txtTimer;
		size = new System.Drawing.Size(139, 24);
		textBox2.Size = size;
		this.txtTimer.TabIndex = 9;
		this.txtTimer.Text = "00:00:00";
		this.txtTimer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblConnStatus.Font = new System.Drawing.Font("Arial", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblConnStatus.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.Label label = this.lblConnStatus;
		location = new System.Drawing.Point(738, 12);
		label.Location = location;
		this.lblConnStatus.Name = "lblConnStatus";
		System.Windows.Forms.Label label2 = this.lblConnStatus;
		size = new System.Drawing.Size(153, 27);
		label2.Size = size;
		this.lblConnStatus.TabIndex = 8;
		this.lblConnStatus.Text = "Not Connected";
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
		location = new System.Drawing.Point(113, 48);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(226, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 7;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label3 = this.lblProduct;
		location = new System.Drawing.Point(7, 48);
		label3.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label4 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblProduct.TabIndex = 6;
		this.lblProduct.Text = "Product";
		System.Windows.Forms.Button button3 = this.btnConnect;
		location = new System.Drawing.Point(264, 12);
		button3.Location = location;
		this.btnConnect.Name = "btnConnect";
		System.Windows.Forms.Button button4 = this.btnConnect;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.btnConnect.TabIndex = 5;
		this.btnConnect.Text = "Connect";
		this.btnConnect.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox3 = this.txtServerName;
		location = new System.Drawing.Point(113, 13);
		textBox3.Location = location;
		this.txtServerName.MaxLength = 50;
		this.txtServerName.Name = "txtServerName";
		System.Windows.Forms.TextBox textBox4 = this.txtServerName;
		size = new System.Drawing.Size(144, 20);
		textBox4.Size = size;
		this.txtServerName.TabIndex = 4;
		this.txtServerName.Tag = "ReadOnly";
		System.Windows.Forms.Label label5 = this.lblServerName;
		location = new System.Drawing.Point(7, 16);
		label5.Location = location;
		this.lblServerName.Name = "lblServerName";
		System.Windows.Forms.Label label6 = this.lblServerName;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblServerName.TabIndex = 3;
		this.lblServerName.Text = "Server";
		this.grpBoxGrid.Controls.Add(this.lblStatus);
		this.grpBoxGrid.Controls.Add(this.UiCtrlGridBar1);
		this.grpBoxGrid.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox5 = this.grpBoxGrid;
		location = new System.Drawing.Point(12, 133);
		groupBox5.Location = location;
		this.grpBoxGrid.Name = "grpBoxGrid";
		System.Windows.Forms.GroupBox groupBox6 = this.grpBoxGrid;
		size = new System.Drawing.Size(1003, 392);
		groupBox6.Size = size;
		this.grpBoxGrid.TabIndex = 1;
		this.grpBoxGrid.TabStop = false;
		System.Windows.Forms.Label label7 = this.lblStatus;
		location = new System.Drawing.Point(8, 428);
		label7.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label8 = this.lblStatus;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblStatus.TabIndex = 9;
		this.lblStatus.Text = "Status:";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(11, 15);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowCardSizing = false;
		this.grdAllRecords.AllowColumnDrag = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.CardHeaders = false;
		this.grdAllRecords.ExpandableGroups = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(11, 45);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(970, 344);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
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
		location = new System.Drawing.Point(9, 525);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1006, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(936, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.timInterval.Enabled = true;
		this.timInterval.Interval = 1000;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Highlight;
		System.Windows.Forms.Label label9 = this.lblTitle;
		location = new System.Drawing.Point(9, 10);
		label9.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label10 = this.lblTitle;
		size = new System.Drawing.Size(154, 24);
		label10.Size = size;
		this.lblTitle.TabIndex = 8;
		this.lblTitle.Text = "Search Product";
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(12, 7);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1004, 34);
		panel5.Size = size;
		this.Panel2.TabIndex = 9;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1021, 581);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.grpBoxGrid);
		this.Controls.Add(this.grpBoxSearchCriteria);
		this.KeyPreview = true;
		this.Name = "frmSearchProduct";
		this.Text = "Search Product";
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxSearchCriteria.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpBoxGrid.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.ResumeLayout(false);
	}

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern long GetTickCount();

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			string text = ConfigurationSettings.AppSettings["StrUserName"].ToString();
			string text2 = ConfigurationSettings.AppSettings["StrPassword"].ToString();
			string dBName = ConfigurationSettings.AppSettings["StrDBName"].ToString();
			if (!text.Contains("sa"))
			{
				text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
			}
			if (!text2.Contains("lumensoft2003"))
			{
				text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
			}
			mobjModel = new SearchProduct();
			SearchProduct searchProduct = mobjModel;
			searchProduct.ServerName = txtServerName.Text;
			searchProduct.DBName = dBName;
			searchProduct.UserName = text;
			searchProduct.Password = text2;
			searchProduct = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	private void frmSearchProduct_Activated(object sender, EventArgs e)
	{
	}

	private void frmSearchProduct_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmSearchProduct_KeyDown(object sender, KeyEventArgs e)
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
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Search Product");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSearchProduct_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSystemConfigurationList.ToString()], "[Configuration Name] = 'PublisherName'");
			txtServerName.Text = Conversions.ToString(filterDataFromDataTable.ToTable().Rows[0]["Configuration Value"]);
			FillCombos();
			timInterval.Stop();
			lblConnStatus.Font = new Font(FontFamily.GenericSansSerif, 48.5f, FontStyle.Bold, GraphicsUnit.Document);
			txtTimer.Font = new Font(FontFamily.GenericSansSerif, 48.5f, FontStyle.Bold, GraphicsUnit.Document);
			btnSearchNow.Enabled = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			optSKUWise.Checked = true;
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
			{
				btnSearchNow.Enabled = true;
				btnConnect.Enabled = false;
				lblConnStatus.Text = "Connected";
				lblConnStatus.ForeColor = Color.Green;
				txtTimer.Visible = false;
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

	private void frmSearchProduct_Resize(object sender, EventArgs e)
	{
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecords.Row = checked(grdAllRecords.Row - 1);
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

	private void btnConnect_Click(object sender, EventArgs e)
	{
		try
		{
			if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
			{
				btnSearchNow.Enabled = true;
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnConnect.Text, "Connect", TextCompare: false) == 0)
			{
				try
				{
					Cursor = Cursors.WaitCursor;
					Service service = new Service();
					service.HelloWorld();
					btnConnect.Text = "Disconnect";
					lblConnStatus.Text = "Connected";
					lblConnStatus.ForeColor = Color.Green;
					txtTimer.ForeColor = Color.Green;
					startTime = DateTime.Now;
					timInterval.Start();
					btnSearchNow.Enabled = true;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					btnSearchNow.Enabled = false;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, "Unable to connect to the remote server", TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Please rewrite connection and mention webservice path in Connection Writer Utility");
					}
					else
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					}
					ProjectData.ClearProjectError();
					return;
				}
				finally
				{
					Cursor = Cursors.Default;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnConnect.Text, "Disconnect", TextCompare: false) == 0)
			{
				btnConnect.Text = "Connect";
				lblConnStatus.Text = "Not Connected";
				lblConnStatus.ForeColor = Color.Red;
				txtTimer.ForeColor = Color.Red;
				timInterval.Stop();
				btnSearchNow.Enabled = false;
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

	private void btnSearchNow_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Searching ...");
			DataTable dataTable = new DataTable();
			string commandText = " select allowedshopids  from tblAllowShopstoSearchProducts  where shop_id =  " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			string text = Convert.ToString(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null)));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				text = text + ", " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			Service service = new Service();
			dataTable = ((!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0)) ? ((!optSKUWise.Checked) ? SearchProducts(UiCtrlProductCode1.ProductItemID, text, UiCtrlProductCode1.ProductID) : SearchProducts(UiCtrlProductCode1.ProductItemID, text, 0)) : ((!optSKUWise.Checked) ? service.SearchProducts(UiCtrlProductCode1.ProductItemID, text, UiCtrlProductCode1.ProductID) : service.SearchProducts(UiCtrlProductCode1.ProductItemID, text, 0)));
			grdAllRecords.DataSource = dataTable;
			if (dataTable != null && dataTable.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void timInterval_Tick(object sender, EventArgs e)
	{
		try
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(startTime);
			txtTimer.Text = Conversions.ToString(timeSpan.Hours) + ":" + Conversions.ToString(timeSpan.Minutes) + ":" + Conversions.ToString(timeSpan.Seconds) + ":" + Conversions.ToString(timeSpan.Milliseconds);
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
			UiCtrlProductCode1.txtProductCode.Text = UiCtrlProductCode1.ProductCode;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlProductCode1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			btnSearchNow.Focus();
		}
	}

	private void optSKUWise_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			UiCtrlProductCode1.txtProductCode.Text = string.Empty;
			if (optSKUWise.Checked)
			{
				UiCtrlProductCode1.ProductHelpKey = Keys.None;
				UiCtrlProductCode1.SKUHelpKey = Keys.F1;
				UiCtrlProductCode1.LastKeyPressed = Keys.None;
			}
			else
			{
				UiCtrlProductCode1.ProductHelpKey = Keys.F1;
				UiCtrlProductCode1.SKUHelpKey = Keys.None;
				UiCtrlProductCode1.LastKeyPressed = Keys.None;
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

	private DataTable SearchProducts(long lngProductItemId, string strAllowedShopIds, int ProductId)
	{
		try
		{
			string text = "SELECT tblDefShops.shop_name, tblDefShops.phone1, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode, tblDefProducts.item_name AS ProductName, tblDefSizes.field_name AS ProductSize, tblDefCombinitions.field_name AS Colour, tblShopProductInventory.quantity AS Quantity FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN tblDefShops ON tblShopProductInventory.shop_id = tblDefShops.shop_id";
			text = ((ProductId <= 0) ? (text + " Where (tblDefProducts.Status = 1) And (tblProductItem.product_item_id = " + Conversions.ToString(lngProductItemId) + ") And (tblShopProductInventory.quantity > 0)") : (text + " Where (tblDefProducts.Status = 1) And (tblDefProducts.product_id = " + Conversions.ToString(ProductId) + ") And (tblShopProductInventory.quantity > 0)"));
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAllowedShopIds, "", TextCompare: false) != 0)
			{
				text = text + " and tblDefShops.shop_id in (" + strAllowedShopIds + " )   ";
			}
			text += " ORDER BY tblDefShops.shop_type, tblDefShops.city_id, tblDefShops.sort_order, tblDefShops.shop_name, tblDefProducts.sort_order, tblDefSizes.sort_order, tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code ";
			return new DAL.DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
