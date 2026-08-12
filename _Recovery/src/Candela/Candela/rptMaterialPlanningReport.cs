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
public class rptMaterialPlanningReport : Form, IGeneral
{
	public enum enmGrdAllRecords
	{
		ProductItemId,
		ProductCode,
		Category,
		SubCatogory,
		ItemName,
		Color,
		Size,
		UOM,
		OnHandQty,
		StockReserved,
		OkToGo,
		Planned,
		MaterialAvaialable,
		PoIntransit,
		ExcessShortFall,
		ConvFactor,
		PackQty,
		PackingUnit,
		Remarks
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("TabGT")]
	private TabControl _TabGT;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("cmbLineItems")]
	private ComboBox _cmbLineItems;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabPgResults")]
	private TabPage _TabPgResults;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lstWorkOrders")]
	private uiListControl _lstWorkOrders;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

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

	private NameValueCollection mobjControlList;

	private int intQtyRound;

	private int intValueRound;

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

	internal virtual TabControl TabGT
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabGT = value;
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

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
		}
	}

	internal virtual ComboBox cmbLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLineItems_SelectedIndexChanged;
			if (_cmbLineItems != null)
			{
				_cmbLineItems.SelectedIndexChanged -= value2;
			}
			_cmbLineItems = value;
			if (_cmbLineItems != null)
			{
				_cmbLineItems.SelectedIndexChanged += value2;
			}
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
			EventHandler value2 = dtpTo_Leave;
			EventHandler value3 = dtpFrom_ValueChanged;
			if (_dtpTo != null)
			{
				_dtpTo.Leave -= value2;
				_dtpTo.ValueChanged -= value3;
			}
			_dtpTo = value;
			if (_dtpTo != null)
			{
				_dtpTo.Leave += value2;
				_dtpTo.ValueChanged += value3;
			}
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
			EventHandler value2 = dtpTo_Leave;
			EventHandler value3 = dtpFrom_ValueChanged;
			if (_dtpFrom != null)
			{
				_dtpFrom.Leave -= value2;
				_dtpFrom.ValueChanged -= value3;
			}
			_dtpFrom = value;
			if (_dtpFrom != null)
			{
				_dtpFrom.Leave += value2;
				_dtpFrom.ValueChanged += value3;
			}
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

	internal virtual TabPage TabPgResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResults = value;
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

	internal virtual uiListControl lstWorkOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstWorkOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstWorkOrders = value;
		}
	}

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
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

	public rptMaterialPlanningReport()
	{
		base.Load += rptMaterialPlanningReport_Load;
		base.KeyDown += rptMaterialPlanningReport_KeyDown;
		__ENCAddToList(this);
		intQtyRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInQty"));
		intValueRound = Conversions.ToInteger(new ProductionConfigurationDAL().GetProductionConfigurationValue("DecimalPointsInValue"));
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label5 = new System.Windows.Forms.Label();
		this.TabGT = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstShops = new Candela.uiListControl();
		this.lstWorkOrders = new Candela.uiListControl();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblToDate = new System.Windows.Forms.Label();
		this.cmbLineItems = new System.Windows.Forms.ComboBox();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPgResults = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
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
		this.Panel2.SuspendLayout();
		this.TabGT.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabPgResults.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1026, 36);
		panel2.Size = size;
		this.Panel2.TabIndex = 17;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(4, 2);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(697, 24);
		label2.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "P-07 Material Planning Report";
		this.TabGT.Controls.Add(this.TabPgCriteria);
		this.TabGT.Controls.Add(this.TabPgResults);
		System.Windows.Forms.TabControl tabGT = this.TabGT;
		location = new System.Drawing.Point(0, 38);
		tabGT.Location = location;
		System.Windows.Forms.TabControl tabGT2 = this.TabGT;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGT2.Margin = margin;
		this.TabGT.Name = "TabGT";
		System.Windows.Forms.TabControl tabGT3 = this.TabGT;
		location = new System.Drawing.Point(0, 0);
		tabGT3.Padding = location;
		this.TabGT.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGT4 = this.TabGT;
		size = new System.Drawing.Size(1028, 512);
		tabGT4.Size = size;
		this.TabGT.TabIndex = 18;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 486);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lstShops);
		this.GroupBox1.Controls.Add(this.lstWorkOrders);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1009, 556);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Ware Houses";
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(365, 112);
		obj.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = false;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = false;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShops;
		size = new System.Drawing.Size(197, 368);
		obj2.Size = size;
		this.lstShops.TabIndex = 23;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstWorkOrders.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstWorkOrders.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstWorkOrders.BackColor = System.Drawing.Color.Transparent;
		this.lstWorkOrders.disableWhenChecked = false;
		this.lstWorkOrders.HeadingLabelName = null;
		this.lstWorkOrders.HeadingText = "Work Orders";
		Candela.uiListControl obj3 = this.lstWorkOrders;
		location = new System.Drawing.Point(6, 111);
		obj3.Location = location;
		this.lstWorkOrders.Name = "lstWorkOrders";
		this.lstWorkOrders.ShopOwnerID = null;
		this.lstWorkOrders.ShowAddNewButton = false;
		this.lstWorkOrders.ShowFilterButton = true;
		this.lstWorkOrders.ShowInverse = true;
		this.lstWorkOrders.ShowMagnifierButton = false;
		this.lstWorkOrders.ShowNoCheck = false;
		this.lstWorkOrders.ShowResetAllButton = false;
		this.lstWorkOrders.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstWorkOrders;
		size = new System.Drawing.Size(335, 368);
		obj4.Size = size;
		this.lstWorkOrders.TabIndex = 17;
		this.lstWorkOrders.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.lblToDate);
		this.GroupBox4.Controls.Add(this.cmbLineItems);
		this.GroupBox4.Controls.Add(this.dtpTo);
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(6, 19);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(335, 86);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 14;
		this.GroupBox4.TabStop = false;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(16, 44);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(65, 13);
		label4.Size = size;
		this.Label1.TabIndex = 35;
		this.Label1.Text = "Date Range";
		System.Windows.Forms.Label label5 = this.lblToDate;
		location = new System.Drawing.Point(202, 42);
		label5.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label6 = this.lblToDate;
		size = new System.Drawing.Size(10, 15);
		label6.Size = size;
		this.lblToDate.TabIndex = 34;
		this.lblToDate.Text = "-";
		this.cmbLineItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLineItems.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItems;
		location = new System.Drawing.Point(85, 13);
		comboBox.Location = location;
		this.cmbLineItems.Name = "cmbLineItems";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItems;
		size = new System.Drawing.Size(244, 21);
		comboBox2.Size = size;
		this.cmbLineItems.TabIndex = 6;
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(212, 40);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(117, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 10;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(17, 17);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(50, 13);
		label8.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "Line Item";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(85, 40);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(117, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 8;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 440);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPgResults.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgResults = this.TabPgResults;
		location = new System.Drawing.Point(4, 22);
		tabPgResults.Location = location;
		this.TabPgResults.Name = "TabPgResults";
		System.Windows.Forms.TabPage tabPgResults2 = this.TabPgResults;
		margin = new System.Windows.Forms.Padding(3);
		tabPgResults2.Padding = margin;
		System.Windows.Forms.TabPage tabPgResults3 = this.TabPgResults;
		size = new System.Drawing.Size(1020, 486);
		tabPgResults3.Size = size;
		this.TabPgResults.TabIndex = 1;
		this.TabPgResults.Text = "Results";
		this.TabPgResults.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(14, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(982, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 35;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 44);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 428);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 550);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 19;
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
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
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
		this.btnNew.Enabled = false;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGT);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "rptMaterialPlanningReport";
		this.Text = "P-07 Material Planning Report";
		this.Panel2.ResumeLayout(false);
		this.TabGT.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabPgResults.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				int num = grdAllRecords.RootTable.Columns.Count - 3;
				int num2 = 8;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						grdAllRecords.RootTable.Columns[num2].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
						grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[num2].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
						num2++;
						continue;
					}
					break;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			string strSql = "select line_item_id as [LineItemId], field_name as [LineItem] from tbldeflineitems";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			object obj = dataTable.NewRow();
			NewLateBinding.LateSet(obj, null, "Item", new object[2] { "LineItemId", 0 }, null, null);
			NewLateBinding.LateSet(obj, null, "Item", new object[2]
			{
				"LineItem",
				ModUtlVariables.gstrComboZeroIndexString
			}, null, null);
			dataTable.Rows.InsertAt((DataRow)obj, 0);
			cmbLineItems.ValueMember = "LineItemId";
			cmbLineItems.DisplayMember = "LineItem";
			cmbLineItems.DataSource = dataTable;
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

	private void FillWorkOrders()
	{
		try
		{
			string text = "select wo.workorderid, WO.WONoPrefix + '' + CONVERT(nvarchar, WO.WONo) +' , '+ p.item_name AS [Work Order #] from tblmmworkordermaster wo inner join tbldefproducts p on wo.productId = p.product_id where  wo.enteredDate between  '" + Conversions.ToString(dtpFrom.Value.Date) + "' and '" + Conversions.ToString(dtpTo.Value.Date.AddDays(1.0)) + "' and wo.wostatus <> 'Closed'";
			if (cmbLineItems.SelectedIndex > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " and wo.lineitemid = ", cmbLineItems.SelectedValue), ""));
			}
			DataTable dataTable = new DALReports().GetDataTable(text);
			lstWorkOrders.ListItem.ValueMember = "workorderid";
			lstWorkOrders.ListItem.DisplayMember = "Work Order #";
			lstWorkOrders.ListItem.DataSource = dataTable;
			lstWorkOrders.Select();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			stringBuilder.AppendLine("Select Product_Item_ID,product_code as [Item Code], Category, SubCategory [Sub Category],Item,Color,Size,UOM, OnHandQty [On Hand Qty],StockReserved [Stock Reserved],OkToGo [Ok To Go], Planned,  ");
			stringBuilder.AppendLine("   MaterialAvailable [Material Available],POInTransit as [PO Intransit],MaterialAvailable + POInTransit [Excess / Shortfall], pur_con_factor [Conversion Factor], (MaterialAvailable + POInTransit)/ ");
			stringBuilder.AppendLine(" Case when pur_con_factor = 0 Then 1 else pur_con_factor end as [Pack Qty], PackingUnit [Packing Unit],'' [Remarks]  from ( ");
			stringBuilder.AppendLine(" SELECT   i.Product_Item_ID,  p.product_code, isnull(c.field_name,'') as [Category],isnull(sc.field_name,'') as [SubCategory],p.item_name as [Item], cl.field_name as  ");
			stringBuilder.AppendLine(" [Color],s.field_name as [Size],isnull(uom.field_name,'') as [UOM], SUM(i.quantity) AS [OnHandQty], ISNULL(inProcess.BalanceQty, 0) AS [StockReserved], ISNULL(oktogo.BalanceQty, 0) ");
			stringBuilder.AppendLine("   AS [OkToGo], ISNULL(planned.BalanceQty, 0) AS [Planned],  SUM(i.quantity) - ISNULL(inProcess.BalanceQty, 0) - ISNULL(oktogo.BalanceQty, 0)-ISNULL(planned.BalanceQty, 0) as ");
			stringBuilder.AppendLine(" [MaterialAvailable],ISNULL(poIntransit.PendingQty, 0) AS POInTransit, p.pur_con_factor, isnull(PU.field_name,'') as [PackingUnit] ");
			stringBuilder.AppendLine(" FROM         tblShopProductInventory AS i LEFT OUTER JOIN (SELECT     MC.ItemId, SUM(MC.UnitQty * Q.Quantity) - ISNULL(SUM(ISS.IssueQty), 0) AS BalanceQty FROM tblmmWorkOrderMaster AS WOM INNER JOIN ");
			stringBuilder.AppendLine(" tblmmWOMaterialCost AS MC ON WOM.WorkOrderId = MC.WorkOrderId INNER JOIN ");
			stringBuilder.AppendLine(" (select sum(quantity) as quantity, ColorId, workorderid from tblmmWOQtyDetail Group by workorderid, ColorId) as Q on Q.workorderid = WOM.Workorderid and MC.ColorId = Q.ColorId LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" (SELECT     M.WorkOrderId, D.ColorID, D.RawMaterialId,SUM(D.IssueQty) as IssueQty ");
			stringBuilder.AppendLine(" FROM          tblmmMaterialIssueMaster AS M INNER JOIN ");
			stringBuilder.AppendLine(" tblmmMaterialIssueDetail AS D ON M.MaterialIssueId = D.MaterialIssueId INNER JOIN ");
			stringBuilder.AppendLine(" tblmmWorkOrderMaster AS W ON M.WorkOrderId = W.WorkOrderId ");
			stringBuilder.AppendLine(" WHERE      (W.WOStatus <> 'Closed') group by M.WorkOrderId, D.ColorID, D.RawMaterialId) AS ISS ON ISS.WorkOrderId = Q.WorkOrderId AND ISS.RawMaterialId = MC.ItemId ");
			stringBuilder.AppendLine(" WHERE      (WOM.WOStatus = 'In Process' and WOM.WorkOrderId in (" + lstWorkOrders.SelectedIDs + ")) ");
			stringBuilder.AppendLine(" GROUP BY MC.ItemId) AS inProcess ON inProcess.ItemId = i.Product_Item_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" (SELECT     MC.ItemId, SUM(MC.UnitQty * Q.Quantity) AS BalanceQty ");
			stringBuilder.AppendLine("   FROM          tblmmWorkOrderMaster AS WOM INNER JOIN ");
			stringBuilder.AppendLine(" tblmmWOMaterialCost AS MC ON WOM.WorkOrderId = MC.WorkOrderId INNER JOIN ");
			stringBuilder.AppendLine(" tblmmWOQtyDetail AS Q ON Q.WorkOrderId = MC.WorkOrderId AND Q.ColorId = MC.ColorId ");
			stringBuilder.AppendLine(" WHERE      (WOM.WOStatus = 'OK To Go' and WOM.WorkOrderId in (" + lstWorkOrders.SelectedIDs + ")) ");
			stringBuilder.AppendLine(" GROUP BY MC.ItemId) AS oktogo ON oktogo.ItemId = i.Product_Item_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" (SELECT     MC.ItemId, SUM(MC.UnitQty * Q.Quantity) AS BalanceQty ");
			stringBuilder.AppendLine("   FROM          tblmmWorkOrderMaster AS WOM INNER JOIN ");
			stringBuilder.AppendLine(" tblmmWOMaterialCost AS MC ON WOM.WorkOrderId = MC.WorkOrderId INNER JOIN ");
			stringBuilder.AppendLine(" tblmmWOQtyDetail AS Q ON Q.WorkOrderId = MC.WorkOrderId AND Q.ColorId = MC.ColorId ");
			stringBuilder.AppendLine(" WHERE      (WOM.WOStatus = 'Planned' and WOM.WorkOrderId in (" + lstWorkOrders.SelectedIDs + ")) ");
			stringBuilder.AppendLine(" GROUP BY MC.ItemId) AS planned ON planned.ItemId = i.Product_Item_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine("                        (SELECT     pd.product_item_id, SUM(PO.OrderQty) AS OrderQty, SUM(ISNULL(GRN.ReceivedQty, 0)) AS RcvQty, SUM(PO.OrderQty) - SUM(ISNULL(GRN.ReceivedQty, 0)) ");
			stringBuilder.AppendLine(" AS PendingQty FROM          tblPurchaseOrders AS p INNER JOIN tblPurchaseOrderDetail AS pd ON p.po_id = pd.po_id AND p.shop_id = pd.shop_id AND p.UserType = pd.UserType INNER JOIN ");
			stringBuilder.AppendLine(" (SELECT     A.po_id, A.shop_id, B.product_item_id, SUM(ISNULL(B.po_qty, 0)) AS OrderQty, A.UserType, A.supplier_id ");
			stringBuilder.AppendLine(" FROM          tblPurchaseOrders AS A INNER JOIN tblPurchaseOrderDetail AS B ON A.po_id = B.po_id AND A.shop_id = B.shop_id AND A.UserType = B.UserType INNER JOIN ");
			stringBuilder.AppendLine(" tblProductItem AS C ON B.product_item_id = C.Product_Item_ID INNER JOIN tblDefProducts AS D ON C.Product_ID = D.product_id ");
			stringBuilder.AppendLine(" WHERE      (A.status = 1) AND (A.Po_Status = 'Approved') AND A.shop_id in (" + lstShops.SelectedIDs + ") ");
			stringBuilder.AppendLine(" GROUP BY B.product_item_id, A.UserType, A.po_id, A.shop_id, A.supplier_id) AS PO ON p.po_id = PO.po_id AND p.shop_id =  ");
			stringBuilder.AppendLine(" PO.shop_id AND p.UserType = PO.UserType AND pd.product_item_id = PO.product_item_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("     (SELECT     E.shop_id, E.po_id, A.Product_Item_ID, SUM(ISNULL(B.transfer_quantity, 0)) AS ReceivedQty, E.UserType, E.supplier_id ");
			stringBuilder.AppendLine(" FROM          tblProductionInventory AS B INNER JOIN tblProductItem AS A ON B.Product_Item_ID = A.Product_Item_ID INNER JOIN ");
			stringBuilder.AppendLine(" tblDefProducts AS C ON A.Product_ID = C.product_id INNER JOIN tblSupplierInvoice AS D ON B.shop_id = D.shop_id AND B.Batch_No = D.batch_no LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" tblPurchaseOrders AS E ON D.po_id = E.po_id AND D.shop_id = E.shop_id AND D.UserType = E.UserType ");
			stringBuilder.AppendLine(" WHERE      (B.shop_id in (" + lstShops.SelectedIDs + ")) AND (B.Batch_No IN ((SELECT     tblSuppPurchaseReturn.return_batchno AS Batch_No FROM         tblSupplierInvoice INNER JOIN tblSuppPurchaseReturn ON tblSupplierInvoice.invoice_id =  ");
			stringBuilder.AppendLine(" tblSuppPurchaseReturn.invoice_id WHERE     (tblSupplierInvoice.shop_id in (" + lstShops.SelectedIDs + ")) AND (tblSupplierInvoice.po_id IN ");
			stringBuilder.AppendLine("  (SELECT     po_id FROM          tblPurchaseOrders WHERE      (status = 1) AND (Po_Status = 'Approved') AND  shop_id in (" + lstShops.SelectedIDs + "))) UNION ");
			stringBuilder.AppendLine(" SELECT     batch_no FROM         tblSupplierInvoice WHERE  shop_id in   (" + lstShops.SelectedIDs + ") AND (po_id IN (SELECT po_id FROM tblPurchaseOrders WHERE (status = 1) AND (Po_Status = 'Approved') AND shop_id in (" + lstShops.SelectedIDs + ")))))) ");
			stringBuilder.AppendLine(" GROUP BY E.shop_id, E.po_id, A.Product_Item_ID, E.UserType, E.supplier_id) AS GRN ON p.po_id = GRN.po_id AND p.shop_id = GRN.shop_id AND  p.UserType = GRN.UserType AND pd.product_item_id = GRN.Product_Item_ID ");
			stringBuilder.AppendLine(" GROUP BY pd.product_item_id) AS poIntransit ON poIntransit.product_item_id = i.Product_Item_ID inner join tblproductitem PI on PI.Product_item_id = i.Product_Item_id ");
			stringBuilder.AppendLine(" inner join tbldefproducts P on P.Product_id = PI.product_id ");
			stringBuilder.AppendLine(" left outer join tblDefCategory c on p.category_id = c.Category_id and p.line_item_id = c.Line_item_id ");
			stringBuilder.AppendLine(" left outer join tbldefdefects sc on sc.defect_id = p.subcategory_id and p.line_item_id = c.Line_item_id ");
			stringBuilder.AppendLine(" inner join tbldefsizes s on s.size_id = pi.size_id and s.line_item_id = p.line_item_id ");
			stringBuilder.AppendLine(" inner join tbldefcombinitions cl on cl.combinition_id = pi.combinition_id and cl.line_item_id = p.line_item_id ");
			stringBuilder.AppendLine(" left outer join cboProductLifeType UOM on uom.product_life_type_id = p.product_life_type ");
			stringBuilder.AppendLine(" left outer join cboDiscountTypes PU on PU.Discount_type_id = p.pur_con_unit  ");
			stringBuilder.AppendLine(" WHERE     (i.Product_Item_ID IN (SELECT     tblmmWOMaterialCost.ItemId FROM          tblmmWOMaterialCost INNER JOIN  ");
			stringBuilder.AppendLine(" tblmmWorkOrderMaster ON tblmmWorkOrderMaster.WorkOrderId = tblmmWOMaterialCost.WorkOrderId AND tblmmWorkOrderMaster.WOStatus <>  'Closed' and tblmmWorkOrderMaster.WorkOrderId in (" + lstWorkOrders.SelectedIDs + "))) AND (i.shop_id in (" + lstShops.SelectedIDs + ")) ");
			stringBuilder.AppendLine(" group by i.Product_Item_ID, inProcess.BalanceQty,oktogo.BalanceQty,planned.BalanceQty, poIntransit.PendingQty, p.product_code,  ");
			stringBuilder.AppendLine(" c.field_name,sc.field_name, p.item_name,cl.field_name,s.field_name,uom.field_name, p.pur_con_factor, PU.field_name ) a ");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				TabGT.SelectTab(TabPgResults);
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
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void rptMaterialPlanningReport_Load(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom, 7))
			{
				dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			lstShops.ListItem.DataSource = null;
			lstShops.ListItem.DisplayMember = "Shop";
			lstShops.ListItem.ValueMember = "Shop ID";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			dataTable.Rows.RemoveAt(0);
			lstShops.ListItem.DataSource = dataTable;
			if (lstShops.ListItem.Items.Count > 0)
			{
				lstShops.ListItem.SelectedIndex = 0;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbLineItems_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			FillWorkOrders();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void dtpFrom_ValueChanged(object sender, EventArgs e)
	{
	}

	private void dtpTo_Leave(object sender, EventArgs e)
	{
		try
		{
			if (DateTime.Compare(dtpTo.Value, dtpFrom.Value) < 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
			}
			else
			{
				FillWorkOrders();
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
			if (Operators.CompareString(lstWorkOrders.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select work orders.");
				return;
			}
			if (Operators.CompareString(lstShops.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select warehouses.");
				return;
			}
			ShowResult();
			string text = " Material Planning Report";
			text = ((cmbLineItems.SelectedIndex <= 0) ? (text + " -  Line Items: All") : (text + " -  Line Item: " + cmbLineItems.Text + ""));
			text = text + " -  Dated(" + Conversions.ToString(dtpFrom.Value.Date) + " To " + Conversions.ToString(dtpTo.Value.Date) + ")";
			text = text + " -  Ware House/s: " + lstShops.SelectedItems + " ";
			UiCtrlGridBar1.txtGridTitle.Text = text;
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

	private void rptMaterialPlanningReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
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
}
