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
public class rptWorkInProcessQty : Form, IGeneral
{
	private enum EnumGrdAllRecords
	{
		Workorderid,
		CustOrderNo,
		WorkOrderNo,
		LineNo,
		ProductCode,
		ProductName,
		Color,
		Qty,
		MaterialIssueDate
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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtSnapshotdate")]
	private DateTimePicker _dtSnapshotdate;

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

	internal virtual DateTimePicker dtSnapshotdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtSnapshotdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtSnapshotdate = value;
		}
	}

	public rptWorkInProcessQty()
	{
		base.Load += rptWorkInProcessQty_Load;
		base.KeyDown += rptWorkInProcessQty_KeyDown;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.dtSnapshotdate = new System.Windows.Forms.DateTimePicker();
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
		this.TabPgResults.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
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
		this.Label5.Text = "P-08 Work In Process (Qty)";
		this.TabGT.Controls.Add(this.TabPgCriteria);
		this.TabGT.Controls.Add(this.TabPgResults);
		System.Windows.Forms.TabControl tabGT = this.TabGT;
		location = new System.Drawing.Point(1, 41);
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
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtSnapshotdate);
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
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(48, 26);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(78, 13);
		label4.Size = size;
		this.Label1.TabIndex = 22;
		this.Label1.Text = "Snapshot Date";
		this.dtSnapshotdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtSnapshotdate;
		location = new System.Drawing.Point(137, 23);
		dateTimePicker.Location = location;
		this.dtSnapshotdate.Name = "dtSnapshotdate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtSnapshotdate;
		size = new System.Drawing.Size(131, 20);
		dateTimePicker2.Size = size;
		this.dtSnapshotdate.TabIndex = 14;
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
		location = new System.Drawing.Point(1, 551);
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGT);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "rptWorkInProcessQty";
		this.Text = "P-08 Work In Process (Qty)";
		this.Panel2.ResumeLayout(false);
		this.TabGT.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabPgResults.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private string GetDepartments(string number)
	{
		try
		{
			string text = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Select distinct STUFF((Select ','+D.DeptName+'" + number + "' from  tblmmDefDepartment D ");
			stringBuilder.AppendLine(" order by D.DeptName  FOR XML PATH('')),1,1,'') As DeptNames  ");
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null));
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				return "";
			}
			return Convert.ToString(RuntimeHelpers.GetObjectValue(objectValue));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetDepartmentsWithBrackets(string number)
	{
		try
		{
			string text = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Select distinct STUFF((Select ',['+D.DeptName+'" + number + "]' from  tblmmDefDepartment D ");
			stringBuilder.AppendLine(" order by D.DeptName  FOR XML PATH('')),1,1,'') As DeptNames  ");
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null));
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				return "";
			}
			return Convert.ToString(RuntimeHelpers.GetObjectValue(objectValue));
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
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				string departments = GetDepartments("0");
				string departments2 = GetDepartments("1");
				string departments3 = GetDepartments("2");
				string departmentsWithBrackets = GetDepartmentsWithBrackets("0");
				string departmentsWithBrackets2 = GetDepartmentsWithBrackets("1");
				string departmentsWithBrackets3 = GetDepartmentsWithBrackets("2");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(" select WorkOrderId, refNo as [Customer Order #],WONO as [Work Order #],productionlinename as [Line #],product_code as [Item Code],item_name [Item Name],color as [Color],woqty [Qty],  firstMaterialIssueDate as [Material Issue Date], ActualCompletionDate ");
				int num = departments.Split(',').Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					stringBuilder.AppendLine(" ,isnull(SUM([" + departments.Split(',')[num2] + "]),0) as [" + departments.Split(',')[num2].Remove(departments.Split(',')[num2].Length - 1) + " Out Put],isnull(MAX([" + departments2.Split(',')[num2] + "]),0) as [" + departments2.Split(',')[num2].Remove(departments2.Split(',')[num2].Length - 1) + " Under Process],MAX([" + departments3.Split(',')[num2] + "]) as [" + departments3.Split(',')[num2].Remove(departments3.Split(',')[num2].Length - 1) + " Comp. Date] ");
					num2++;
				}
				stringBuilder.AppendLine("  from ( select a.WorkOrderId, m.RefNo, m.WONoPrefix + '' + CONVERT(nvarchar, m.WONo) as WONO,l.ProductionLineName,p.Product_code, p.item_name,  ");
				stringBuilder.AppendLine(" (Select  STUFF((select distinct ','+field_name from( select  c.field_name from tblmmWOQtyDetail q  inner join tblmmworkordermaster iw on  ");
				stringBuilder.AppendLine(" m.workorderid = q.workorderid inner join tbldefproducts p on p.product_id = m.productid inner join tbldefcombinitions c on q.colorid =  ");
				stringBuilder.AppendLine(" c.combinition_id and c.line_item_id = p.line_item_id where iw.workorderid = m.workorderid ) a FOR XML PATH('')),1,1,'') As clr) as color, m.WOQty, ");
				stringBuilder.AppendLine(" m.ActualCompletionDate, m.FirstMaterialIssueDate, a.DeptId,dp.deptName+'0' as deptName0,dp.deptName+'1' as DeptName1,dp.deptName+'2' as deptName2, ");
				stringBuilder.AppendLine(" sum(InQty) as ReceiveQty, Sum(OutQty) as [DispatchedQty], sum(InQty) - Sum(OutQty) - sum(Wastage) [UnderProcess], case when sum(InQty) - Sum(OutQty) ");
				stringBuilder.AppendLine(" - sum(Wastage) > 0 then null else case when max(a.CompletionDate) > '" + Conversions.ToString(dtSnapshotdate.Value.Date.AddDays(1.0)) + "' then null else max(a.CompletionDate) end end as CompletionDate   from ( select  wo.WorkOrderId, D.deptId, D.DeptName [DeptName],SUM(GT.[Color Qty]) [InQty], 0 as OutQty,0 as [Wastage], gt.CompletionDate ");
				stringBuilder.AppendLine(" from tblmmWorkOrderMaster as WO inner join (select distinct gt.workorderid,gt.receivedeptid,sum(GTD.QtyTOTransfer) [Color Qty], gt.CompletionDate from  tblmmGoodsTransfer as gt ");
				stringBuilder.AppendLine(" inner join tblmmGoodsTransferDetail as gtd on gt.GTNId = gtd.GTNId where TransferDate < '" + Conversions.ToString(dtSnapshotdate.Value.Date.AddDays(1.0)) + "' and GT.GTNStatus = 'Receive' group by gt.receivedeptid,GT.WorkOrderId, gt.CompletionDate) as GT ON WO.WorkOrderId = GT.WorkOrderId ");
				stringBuilder.AppendLine(" and (wo.WOStatus = 'In Process' OR wo.ActualCompletionDate > '" + Conversions.ToString(dtSnapshotdate.Value.Date) + "') inner join tblmmDefDepartment as D on GT.ReceiveDeptId = D.DeptId group by D.DeptName, D.DeptId, wo.WorkOrderId, gt.CompletionDate union ");
				stringBuilder.AppendLine(" select wo.WorkOrderId, D.DeptId, D.DeptName [Deptname],0 as InQty,sum(GTD.QtyToTransfer) [OutQty],0 as [Wastage], gt.CompletionDate from tblmmWorkOrderMaster as WO ");
				stringBuilder.AppendLine(" INNER JOIN tblmmWOQtyDetail AS WQ ON WO.WorkOrderId = WQ.WorkOrderId inner join tblmmGoodsTransfer as GT ON WO.WorkOrderId = GT.WorkOrderId ");
				stringBuilder.AppendLine(" inner Join tblmmGoodsTransferDetail GTD On GT.GTNId = GTD.GTNID AND GTD.ColorId = WQ.ColorId and GTD.SizeId = WQ.SizeId AND WQ.ProductItemId = GTD.ProductItemId inner join tblmmDefDepartment as D on GT.DispatchDeptId = D.DeptId ");
				stringBuilder.AppendLine(" where GT.TransferDate < '" + Conversions.ToString(dtSnapshotdate.Value.Date.AddDays(1.0)) + "'  and  GT.DispatchDeptId <> 0 and (wo.WOStatus = 'In Process' OR wo.ActualCompletionDate > '" + Conversions.ToString(dtSnapshotdate.Value.Date) + "') group by D.DeptName, D.DeptId, wo.WorkOrderId, gt.CompletionDate union ");
				stringBuilder.AppendLine(" select wo.WorkOrderId, D.DeptId,  D.DeptName,0 as InQty, 0 as OutQty, isnull(sum(gt.Wastage),0) as [Wastage], gt.CompletionDate from tblmmWorkOrderMaster as WO inner join ( ");
				stringBuilder.AppendLine(" select gt.WorkOrderId,gt.DispatchDeptId, isnull(SUM(gw.WastageQty),0) as [Wastage], gt.CompletionDate from tblmmGoodsTransfer as gt inner join tblmmGoodsWastage as gw on gw.GTNId = gt.GTNId  ");
				stringBuilder.AppendLine(" where  GT.TransferDate < '" + Conversions.ToString(dtSnapshotdate.Value.Date.AddDays(1.0)) + "' and  GT.GTNStatus = 'Receive' group by gt.WorkOrderId,gt.DispatchDeptId, gt.CompletionDate ) as GT ON WO.WorkOrderId = GT.WorkOrderId and (wo.WOStatus = 'In Process' OR wo.ActualCompletionDate > '" + Conversions.ToString(dtSnapshotdate.Value.Date) + "') ");
				stringBuilder.AppendLine(" inner join tblmmDefDepartment as D on GT.DispatchDeptId = D.DeptId group by D.DeptName, D.DeptId, wo.WorkOrderId, gt.CompletionDate ) a inner join tblmmWorkOrderMaster m on a.WorkOrderId = m.WorkOrderId ");
				stringBuilder.AppendLine(" inner join tblmmDefProductionLine l on l.ProductionLineId = m.ProductionLineId ");
				stringBuilder.AppendLine(" inner join tblDefProducts p on p.product_id = m.ProductId ");
				stringBuilder.AppendLine(" inner join tblmmDefDepartment dp on dp.DeptId = a.DeptId group by a.WorkOrderId, a.DeptId, m.RefNo, m.WONoPrefix,m.WONo, l.ProductionLineName, p.Product_code, p.item_name, m.WorkOrderId, m.ProductId, m.WOQty, m.ActualCompletionDate, m.FirstMaterialIssueDate, dp.DeptName ");
				stringBuilder.AppendLine(") as p  ");
				stringBuilder.AppendLine(" Pivot (sum(DispatchedQty) for deptName0 in (" + departmentsWithBrackets + ")) as pivot1 ");
				stringBuilder.AppendLine(" pivot (sum(UnderProcess) for deptName1 in (" + departmentsWithBrackets2 + ")) as pivot2 ");
				stringBuilder.AppendLine(" pivot (MIN(completiondate) for deptName2 in (" + departmentsWithBrackets3 + ")) as pivot3 ");
				stringBuilder.AppendLine(" Group by refNo,WONO,productionlinename,product_code,item_name,woqty,firstMaterialIssueDate, color, ActualCompletionDate, WorkOrderId ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				if (dataTable.Rows.Count > 0)
				{
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Work In Process Report (Qty) ( {0} )", dtSnapshotdate.Value.ToString("dd/MMM/yyyy"));
					grdAllRecords.DataSource = null;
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
				throw ex2;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				Cursor = Cursors.Default;
			}
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.HeaderLines = 2;
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 9;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (grdAllRecords.RootTable.Columns[num2].Caption.Contains("Date"))
					{
						grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					}
					else
					{
						grdAllRecords.RootTable.Columns[num2].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
						grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
						grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
						grdAllRecords.RootTable.Columns[num2].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
					}
					num2++;
				}
				grdAllRecords.RootTable.Groups.Clear();
				GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup);
				grdAllRecords.RootTable.Columns[1].HideWhenGrouped = InheritableBoolean.False;
				grdAllRecords.GroupByBoxVisible = false;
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
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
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

	private void rptWorkInProcessQty_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtSnapshotdate))
			{
				dtSnapshotdate.Value = CBOCollectionDAL.GetServerDateTime();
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

	private void rptWorkInProcessQty_KeyDown(object sender, KeyEventArgs e)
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
