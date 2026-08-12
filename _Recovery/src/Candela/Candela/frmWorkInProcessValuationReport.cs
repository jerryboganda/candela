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
public class frmWorkInProcessValuationReport : Form, IGeneral
{
	private enum EnumGrdAllRecords
	{
		WorkOrderNo,
		WorkOrderId,
		ProductCode,
		ProductName,
		Color,
		ActualClosureDate,
		Qty,
		QtyInProcess
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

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

	private NameValueCollection mobjControlList;

	private string strQry;

	private int intQtyRound;

	private int intValueRound;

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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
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

	public frmWorkInProcessValuationReport()
	{
		base.KeyDown += frmWorkInProcessValuationReport_KeyDown;
		base.Load += frmWorkInProcessValuationReport_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		this.lblTitle = new System.Windows.Forms.Label();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.TabPage2 = new System.Windows.Forms.TabPage();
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
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(1016, 33);
		label2.Size = size;
		this.lblTitle.TabIndex = 1;
		this.lblTitle.Text = "P-09 Work In Process Report - Valuation";
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(4, 36);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1021, 517);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 2;
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1013, 491);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1001, 483);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(762, 441);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 36);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpToDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(6, 19);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(258, 64);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 23);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(57, 23);
		label4.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "To Date:";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(78, 23);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(159, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.TabPage2.BackColor = System.Drawing.SystemColors.Control;
		this.TabPage2.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(1013, 491);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Result";
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(6, 3);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(1001, 486);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 12;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(989, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 11;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><FormatStyles Collection=\"true\" ElementName=\"Style\"><Style0 ID=\"FS\"><ForeColor>Red</ForeColor><Key>FS</Key></Style0></FormatStyles></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(989, 427);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 10;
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
		location = new System.Drawing.Point(5, 552);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1014, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 29;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(959, 1);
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
		location = new System.Drawing.Point(3, 0);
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
		location = new System.Drawing.Point(57, 0);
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
		location = new System.Drawing.Point(111, 0);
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
		location = new System.Drawing.Point(165, 1);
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
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.lblTitle);
		this.KeyPreview = true;
		this.Name = "frmWorkInProcessValuationReport";
		this.Text = "P-09 Work In Process Report - Valuation";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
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
				grdAllRecords.RootTable.Columns[0].Caption = "Work Order No.";
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[4].Caption = "Color";
				grdAllRecords.RootTable.Columns[6].Caption = "Quantity";
				grdAllRecords.RootTable.Columns[6].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				int num = grdAllRecords.RootTable.Columns.Count - 1;
				int num2 = 7;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].FormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "####,####,###0", "####,####,###0." + new string('0', intQtyRound))));
					grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num2].TotalFormatString = Strings.Format(Math.Round(0m, intQtyRound), Conversions.ToString(Interaction.IIf(intQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', intQtyRound))));
					num2++;
				}
				UiCtrlGridBar1.txtGridTitle.Text = "P-09 Work In Process Report - Valuation To: " + dtpToDate.Value.ToString("dd-MMM-yyyy");
				grdAllRecords.RootTable.HeaderLines = 2;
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
		checked
		{
			try
			{
				string departments = GetDepartments();
				if (Operators.CompareString(departments, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				ModUtlVariables.gstrSelectedAttribute = "";
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				stringBuilder.AppendLine("Select * from ( SELECT     WO.WONoPrefix + '' + CONVERT(nvarchar, WO.WONo) AS [Work Order #], Q.WorkOrderId, ");
				stringBuilder.AppendLine("P.Product_code as [Item Code], ");
				stringBuilder.AppendLine("P.item_name as [Item Description], C.field_name as [Color],D.DeptName, WO.ActualCompletionDate as [Actual Closure Date], Q.Qty,  ");
				stringBuilder.AppendLine(" Q.Qty - Q.TransferredQty as [Qty In Process] , case when Q.TransferredQty > 0 then (Q.Qty - Q.TransferredQty) * (ISNULL(MC.MaterialCost, 0)/Q.Qty) else ISNULL(MC.MaterialCost, 0) end AS Cost FROM ( ");
				stringBuilder.AppendLine(" SELECT     W.WorkOrderid, Q.ColorId, SUM(Q.Quantity) AS Qty , isnull(WHQty.TransferredQty,0) as TransferredQty ");
				stringBuilder.AppendLine(" FROM         tblmmWorkOrderMaster AS W INNER JOIN tblmmWOQtyDetail AS Q ON Q.WorkOrderId = W.WorkOrderId  ");
				stringBuilder.AppendLine(" left outer join ( select G.WorkOrderId, GD.ColorId, sum(GD.QtyToTransfer) as [TransferredQty] from tblmmGoodsTransfer G inner join tblmmGoodsTransferDetail GD on G.GTNId = GD.GTNId ");
				stringBuilder.AppendLine(" where WareHouseId > 0 and G.TransferDate < '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' group by G.WorkOrderId, GD.ColorId ) as WHQty on WHQty.WorkOrderId = w.WorkOrderId and WHQty.ColorId = Q.ColorId ");
				stringBuilder.AppendLine(" GROUP BY W.WorkOrderid, Q.ColorId, WHQty.TransferredQty ) AS Q  ");
				stringBuilder.AppendLine("INNER JOIN tblmmWorkOrderMaster AS WO ON WO.WorkOrderId = Q.WorkOrderId ");
				stringBuilder.AppendLine("INNER Join tblDefProducts AS P ON P.product_id = WO.ProductId ");
				stringBuilder.AppendLine("INNER JOIN tblDefCombinitions AS C ON C.combinition_id = Q.ColorId And C.Line_item_id = P.Line_Item_id ");
				stringBuilder.AppendLine("INNER JOIN (Select WorkOrderId, ColorId, DeptId, isnull(sum(MaterialCost),0) as MaterialCost ");
				stringBuilder.AppendLine("from (SELECT     N.WorkOrderId,M.MATERIALiSSUEDETAILID, M.ColorId, M.DeptId, (M.UnitCost * M.IssueQty) AS MaterialCost ");
				stringBuilder.AppendLine("FROM          tblmmMaterialIssueMaster as N LEFT outer join tblmmMaterialIssueDetail AS M on N.MaterialIssueId= M.MaterialIssueId ");
				stringBuilder.AppendLine("inner join tblmmWorkOrderMaster AS WO on wo.WorkOrderId = N.WorkOrderId ");
				stringBuilder.AppendLine("WHERE M.DeptId > 0 and N.IssueDate < '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' ");
				stringBuilder.AppendLine("GROUP BY M.ColorId, M.UnitCost, M.UnitQty, M.DeptId, N.WorkOrderId,M.MATERIALiSSUEDETAILID,M.IssueQty Union All ");
				stringBuilder.AppendLine("SELECT     G.WorkOrderId,m.MaterialIssueDetailId,GD.ColorId,O.DeptId, 0 AS MaterialCost ");
				stringBuilder.AppendLine("from tblmmGoodsTransfer AS G inner   join tblmmGoodsTransferDetail AS GD ON G.GTNID = GD.GTNID ");
				stringBuilder.AppendLine("INNER JOIN tblmmWoOperationCost AS O ON G.WorkOrderId = O.WorkOrderId AND GD.ColorId = O.ColorId and G.DispatchDeptId = O.DeptId ");
				stringBuilder.AppendLine("inner JOIN tblmmMaterialIssueMaster as N ON n.WorkOrderId = G.WorkOrderId ");
				stringBuilder.AppendLine("LEFT OUTER join tblmmMaterialIssueDetail AS M on N.MaterialIssueId= M.MaterialIssueId ");
				stringBuilder.AppendLine("WHERE  G.GTNstatus = 'Receive' and G.TransferDate < '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' ");
				stringBuilder.AppendLine("GROUP BY G.WorkOrderId,GD.ColorId,O.DEPTID,m.MaterialIssueDetailId) a where 1=1  ");
				stringBuilder.AppendLine("Group by WorkOrderId, ColorId, DeptId) MC ON MC.WorkOrderId = Q.WorkOrderId AND MC.ColorId = Q.ColorId ");
				stringBuilder.AppendLine("INNER JOIN tblmmDefDepartment AS D ON D.DeptId = MC.DeptId ");
				stringBuilder.AppendLine("where (WO.WOStatus = 'In Process' or WO.ActualCompletionDate > '" + Conversions.ToString(dtpToDate.Value.Date) + "') ");
				stringBuilder.AppendLine("GROUP BY Q.WorkOrderId, WO.WONoPrefix, WO.WONo, P.Product_code, P.item_name, C.field_name, D.DeptName,Q.Qty, ");
				stringBuilder.AppendLine("MC.MaterialCost,WO.WOStatus,WO.ActualCompletionDate, TransferredQty ) a pivot (Max(Cost) for DeptName in (" + departments + ") ) as p order by workorderid desc ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					DataColumn dataColumn = new DataColumn();
					dataColumn.DataType = typeof(double);
					dataColumn.ColumnName = "Total Material Cost";
					dataColumn.Caption = "Total Cost (Material)";
					dataTable.Columns.Add(dataColumn);
					dataTable.AcceptChanges();
					int count = dataTable.Columns.Count;
					foreach (DataRow row in dataTable.Rows)
					{
						double num = 0.0;
						int num2 = count - 1;
						int num3 = 8;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 > num5)
							{
								break;
							}
							row[num3] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[num3])), 0, RuntimeHelpers.GetObjectValue(row[num3])));
							num += Convert.ToDouble(RuntimeHelpers.GetObjectValue(row[num3]));
							num3++;
						}
						row["Total Material Cost"] = num;
					}
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder2.AppendLine("Select * from ( SELECT     WO.WONoPrefix + '' + CONVERT(nvarchar, WO.WONo) AS [Work Order #], Q.WorkOrderId, ");
				stringBuilder2.AppendLine("P.Product_code as [Item Code], P.item_name as [Item Description], C.field_name as [Color],D.DeptName, WO.ActualCompletionDate as [Actual Closure Date], Q.Qty,  ");
				stringBuilder2.AppendLine("ISNULL(MC.OperationalCost, 0) AS Cost FROM         (SELECT     W.WorkOrderid, Q.ColorId, SUM(Q.Quantity) AS Qty ");
				stringBuilder2.AppendLine("FROM         tblmmWorkOrderMaster AS W INNER JOIN tblmmWOQtyDetail AS Q ON Q.WorkOrderId = W.WorkOrderId ");
				stringBuilder2.AppendLine("GROUP BY W.WorkOrderid, Q.ColorId) AS Q ");
				stringBuilder2.AppendLine("INNER JOIN tblmmWorkOrderMaster AS WO ON WO.WorkOrderId = Q.WorkOrderId ");
				stringBuilder2.AppendLine("INNER Join tblDefProducts AS P ON P.product_id = WO.ProductId ");
				stringBuilder2.AppendLine("INNER JOIN tblDefCombinitions AS C ON C.combinition_id = Q.ColorId And C.Line_item_id = P.Line_Item_id ");
				stringBuilder2.AppendLine("INNER JOIN (Select WorkOrderId, ColorId, DeptId, max(OperationalCost) as OperationalCost ");
				stringBuilder2.AppendLine("from (SELECT     N.WorkOrderId,M.MATERIALiSSUEDETAILID, M.ColorId, M.DeptId, 0 AS OperationalCost ");
				stringBuilder2.AppendLine("FROM          tblmmMaterialIssueMaster as N LEFT outer join tblmmMaterialIssueDetail AS M on N.MaterialIssueId= M.MaterialIssueId ");
				stringBuilder2.AppendLine("inner join tblmmWorkOrderMaster AS WO on wo.WorkOrderId = N.WorkOrderId ");
				stringBuilder2.AppendLine("WHERE M.DeptId > 0 ");
				stringBuilder2.AppendLine("and N.IssueDate < '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' ");
				stringBuilder2.AppendLine("GROUP BY M.ColorId, M.UnitCost, M.UnitQty, M.DeptId, N.WorkOrderId,M.MATERIALiSSUEDETAILID,M.IssueQty ");
				stringBuilder2.AppendLine("Union All ");
				stringBuilder2.AppendLine("SELECT     G.WorkOrderId,m.MaterialIssueDetailId,GD.ColorId,O.DeptId, sum(GD.QtyToTransfer*O.Rate) AS OperationalCost");
				stringBuilder2.AppendLine("from tblmmGoodsTransfer AS G ");
				stringBuilder2.AppendLine("inner   join tblmmGoodsTransferDetail AS GD ON G.GTNID = GD.GTNID ");
				stringBuilder2.AppendLine("INNER JOIN tblmmWoOperationCost AS O ON G.WorkOrderId = O.WorkOrderId AND GD.ColorId = O.ColorId and G.DispatchDeptId = O.DeptId ");
				stringBuilder2.AppendLine("inner JOIN tblmmMaterialIssueMaster as N ON n.WorkOrderId = G.WorkOrderId ");
				stringBuilder2.AppendLine("LEFT OUTER join tblmmMaterialIssueDetail AS M on N.MaterialIssueId= M.MaterialIssueId ");
				stringBuilder2.AppendLine("WHERE  G.GTNstatus = 'Receive' and G.TransferDate < '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' ");
				stringBuilder2.AppendLine("GROUP BY G.WorkOrderId,GD.ColorId,O.DEPTID,m.MaterialIssueDetailId ) a where 1=1 ");
				stringBuilder2.AppendLine("Group by WorkOrderId, ColorId, DeptId) MC ON MC.WorkOrderId = Q.WorkOrderId AND MC.ColorId = Q.ColorId ");
				stringBuilder2.AppendLine("INNER JOIN tblmmDefDepartment AS D ON D.DeptId = MC.DeptId ");
				stringBuilder2.AppendLine("where (WO.WOStatus = 'In Process' or WO.ActualCompletionDate > '" + Conversions.ToString(dtpToDate.Value.Date) + "') ");
				stringBuilder2.AppendLine("GROUP BY Q.WorkOrderId, WO.WONoPrefix, WO.WONo, P.Product_code, P.item_name, C.field_name, D.DeptName,Q.Qty, ");
				stringBuilder2.AppendLine("MC.OperationalCost,WO.WOStatus,WO.ActualCompletionDate ) a pivot (Max(Cost) for DeptName in (" + departments + ") ) as p order by workorderid desc ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				if (dataTable2 != null && dataTable2.Rows.Count > 0)
				{
					DataColumn dataColumn2 = new DataColumn();
					dataColumn2.DataType = typeof(double);
					dataColumn2.ColumnName = "Total Cost";
					dataColumn2.Caption = "Total Cost (Operational)";
					dataTable2.Columns.Add(dataColumn2);
					dataTable2.AcceptChanges();
					int count2 = dataTable2.Columns.Count;
					foreach (DataRow row2 in dataTable2.Rows)
					{
						double num6 = 0.0;
						int num7 = count2 - 1;
						int num8 = 7;
						while (true)
						{
							int num9 = num8;
							int num5 = num7;
							if (num9 > num5)
							{
								break;
							}
							row2[num8] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2[num8])), 0, RuntimeHelpers.GetObjectValue(row2[num8])));
							num6 += Convert.ToDouble(RuntimeHelpers.GetObjectValue(row2[num8]));
							num8++;
						}
						row2["Total Cost"] = num6;
					}
				}
				if ((dataTable.Rows.Count < 0 && dataTable2.Rows.Count < 0) ? true : false)
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					return;
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				int count3 = dataTable.Columns.Count;
				int count4 = dataTable2.Columns.Count;
				int num10 = count3 - 1;
				int num11 = 8;
				while (true)
				{
					int num12 = num11;
					int num5 = num10;
					if (num12 > num5)
					{
						break;
					}
					dataTable.Columns[num11].ColumnName = dataTable.Columns[num11].ColumnName + " (Material) ";
					num11++;
				}
				int num13 = count4 - 1;
				int num14 = 8;
				while (true)
				{
					int num15 = num14;
					int num5 = num13;
					if (num15 > num5)
					{
						break;
					}
					dataTable2.Columns[num14].ColumnName = dataTable2.Columns[num14].ColumnName + " (Operational) ";
					DataColumn dataColumn3 = new DataColumn();
					dataColumn3.DataType = typeof(double);
					dataColumn3.ColumnName = dataTable2.Columns[num14].ColumnName;
					dataTable.Columns.Add(dataColumn3);
					num14++;
				}
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				dataColumn4.ColumnName = "Grand Total";
				dataTable.Columns.Add(dataColumn4);
				object value = count3;
				double num16 = 0.0;
				object obj = dataTable.Columns.Count - 1;
				double num17 = 0.0;
				int num18 = dataTable.Rows.Count - 1;
				int num19 = 0;
				while (true)
				{
					int num20 = num19;
					int num5 = num18;
					if (num20 > num5)
					{
						break;
					}
					int num21 = Conversions.ToInteger(value);
					int num22 = count4 - 1;
					int num23 = 8;
					while (true)
					{
						int num24 = num23;
						num5 = num22;
						if (num24 > num5)
						{
							break;
						}
						dataTable.Rows[num19][num21] = RuntimeHelpers.GetObjectValue(dataTable2.Rows[num19][num23]);
						num21++;
						num23++;
					}
					num16 = Conversions.ToDouble(dataTable.Rows[num19][count3 - 1]);
					num17 = Conversions.ToDouble(dataTable.Rows[num19][dataTable.Columns.Count - 2]);
					NewLateBinding.LateSet(dataTable.Rows[num19], null, "Item", new object[2]
					{
						RuntimeHelpers.GetObjectValue(obj),
						num16 + num17
					}, null, null);
					num19++;
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				TabControl1.SelectTab(TabPage2);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
		}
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
		try
		{
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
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

	private void frmWorkInProcessValuationReport_KeyDown(object sender, KeyEventArgs e)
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
			throw ex2;
		}
	}

	private void frmWorkInProcessValuationReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ReSetControls();
			lblTitle.BackColor = ColorTranslator.FromHtml("#a8e2ee");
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
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private string GetDepartments()
	{
		try
		{
			string text = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" Select  STUFF((Select ','+D.DeptName from (SELECT     M.DeptId FROM          tblmmWorkOrderMaster AS WO INNER JOIN tblmmWOQtyDetail AS Q ON WO.WorkOrderId =  ");
			stringBuilder.AppendLine(" Q.WorkOrderId LEFT OUTER JOIN tblmmWOMaterialCost AS M ON Q.WorkOrderId = M.WorkOrderId AND Q.ColorId = M.ColorId ");
			stringBuilder.AppendLine(" WHERE      M.DeptId > 0  ");
			stringBuilder.AppendLine(" and WO.EnteredDate < '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' and WO.FirstMaterialIssueDate <= '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' and (WOStatus = 'In Process' OR wo.ActualCompletionDate >= '" + Conversions.ToString(dtpToDate.Value.Date) + "') ");
			stringBuilder.AppendLine(" GROUP BY M.DeptId Union  ");
			stringBuilder.AppendLine(" SELECT     O.DeptId  FROM          tblmmWorkOrderMaster AS WO INNER JOIN tblmmWOQtyDetail AS Q ON WO.WorkOrderId = Q.WorkOrderId LEFT OUTER JOIN  ");
			stringBuilder.AppendLine(" tblmmWoOperationCost AS O ON Q.WorkOrderId = O.WorkOrderId AND Q.ColorId = O.ColorId  WHERE      O.DeptId > 0  ");
			stringBuilder.AppendLine("  ");
			stringBuilder.AppendLine(" and WO.EnteredDate <  '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' and WO.FirstMaterialIssueDate <= '" + Conversions.ToString(dtpToDate.Value.Date.AddDays(1.0)) + "' and (WOStatus = 'In Process' OR wo.ActualCompletionDate >= '" + Conversions.ToString(dtpToDate.Value.Date) + "') ");
			stringBuilder.AppendLine(" GROUP BY O.DeptId ) a inner join tblmmDefDepartment D on D.DeptId = a.DeptId where 1=1   Order by D.SortOrder FOR XML PATH('')),1,1,'') As DeptNames   ");
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, stringBuilder.ToString(), null));
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				return "";
			}
			text = Convert.ToString(RuntimeHelpers.GetObjectValue(objectValue));
			string[] source = text.Split(',');
			string[] array = source.Distinct().ToArray();
			string text2 = "";
			string[] array2 = array;
			foreach (string text3 in array2)
			{
				text2 = text2 + "\"" + text3 + "\",";
			}
			return text2.Substring(0, checked(text2.Length - 1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
