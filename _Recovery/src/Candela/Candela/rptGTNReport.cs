using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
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
public class rptGTNReport : Form, IGeneral
{
	private enum EnumGrdAllRecords
	{
		WorkOrderNo,
		WoQty,
		WoStatus
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGT")]
	private TabControl _TabGT;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("TabPgResults")]
	private TabPage _TabPgResults;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cboLineItems")]
	private ComboBox _cboLineItems;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("chkDate")]
	private CheckBox _chkDate;

	private NameValueCollection mobjControlList;

	private string strQry;

	private int intQtyRound;

	private int intValueRound;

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

	internal virtual ComboBox cboLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboLineItems = value;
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

	internal virtual CheckBox chkDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDate_CheckedChanged;
			if (_chkDate != null)
			{
				_chkDate.CheckedChanged -= value2;
			}
			_chkDate = value;
			if (_chkDate != null)
			{
				_chkDate.CheckedChanged += value2;
			}
		}
	}

	public rptGTNReport()
	{
		base.Load += rptGTNReport_Load;
		base.KeyDown += rptGTNReport_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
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
		this.TabGT = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.cboLineItems = new System.Windows.Forms.ComboBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkDate = new System.Windows.Forms.CheckBox();
		this.lblToDate = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label5 = new System.Windows.Forms.Label();
		this.TabGT.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.TabPgResults.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabGT.Controls.Add(this.TabPgCriteria);
		this.TabGT.Controls.Add(this.TabPgResults);
		System.Windows.Forms.TabControl tabGT = this.TabGT;
		System.Drawing.Point location = new System.Drawing.Point(-4, 33);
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
		System.Drawing.Size size = new System.Drawing.Size(1028, 519);
		tabGT4.Size = size;
		this.TabGT.TabIndex = 1;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 493);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1009, 486);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.cboLineItems);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(6, 88);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(316, 57);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 14;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Line Item Selection ";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(6, 24);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(55, 13);
		label2.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "Line Items";
		this.cboLineItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboLineItems.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboLineItems;
		location = new System.Drawing.Point(71, 21);
		comboBox.Location = location;
		this.cboLineItems.Name = "cboLineItems";
		System.Windows.Forms.ComboBox comboBox2 = this.cboLineItems;
		size = new System.Drawing.Size(229, 21);
		comboBox2.Size = size;
		this.cboLineItems.TabIndex = 6;
		this.GroupBox6.Controls.Add(this.chkDate);
		this.GroupBox6.Controls.Add(this.lblToDate);
		this.GroupBox6.Controls.Add(this.dtpTo);
		this.GroupBox6.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox6;
		location = new System.Drawing.Point(6, 19);
		groupBox5.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox6;
		size = new System.Drawing.Size(316, 57);
		groupBox6.Size = size;
		this.GroupBox6.TabIndex = 7;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Date Range";
		this.chkDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDate;
		location = new System.Drawing.Point(9, 23);
		checkBox.Location = location;
		this.chkDate.Name = "chkDate";
		this.chkDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.CheckBox checkBox2 = this.chkDate;
		size = new System.Drawing.Size(49, 17);
		checkBox2.Size = size;
		this.chkDate.TabIndex = 15;
		this.chkDate.Text = "Date";
		this.chkDate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblToDate;
		location = new System.Drawing.Point(172, 24);
		label3.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label4 = this.lblToDate;
		size = new System.Drawing.Size(10, 15);
		label4.Size = size;
		this.lblToDate.TabIndex = 34;
		this.lblToDate.Text = "-";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(187, 22);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 10;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(69, 22);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 8;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(771, 442);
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
		size = new System.Drawing.Size(1020, 493);
		tabPgResults3.Size = size;
		this.TabPgResults.TabIndex = 1;
		this.TabPgResults.Text = "Results";
		this.TabPgResults.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox8.Size = size;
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
		size = new System.Drawing.Size(1001, 443);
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(-5, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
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
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(-3, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1026, 26);
		panel5.Size = size;
		this.Panel2.TabIndex = 16;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label5;
		location = new System.Drawing.Point(4, 2);
		label5.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label6 = this.Label5;
		size = new System.Drawing.Size(697, 24);
		label6.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "P-01 Workorder Status";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGT);
		this.KeyPreview = true;
		this.Name = "rptGTNReport";
		this.Text = "P-01 Workorder Status";
		this.TabGT.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.TabPgResults.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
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
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].FormatString = "";
					if (!((num2 == 0) | (num2 == 2) | (num2 == 1)))
					{
						grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					}
					num2++;
				}
				grdAllRecords.RootTable.Columns[1].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[1].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				grdAllRecords.RootTable.Columns[1].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
			DataTable all = new LineItemDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow["Line Item ID"] = 0;
			dataRow["Line Item Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboLineItems.DisplayMember = "Line Item Name";
			cboLineItems.ValueMember = "Line Item ID";
			cboLineItems.DataSource = all;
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

	private void ShowResult()
	{
		try
		{
			string departments = GetDepartments();
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			ModUtlVariables.gstrSelectedAttribute = "";
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			stringBuilder.AppendLine(" Select *  from (Select  WO.WONOPrefix+''+Convert(nvarchar,WO.WONO) [Workorder No], ");
			stringBuilder.AppendLine("SUM(WOQ.Quantity) [WO Qty], Case When GT.isBPair = 1 THen 'B-Pair' Else  dpt.DeptName End As [DeptName], (Select Sum ");
			stringBuilder.AppendLine(" (D.QtyToTransfer) from tblmmGoodsTransferDetail D Inner join tblmmGoodsTransfer M on M.GTNID = D.GTNId where ");
			stringBuilder.AppendLine("D.GTNId = GT.GTNId and M.WorkOrderId = Wo.WorkOrderId And M.DispatchDeptId = GT.DispatchDeptId) [Dept Qty], Wo.WoStatus [Status], ");
			stringBuilder.AppendLine("(select sum(wastageQty) from tblmmgoodswastage as a inner join tblmmgoodstransfer as b on a.gtnid=b.gtnid where b.workorderid=wo.workorderid) [Wastage Qty]");
			stringBuilder.AppendLine("from tblmmWorkOrderMaster WO Inner join tblmmWOQtyDetail WOQ on Wo.WorkOrderId =  WOQ.WorkOrderId ");
			stringBuilder.AppendLine("Inner join tblmmGoodsTransfer GT on GT.WorkOrderId = Wo.WorkorderId");
			stringBuilder.AppendLine("inner join tblmmDefDepartment Dpt On Dpt.DeptId = GT.DispatchDeptId");
			stringBuilder.AppendLine("left outer join tblDefShops Sh on Sh.Shop_id = GT.WareHouseId Where 1=1");
			if (chkDate.Checked)
			{
				stringBuilder.AppendLine(" AND Wo.EnteredDate Between '" + Conversions.ToString(dtpFrom.Value.Date) + " 00:00:01 ' AND '" + Conversions.ToString(dtpTo.Value.Date) + " 23:59:59 ' ");
			}
			if (cboLineItems.SelectedIndex > 0)
			{
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" AND Wo.LineItemId = ", cboLineItems.SelectedValue), " ")));
			}
			stringBuilder.AppendLine("Group By WO.WONOPrefix, WO.WONO, Wo.WorkOrderID, GT.DispatchDeptId, GT.GTNId, dpt.DeptName, ");
			stringBuilder.AppendLine("GT.isBPair, Wo.WoStatus) d ");
			stringBuilder.AppendLine("Pivot");
			stringBuilder.AppendLine("(SUM([Dept Qty]) for [DeptName] in (" + departments + ")) p ");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabGT.SelectTab(TabPgResults);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private string GetDepartments()
	{
		try
		{
			string text = "";
			string text2 = "Select STUFF((Select ','+D.DeptName from tblmmGoodsTransfer GT Inner join tblmmDefDepartment D on D.DeptId = GT.DispatchDeptId  Order by D.SortOrder FOR XML PATH('')),1,1,'') As DeptNames  ";
			text = Conversions.ToString(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text2.ToString(), null));
			string[] source = text.Split(',');
			string[] array = source.Distinct().ToArray();
			string text3 = "";
			string[] array2 = array;
			foreach (string text4 in array2)
			{
				text3 = text3 + "\"" + text4 + "\",";
			}
			text3 = text3.Substring(0, checked(text3.Length - 1));
			return text3 + ",[B-Pair]";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
			string text = " WorkOrder Status Report";
			if (chkDate.Checked)
			{
				text = text + " Dated(" + Conversions.ToString(dtpFrom.Value.Date) + " To " + Conversions.ToString(dtpTo.Value.Date) + ")";
			}
			if (cboLineItems.SelectedIndex > 0)
			{
				text = cboLineItems.Text + text;
			}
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

	private void rptGTNReport_Load(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtpFrom.Enabled = chkDate.Checked;
			dtpTo.Enabled = chkDate.Checked;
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

	private void chkDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			dtpFrom.Enabled = chkDate.Checked;
			dtpTo.Enabled = chkDate.Checked;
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
		Close();
	}

	private void rptGTNReport_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.X))
		{
			Close();
		}
	}
}
