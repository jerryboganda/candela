using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class rptMaterialProjectionReport : Form, IGeneral
{
	private enum EnumGrdAllRecords
	{
		ProductCode,
		Category,
		SubCategory,
		ProductName,
		Color,
		Size,
		UOM,
		ProductItemId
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

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbWarehouse")]
	private ComboBox _cmbWarehouse;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	private NameValueCollection mobjControlList;

	private string strQry;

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

	internal virtual ComboBox cmbWarehouse
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbWarehouse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbWarehouse = value;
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

	public rptMaterialProjectionReport()
	{
		base.KeyDown += rptMaterialProjectionReport_KeyDown;
		base.Load += rptMaterialProjectionReport_Load;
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label5 = new System.Windows.Forms.Label();
		this.TabGT = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbWarehouse = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.TabPgResults = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel2.SuspendLayout();
		this.TabGT.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResults.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1026, 36);
		panel2.Size = size;
		this.Panel2.TabIndex = 17;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(4, 5);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(697, 24);
		label2.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "P-12 Material Projection Report";
		this.TabGT.Controls.Add(this.TabPgCriteria);
		this.TabGT.Controls.Add(this.TabPgResults);
		System.Windows.Forms.TabControl tabGT = this.TabGT;
		location = new System.Drawing.Point(-2, 36);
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
		size = new System.Drawing.Size(1028, 510);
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
		size = new System.Drawing.Size(1020, 484);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox2);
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
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(212, 26);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(62, 13);
		label4.Size = size;
		this.Label2.TabIndex = 78;
		this.Label2.Text = "Warehouse";
		this.cmbWarehouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbWarehouse.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbWarehouse;
		location = new System.Drawing.Point(282, 21);
		comboBox.Location = location;
		this.cmbWarehouse.Name = "cmbWarehouse";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbWarehouse;
		size = new System.Drawing.Size(189, 21);
		comboBox2.Size = size;
		this.cmbWarehouse.TabIndex = 77;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(14, 25);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label6.Size = size;
		this.Label1.TabIndex = 76;
		this.Label1.Text = "Date";
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 427);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFrom;
		location = new System.Drawing.Point(52, 22);
		dateTimePicker.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFrom;
		size = new System.Drawing.Size(131, 20);
		dateTimePicker2.Size = size;
		this.dtpFrom.TabIndex = 8;
		this.TabPgResults.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgResults = this.TabPgResults;
		location = new System.Drawing.Point(4, 22);
		tabPgResults.Location = location;
		this.TabPgResults.Name = "TabPgResults";
		System.Windows.Forms.TabPage tabPgResults2 = this.TabPgResults;
		margin = new System.Windows.Forms.Padding(3);
		tabPgResults2.Padding = margin;
		System.Windows.Forms.TabPage tabPgResults3 = this.TabPgResults;
		size = new System.Drawing.Size(1020, 484);
		tabPgResults3.Size = size;
		this.TabPgResults.TabIndex = 1;
		this.TabPgResults.Text = "Results";
		this.TabPgResults.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(1010, 520);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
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
		location = new System.Drawing.Point(-1, 546);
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
		this.GroupBox2.Controls.Add(this.ctrlProductSelection);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(6, 65);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(803, 356);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 79;
		this.GroupBox2.TabStop = false;
		this.GroupBox3.Controls.Add(this.cmbWarehouse);
		this.GroupBox3.Controls.Add(this.Label2);
		this.GroupBox3.Controls.Add(this.Label1);
		this.GroupBox3.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(6, 10);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(490, 59);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 80;
		this.GroupBox3.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(29, 27);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 312);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 75;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(14, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(982, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 35;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGT);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "rptMaterialProjectionReport";
		this.Text = "P-12 Material Projection Report";
		this.Panel2.ResumeLayout(false);
		this.TabGT.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResults.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Caption = "Product Code";
				grdAllRecords.RootTable.Columns[1].Caption = "Category";
				grdAllRecords.RootTable.Columns[2].Caption = "Sub Category";
				grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
				grdAllRecords.RootTable.Columns[4].Caption = "Color";
				grdAllRecords.RootTable.Columns[5].Caption = "Size";
				grdAllRecords.RootTable.Columns[6].Caption = "UOM";
				grdAllRecords.RootTable.Columns[7].Visible = false;
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 8;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DateTime minValue = DateTime.MinValue;
						minValue = Conversions.ToDate(grdAllRecords.RootTable.Columns[num2].Caption);
						grdAllRecords.RootTable.Columns[num2].Caption = minValue.ToString("dd-MMM-yyyy");
						grdAllRecords.RootTable.Columns[num2].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
						grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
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

	private void ShowResult()
	{
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				DataTable dataTable = new DataTable();
				StringBuilder stringBuilder = new StringBuilder();
				string dates = getDates();
				if (Operators.CompareString(dates, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					return;
				}
				SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.CommandText = "sp_stock";
				sqlCommand.Connection = connection;
				sqlCommand.CommandTimeout = 2000;
				sqlCommand.Parameters.Add("@todate", SqlDbType.DateTime);
				sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int);
				sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, 4000);
				sqlCommand.Parameters["@todate"].Value = Conversions.ToString(dtpFrom.Value.Date) + " 23:59:59";
				sqlCommand.Parameters["@ShopId"].Value = RuntimeHelpers.GetObjectValue(cmbWarehouse.SelectedValue);
				sqlCommand.Parameters["@StrCriteria"].Value = ctrlProductSelection.WhereString;
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				sqlDataAdapter.Fill(dataTable);
				sqlCommand.Dispose();
				sqlCommand = null;
				string text = "";
				string[] array = dates.Split(',');
				foreach (string text2 in array)
				{
					text = text + " isnull(" + text2 + ",0) as " + text2 + ",";
				}
				text = text.Remove(text.Length - 1);
				string text3 = " select convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + "')),'" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + "'),120) as dd ";
				int num = 1;
				int num2;
				int num3;
				do
				{
					text3 = text3 + " union select convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, '" + dtpFrom.Value.Date.AddDays(num * 7).ToString("yyyy-MM-dd") + "')),'" + dtpFrom.Value.Date.AddDays(num * 7).ToString("yyyy-MM-dd") + "'),120) as dd ";
					num++;
					num2 = num;
					num3 = 14;
				}
				while (num2 <= num3);
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" select product_code, Category,SubCategory,Item,Color,Size,UOM,itemId, " + text + " from ( Select tbldefproducts.product_code, isnull(tblDefCategory.field_name,'') as [Category],isnull(tbldefdefects.field_name,'') as [SubCategory],tbldefproducts.item_name as [Item], tbldefcombinitions.field_name as  ");
				stringBuilder.AppendLine(" [Color],tbldefsizes.field_name as [Size],isnull(cboProductLifeType.field_name,'') as [UOM],  tblproductitem.product_item_id as itemId, isnull(a.poqty,0) - isnull(b.woqty,0) as Qty,  case when deliverydate  is null then completiondate else deliverydate end as cDate ");
				stringBuilder.AppendLine(" from   tblproductitem cross join ( " + text3 + " ) as dates left outer join ");
				stringBuilder.AppendLine(" (select d.product_item_id,  SUM(d.po_qty * d.purchase_factor) as POQty,convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, p.delivery_date)), p.delivery_date),120) as  ");
				stringBuilder.AppendLine(" deliverydate from tblpurchaseorderdetail d inner join tblpurchaseorders p on p.po_id = d.po_id and p.shop_id = d.shop_id and p.userType = d.usertype ");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" where p.shop_id = ", cmbWarehouse.SelectedValue), " and p.po_status = 'Approved' and p.delivery_date between '"), dtpFrom.Value.Date.ToString("yyyy-MM-dd")), "' and '"), dtpFrom.Value.Date.AddDays(98.0).ToString("yyyy-MM-dd")), "' ")));
				stringBuilder.AppendLine("  group by d.product_item_id, convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, p.delivery_date)), p.delivery_date),120)) a on a.product_item_id = tblproductitem.product_item_id and a.deliverydate = dates.dd left outer join  ");
				stringBuilder.AppendLine(" (  select mc.itemid, isnull(SUM(mc.unitqty * q.quantity),0) as WOqty, convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, w.completiondate)), w.completiondate),120) as completiondate ");
				stringBuilder.AppendLine("  from tblmmwomaterialcost mc left outer join tblmmwoqtydetail q on q.colorid = mc.colorid and q.workorderid = mc.workorderid inner join tblmmworkordermaster w on w.workorderid = mc.workorderid ");
				stringBuilder.AppendLine(" where w.wostatus <> 'Closed' and w.completiondate between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + "' and '" + dtpFrom.Value.Date.AddDays(98.0).ToString("yyyy-MM-dd") + "' ");
				stringBuilder.AppendLine(" group by mc.itemid, convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, w.completiondate)), w.completiondate),120) ");
				stringBuilder.AppendLine(" ) b on tblproductitem.product_item_id = b.itemid and b.completiondate = dates.dd ");
				stringBuilder.AppendLine("  inner join tblDefProductPrice on tblDefProductPrice.product_item_id = tblproductitem.product_item_id ");
				stringBuilder.AppendLine(" inner join tbldefproducts on tbldefproducts.product_id = tblproductitem.product_id  ");
				stringBuilder.AppendLine(" left outer join tblDefCategory on tbldefproducts.category_id = tblDefCategory.Category_id and tbldefproducts.line_item_id = tblDefCategory.Line_item_id ");
				stringBuilder.AppendLine(" left outer join tbldefdefects on tbldefdefects.defect_id = tbldefproducts.subcategory_id and tbldefproducts.line_item_id = tblDefCategory.Line_item_id ");
				stringBuilder.AppendLine(" inner join tbldefsizes on tbldefsizes.size_id = tblproductitem.size_id and tbldefsizes.line_item_id = tbldefproducts.line_item_id ");
				stringBuilder.AppendLine(" inner join tbldefcombinitions on tbldefcombinitions.combinition_id = tblproductitem.combinition_id and tbldefcombinitions.line_item_id = tbldefproducts.line_item_id ");
				stringBuilder.AppendLine(" left outer join cboProductLifeType on cboProductLifeType.product_life_type_id = tbldefproducts.product_life_type where 1=1 and " + ctrlProductSelection.WhereString + " )  ");
				stringBuilder.AppendLine(" p pivot (max(Qty) for cDate in (" + dates + ")) as data ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable2 = new DALReports().GetDataTable(stringBuilder.ToString());
				if (dataTable2.Rows.Count > 0)
				{
					foreach (DataRow row in dataTable2.Rows)
					{
						if (dataTable.Rows.Count > 0)
						{
							foreach (DataRow row2 in dataTable.Rows)
							{
								if (!Operators.ConditionalCompareObjectEqual(row.ItemArray[7], row2["product_item_id"], TextCompare: false))
								{
									continue;
								}
								row[8] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row.ItemArray[8])) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(row2["ClosingStock"]));
								int num4 = dataTable2.Columns.Count - 1;
								int num5 = 9;
								while (true)
								{
									int num6 = num5;
									num3 = num4;
									if (num6 > num3)
									{
										break;
									}
									dataTable2.Rows[dataTable2.Rows.IndexOf(row)][num5] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row.ItemArray[num5])) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(row.ItemArray[num5 - 1]));
									num5++;
								}
							}
							continue;
						}
						int num7 = dataTable2.Columns.Count - 1;
						int num8 = 9;
						while (true)
						{
							int num9 = num8;
							num3 = num7;
							if (num9 > num3)
							{
								break;
							}
							dataTable2.Rows[dataTable2.Rows.IndexOf(row)][num8] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row.ItemArray[num8])) + Convert.ToDouble(RuntimeHelpers.GetObjectValue(row.ItemArray[num8 - 1]));
							num8++;
						}
					}
					grdAllRecords.DataSource = dataTable2;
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
				throw ex2;
			}
			finally
			{
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
	}

	private void rptMaterialProjectionReport_KeyDown(object sender, KeyEventArgs e)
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

	private void rptMaterialProjectionReport_Load(object sender, EventArgs e)
	{
		try
		{
			ctrlProductSelection.ConfigureControl();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtpFrom.MinDate = CBOCollectionDAL.GetServerDateTime().AddDays(-15.0);
			cmbWarehouse.DataSource = null;
			cmbWarehouse.DisplayMember = "Shop";
			cmbWarehouse.ValueMember = "Shop ID";
			DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			cmbWarehouse.DataSource = dataSource;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbWarehouse.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select warehouse.");
				return;
			}
			if (Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("Please select line item.");
				return;
			}
			ShowResult();
			string text = " WorkOrder Status Report";
			text = text + " - Ware house " + cmbWarehouse.Text + " ";
			text = text + " - Dated(" + Conversions.ToString(dtpFrom.Value.Date) + ")";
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

	private string getDates()
	{
		checked
		{
			try
			{
				string text = "";
				string text2 = " select '['+ convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + "')),'" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + "'),120) +']' as dd ";
				int num = 1;
				int num2;
				int num3;
				do
				{
					text2 = text2 + " union select '['+ convert(varchar(10), DATEADD(dd, 7-(DATEPART(dw, '" + dtpFrom.Value.Date.AddDays(num * 7).ToString("yyyy-MM-dd") + "')),'" + dtpFrom.Value.Date.AddDays(num * 7).ToString("yyyy-MM-dd") + "'),120) +']' as dd ";
					num++;
					num2 = num;
					num3 = 14;
				}
				while (num2 <= num3);
				DataTable dataTable = new DALReports().GetDataTable(text2);
				foreach (DataRow row in dataTable.Rows)
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						text = Conversions.ToString(row.ItemArray[0]);
					}
					else if (!text.Contains(Conversions.ToString(row.ItemArray[0])))
					{
						text = Conversions.ToString(Operators.AddObject(text + ",", row.ItemArray[0]));
					}
				}
				return text;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
}
