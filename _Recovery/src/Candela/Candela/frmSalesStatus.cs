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
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSalesStatus : Form, IGeneral
{
	private enum EnumGridCity
	{
		CityID,
		CityName,
		CityCode,
		CityPreference,
		SortOrder,
		Comments,
		ISReadOnly
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgSales")]
	private TabPage _TabPgSales;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	[AccessedThroughProperty("SplitContainer1")]
	private SplitContainer _SplitContainer1;

	[AccessedThroughProperty("grdSaleReturn")]
	private GridEX _grdSaleReturn;

	[AccessedThroughProperty("optChecked")]
	private RadioButton _optChecked;

	[AccessedThroughProperty("OptPending")]
	private RadioButton _OptPending;

	[AccessedThroughProperty("dtpSalesDate")]
	private DateTimePicker _dtpSalesDate;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("lblSelectKitchen")]
	private Label _lblSelectKitchen;

	[AccessedThroughProperty("cmbKitchens")]
	private ComboBox _cmbKitchens;

	private NameValueCollection mobjControlList;

	private City mobjModel;

	private int intPkId;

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

	internal virtual TabPage TabPgSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSales = value;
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

	internal virtual SplitContainer SplitContainer1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SplitContainer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SplitContainer1 = value;
		}
	}

	internal virtual GridEX grdSaleReturn
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSaleReturn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdSaleReturn = value;
		}
	}

	internal virtual RadioButton optChecked
	{
		[DebuggerNonUserCode]
		get
		{
			return _optChecked;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptPending_CheckedChanged;
			if (_optChecked != null)
			{
				_optChecked.CheckedChanged -= value2;
			}
			_optChecked = value;
			if (_optChecked != null)
			{
				_optChecked.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton OptPending
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptPending;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = OptPending_CheckedChanged;
			if (_OptPending != null)
			{
				_OptPending.CheckedChanged -= value2;
			}
			_OptPending = value;
			if (_OptPending != null)
			{
				_OptPending.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpSalesDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpSalesDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = dtpSalesDate_ValueChanged;
			if (_dtpSalesDate != null)
			{
				_dtpSalesDate.ValueChanged -= value2;
			}
			_dtpSalesDate = value;
			if (_dtpSalesDate != null)
			{
				_dtpSalesDate.ValueChanged += value2;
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

	internal virtual Label lblSelectKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectKitchen = value;
		}
	}

	internal virtual ComboBox cmbKitchens
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbKitchens;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbKitchens = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSalesStatus()
	{
		base.KeyDown += frmSalesStatus_KeyDown;
		base.Resize += frmSalesStatus_Resize;
		base.Load += frmSalesStatus_Load;
		base.Activated += frmSalesStatus_Activated;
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgSales = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.SplitContainer1 = new System.Windows.Forms.SplitContainer();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.dtpSalesDate = new System.Windows.Forms.DateTimePicker();
		this.optChecked = new System.Windows.Forms.RadioButton();
		this.OptPending = new System.Windows.Forms.RadioButton();
		this.lblSelectKitchen = new System.Windows.Forms.Label();
		this.cmbKitchens = new System.Windows.Forms.ComboBox();
		this.grdSaleReturn = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnSearch = new System.Windows.Forms.Button();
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
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabCity.SuspendLayout();
		this.TabPgSales.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SplitContainer1.Panel1.SuspendLayout();
		this.SplitContainer1.Panel2.SuspendLayout();
		this.SplitContainer1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSaleReturn).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCity.Controls.Add(this.TabPgSales);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 1;
		this.TabPgSales.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSales = this.TabPgSales;
		location = new System.Drawing.Point(4, 22);
		tabPgSales.Location = location;
		System.Windows.Forms.TabPage tabPgSales2 = this.TabPgSales;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSales2.Margin = margin;
		this.TabPgSales.Name = "TabPgSales";
		System.Windows.Forms.TabPage tabPgSales3 = this.TabPgSales;
		size = new System.Drawing.Size(1020, 530);
		tabPgSales3.Size = size;
		this.TabPgSales.TabIndex = 0;
		this.TabPgSales.Text = "Sales Status";
		this.TabPgSales.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.SplitContainer1);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 521);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.SplitContainer splitContainer = this.SplitContainer1;
		location = new System.Drawing.Point(3, 16);
		splitContainer.Location = location;
		this.SplitContainer1.Name = "SplitContainer1";
		this.SplitContainer1.Panel1.Controls.Add(this.grdAllRecords);
		this.SplitContainer1.Panel1.Controls.Add(this.Panel2);
		this.SplitContainer1.Panel2.Controls.Add(this.lblSelectKitchen);
		this.SplitContainer1.Panel2.Controls.Add(this.cmbKitchens);
		this.SplitContainer1.Panel2.Controls.Add(this.grdSaleReturn);
		this.SplitContainer1.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.SplitContainer splitContainer2 = this.SplitContainer1;
		size = new System.Drawing.Size(1004, 502);
		splitContainer2.Size = size;
		this.SplitContainer1.SplitterDistance = 269;
		this.SplitContainer1.TabIndex = 7;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 25);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(269, 477);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.View = Janus.Windows.GridEX.View.CardView;
		this.Panel2.Controls.Add(this.dtpSalesDate);
		this.Panel2.Controls.Add(this.optChecked);
		this.Panel2.Controls.Add(this.OptPending);
		this.Panel2.Dock = System.Windows.Forms.DockStyle.Top;
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(0, 0);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(269, 25);
		panel2.Size = size;
		this.Panel2.TabIndex = 7;
		this.dtpSalesDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpSalesDate;
		location = new System.Drawing.Point(147, 1);
		dateTimePicker.Location = location;
		this.dtpSalesDate.Name = "dtpSalesDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpSalesDate;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.dtpSalesDate.TabIndex = 9;
		this.optChecked.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optChecked;
		location = new System.Drawing.Point(73, 3);
		radioButton.Location = location;
		this.optChecked.Name = "optChecked";
		System.Windows.Forms.RadioButton radioButton2 = this.optChecked;
		size = new System.Drawing.Size(68, 17);
		radioButton2.Size = size;
		this.optChecked.TabIndex = 8;
		this.optChecked.Text = "Checked";
		this.optChecked.UseVisualStyleBackColor = true;
		this.OptPending.AutoSize = true;
		this.OptPending.Checked = true;
		System.Windows.Forms.RadioButton optPending = this.OptPending;
		location = new System.Drawing.Point(3, 3);
		optPending.Location = location;
		this.OptPending.Name = "OptPending";
		System.Windows.Forms.RadioButton optPending2 = this.OptPending;
		size = new System.Drawing.Size(64, 17);
		optPending2.Size = size;
		this.OptPending.TabIndex = 8;
		this.OptPending.TabStop = true;
		this.OptPending.Text = "Pending";
		this.OptPending.UseVisualStyleBackColor = true;
		this.lblSelectKitchen.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSelectKitchen;
		location = new System.Drawing.Point(1, 7);
		label.Location = location;
		this.lblSelectKitchen.Name = "lblSelectKitchen";
		System.Windows.Forms.Label label2 = this.lblSelectKitchen;
		size = new System.Drawing.Size(76, 13);
		label2.Size = size;
		this.lblSelectKitchen.TabIndex = 9;
		this.lblSelectKitchen.Text = "Select Kitchen";
		this.cmbKitchens.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbKitchens.FormattingEnabled = true;
		this.cmbKitchens.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		this.cmbKitchens.Items.AddRange(new object[1] { "--Select--" });
		System.Windows.Forms.ComboBox comboBox = this.cmbKitchens;
		location = new System.Drawing.Point(82, 2);
		comboBox.Location = location;
		this.cmbKitchens.Name = "cmbKitchens";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbKitchens;
		size = new System.Drawing.Size(138, 21);
		comboBox2.Size = size;
		this.cmbKitchens.TabIndex = 8;
		this.grdSaleReturn.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdSaleReturn.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSaleReturn.EmptyRows = true;
		this.grdSaleReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdSaleReturn.GroupByBoxVisible = false;
		this.grdSaleReturn.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSaleReturn;
		location = new System.Drawing.Point(0, 25);
		gridEX3.Location = location;
		this.grdSaleReturn.Name = "grdSaleReturn";
		this.grdSaleReturn.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSaleReturn;
		size = new System.Drawing.Size(731, 477);
		gridEX4.Size = size;
		this.grdSaleReturn.TabIndex = 6;
		this.grdSaleReturn.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSaleReturn.Tag = "NotSearchScreen";
		this.grdSaleReturn.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.Controls.Add(this.btnSearch);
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
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button = this.btnSearch;
		location = new System.Drawing.Point(726, 8);
		button.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button2 = this.btnSearch;
		size = new System.Drawing.Size(120, 34);
		button2.Size = size;
		this.btnSearch.TabIndex = 10;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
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
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(227, 0);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdSaleReturn;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(502, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmSalesStatus";
		this.Text = "Sales Status";
		this.TabCity.ResumeLayout(false);
		this.TabPgSales.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.SplitContainer1.Panel1.ResumeLayout(false);
		this.SplitContainer1.Panel2.ResumeLayout(false);
		this.SplitContainer1.Panel2.PerformLayout();
		this.SplitContainer1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSaleReturn).EndInit();
		this.Panel1.ResumeLayout(false);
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
			DataTable objDataTable = ((cmbKitchens.SelectedIndex <= 0) ? SaleAndReturnDAL.SearchInvoices(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "", "", dtpSalesDate.Value.Date, dtpSalesDate.Value.Date, "", Conversions.ToString(Interaction.IIf(optChecked.Checked, "Checked", "Pending")), Conversions.ToDouble(cmbKitchens.SelectedValue)) : SaleAndReturnDAL.SearchInvoicesKitchenBased(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(cmbKitchens.SelectedValue), dtpSalesDate.Value.Date, dtpSalesDate.Value.Date, Conversions.ToString(Interaction.IIf(optChecked.Checked, "Checked", "Pending"))));
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "", "[Invoice #] asc");
			objDataTable = filterDataFromDataTable.ToTable();
			grdAllRecords.DataSource = objDataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (grdAllRecords.RowCount <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToUpper(), "Detail".ToString().ToUpper(), TextCompare: false) == 0)
			{
				foreach (GridEXColumn column in grdSaleReturn.RootTable.Columns)
				{
					column.Visible = false;
				}
				grdAllRecords.CollapseCards();
				grdSaleReturn.RootTable.Columns["Product Code"].Visible = true;
				grdSaleReturn.RootTable.Columns["Product Name"].Visible = true;
				grdSaleReturn.RootTable.Columns["Qty"].Visible = true;
				grdSaleReturn.RootTable.Columns["Qty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdSaleReturn.RootTable.Columns["Qty"].HeaderAlignment = TextAlignment.Far;
				grdSaleReturn.RootTable.Columns["Qty"].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns["Sale Date"].FormatString = "hh:mm:ss tt";
				grdSaleReturn.RootTable.Columns["Product Code"].Width = 110;
				grdSaleReturn.RootTable.Columns["Product Name"].Width = 200;
				grdSaleReturn.RootTable.Columns["Qty"].Width = 80;
				grdSaleReturn.RootTable.Columns["Qty"].AggregateFunction = AggregateFunction.Sum;
				return;
			}
			foreach (GridEXColumn column2 in grdAllRecords.RootTable.Columns)
			{
				column2.Visible = false;
			}
			grdAllRecords.RootTable.Columns["Qty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns["Qty"].Visible = true;
			grdAllRecords.RootTable.Columns["Sale Person Name"].Visible = true;
			grdAllRecords.RootTable.Columns[0].FormatString = "#########";
			grdAllRecords.RootTable.Columns["Sale Date"].Visible = true;
			grdAllRecords.RootTable.Columns["Sale Date"].Caption = "Sales Time";
			grdAllRecords.CardCaptionPrefix = "Invoice #: ";
			grdAllRecords.RootTable.Columns[0].CardCaption = true;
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
			if (mode == global::Utility.Utility.EnumDataMode.Disabled)
			{
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
			}
			else
			{
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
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
			if (grdAllRecords.RowCount <= 0)
			{
				grdSaleReturn.DataSource = null;
			}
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (grdAllRecords.RowCount <= 0)
			{
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				return;
			}
			if (optChecked.Checked)
			{
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnUpdate.Enabled = false;
			}
			else
			{
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				btnDelete.Enabled = false;
			}
			btnCancel.Enabled = false;
			SetNavigationButtons(Mode);
			grdAllRecords.Enabled = true;
			grdAllRecords.Focus();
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					int num = Conversions.ToInteger(Interaction.IIf(cmbKitchens.SelectedValue == null, 0, RuntimeHelpers.GetObjectValue(cmbKitchens.SelectedValue)));
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Insert into tblSalesStatus (SalesId,ShopId,Status,UserId, TimeStamp , KitchenId) values(", grdAllRecords.GetRow().Cells[0].Value), ","), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID), ",'Checked',"), ModUtlVariables.gObjUserInfo.UserID), ", getdate(),"), num), ")"));
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					GetAllRecords();
					ReSetControls();
					grdAllRecords_SelectionChanged(null, null);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					string commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblSalesStatus where SalesId=", grdAllRecords.GetRow().Cells[0].Value), " and ShopId="), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					GetAllRecords();
					ReSetControls();
					grdAllRecords_SelectionChanged(null, null);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void GetSaleItems(string Condition = "")
	{
		try
		{
			if (grdAllRecords.GetRow() != null)
			{
				DataTable dataTable = new DataTable();
				dataTable = ((cmbKitchens.SelectedIndex <= 0) ? SaleAndReturnDAL.GetSaleItems(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value), PriceIncludeVat: true, TagedPrice: false) : SaleAndReturnDAL.GetSaleItemsKitchenBased(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value), Conversions.ToInteger(cmbKitchens.SelectedValue)));
				grdSaleReturn.ClearStructure();
				grdSaleReturn.DataSource = dataTable;
				grdSaleReturn.RetrieveStructure();
				ApplyGridSettings("Detail");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmSalesStatus_Resize(object sender, EventArgs e)
	{
	}

	private void frmSalesStatus_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			cmbKitchens.Visible = false;
			lblSelectKitchen.Visible = false;
			if (ModUtlVariables.gblnRestaurant_Sales)
			{
				cmbKitchens.Visible = true;
				lblSelectKitchen.Visible = true;
				DataTable kitchenList = new SaleAndReturnDAL().GetKitchenList();
				DataRow dataRow = kitchenList.NewRow();
				dataRow["KitchenId"] = 0;
				dataRow["KitchenName"] = ModUtlVariables.gstrComboZeroIndexString;
				kitchenList.Rows.InsertAt(dataRow, 0);
				cmbKitchens.DisplayMember = "KitchenName";
				cmbKitchens.ValueMember = "KitchenId";
				cmbKitchens.DataSource = kitchenList;
				cmbKitchens.SelectedIndex = 0;
			}
			GetAllRecords();
			ReSetControls();
			UiCtrlGridBar1.txtGridTitle.Text = "Sales Status";
			grdAllRecords_SelectionChanged(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalesStatus_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				GetAllRecords();
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
			else
			{
				GetSaleItems();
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

	private void frmSalesStatus_KeyDown(object sender, KeyEventArgs e)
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
					Save();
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
					GetAllRecords();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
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

	private void OptPending_CheckedChanged(object sender, EventArgs e)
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

	private void dtpSalesDate_ValueChanged(object sender, EventArgs e)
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

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
