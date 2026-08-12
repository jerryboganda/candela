using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmWOInProcessMaterialCost : Form, IGeneral
{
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

	[AccessedThroughProperty("lstWorkOrders")]
	private uiListControl _lstWorkOrders;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("chkDate")]
	private CheckBox _chkDate;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("lstDepartments")]
	private uiListControl _lstDepartments;

	private NameValueCollection mobjControlList;

	private string strQry;

	private DataTable MyCollection;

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
			EventHandler value2 = dtpFrom_ValueChanged;
			if (_dtpTo != null)
			{
				_dtpTo.ValueChanged -= value2;
			}
			_dtpTo = value;
			if (_dtpTo != null)
			{
				_dtpTo.ValueChanged += value2;
			}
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
			EventHandler value2 = dtpFrom_ValueChanged;
			if (_dtpFrom != null)
			{
				_dtpFrom.ValueChanged -= value2;
			}
			_dtpFrom = value;
			if (_dtpFrom != null)
			{
				_dtpFrom.ValueChanged += value2;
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

	internal virtual uiListControl lstDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDepartments = value;
		}
	}

	public frmWOInProcessMaterialCost()
	{
		base.KeyDown += frmWOInProcessMaterialCost_KeyDown;
		base.Load += frmWOInProcessMaterialCost_Load;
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
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.chkDate = new System.Windows.Forms.CheckBox();
		this.lblToDate = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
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
		this.lstDepartments = new Candela.uiListControl();
		this.lstWorkOrders = new Candela.uiListControl();
		this.Panel2.SuspendLayout();
		this.TabGT.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Controls.Add(this.Label5);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1022, 29);
		panel2.Size = size;
		this.Panel2.TabIndex = 18;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(4, 2);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(697, 26);
		label2.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "P-04 In Process WO Material Cost Report ";
		this.TabGT.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabGT = this.TabGT;
		location = new System.Drawing.Point(1, 34);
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
		size = new System.Drawing.Size(1022, 514);
		tabGT4.Size = size;
		this.TabGT.TabIndex = 19;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1014, 488);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lstDepartments);
		this.GroupBox1.Controls.Add(this.lstWorkOrders);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1012, 486);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox6.Controls.Add(this.chkDate);
		this.GroupBox6.Controls.Add(this.lblToDate);
		this.GroupBox6.Controls.Add(this.dtpTo);
		this.GroupBox6.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(6, 11);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(316, 49);
		groupBox4.Size = size;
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
		location = new System.Drawing.Point(179, 24);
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
		size = new System.Drawing.Size(112, 20);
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
		location = new System.Drawing.Point(1, 550);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1022, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 20;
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
		this.lstDepartments.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDepartments.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDepartments.BackColor = System.Drawing.Color.Transparent;
		this.lstDepartments.disableWhenChecked = false;
		this.lstDepartments.HeadingLabelName = null;
		this.lstDepartments.HeadingText = "Departmetns";
		Candela.uiListControl obj = this.lstDepartments;
		location = new System.Drawing.Point(326, 66);
		obj.Location = location;
		this.lstDepartments.Name = "lstDepartments";
		this.lstDepartments.ShopOwnerID = null;
		this.lstDepartments.ShowAddNewButton = false;
		this.lstDepartments.ShowFilterButton = true;
		this.lstDepartments.ShowInverse = true;
		this.lstDepartments.ShowMagnifierButton = false;
		this.lstDepartments.ShowNoCheck = false;
		this.lstDepartments.ShowResetAllButton = false;
		this.lstDepartments.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstDepartments;
		size = new System.Drawing.Size(197, 208);
		obj2.Size = size;
		this.lstDepartments.TabIndex = 22;
		this.lstDepartments.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstWorkOrders.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstWorkOrders.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstWorkOrders.BackColor = System.Drawing.Color.Transparent;
		this.lstWorkOrders.disableWhenChecked = false;
		this.lstWorkOrders.HeadingLabelName = null;
		this.lstWorkOrders.HeadingText = "Work Orders";
		Candela.uiListControl obj3 = this.lstWorkOrders;
		location = new System.Drawing.Point(6, 64);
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
		size = new System.Drawing.Size(316, 416);
		obj4.Size = size;
		this.lstWorkOrders.TabIndex = 16;
		this.lstWorkOrders.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1025, 742);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGT);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmWOInProcessMaterialCost";
		this.Text = "P-04 Workorder In Process Report";
		this.Panel2.ResumeLayout(false);
		this.TabGT.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		btnNew.Enabled = false;
		btnSave.Enabled = false;
		btnUpdate.Enabled = false;
		btnDelete.Enabled = false;
		btnCancel.Enabled = false;
		btnFirst.Enabled = false;
		btnNext.Enabled = false;
		btnPrevious.Enabled = false;
		btnLast.Enabled = false;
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
			lstWorkOrders.ListItem.DataSource = null;
			lstWorkOrders.ListItem.DisplayMember = "WONO";
			lstWorkOrders.ListItem.ValueMember = "WorkOrderID";
			lstWorkOrders.ListItem.DataSource = GetInProcessWorkOrders();
			DataTable all = new UserRightsDAL().GetAll(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID, ModUtlVariables.gObjUserInfo.UserID);
			foreach (DataRow row in all.Rows)
			{
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["User Id"])))
				{
					row.Delete();
				}
			}
			all.AcceptChanges();
			lstDepartments.ListItem.DisplayMember = "Dept Name";
			lstDepartments.ListItem.ValueMember = "Dept ID";
			lstDepartments.ListItem.DataSource = all;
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

	public DataTable GetInProcessWorkOrders()
	{
		try
		{
			if (chkDate.Checked)
			{
				strQry = "select tblmmworkordermaster.WorkOrderId, tblmmworkordermaster.WONoPrefix +''+Convert(nvarchar, tblmmworkordermaster.WONO) [WONO],Min(tblmmMaterialIssueMaster.IssueDate) MinIssueDate  from tblmmworkordermaster  Left outer join tblmmMaterialIssueMaster on tblmmworkordermaster.WorkOrderId = tblmmMaterialIssueMaster.WorkOrderId  Where tblmmworkordermaster.WoStatus = 'In Process' AND tblmmMaterialIssueMaster.IssueDate between '" + Conversions.ToString(dtpFrom.Value.Date) + "' AND '" + Conversions.ToString(dtpTo.Value.Date.AddDays(1.0)) + "'  Group BY tblmmworkordermaster.WorkOrderId,tblmmworkordermaster.WONoPrefix, tblmmworkordermaster.WONO";
			}
			else
			{
				strQry = "select tblmmworkordermaster.WorkOrderId, tblmmworkordermaster.WONoPrefix +''+Convert(nvarchar, tblmmworkordermaster.WONO) [WONO],Min(tblmmMaterialIssueMaster.IssueDate) MinIssueDate  from tblmmworkordermaster  Left outer join tblmmMaterialIssueMaster on tblmmworkordermaster.WorkOrderId = tblmmMaterialIssueMaster.WorkOrderId Where tblmmworkordermaster.WoStatus = 'In Process'  Group BY tblmmworkordermaster.WorkOrderId,tblmmworkordermaster.WONoPrefix, tblmmworkordermaster.WONO";
			}
			MyCollection = new DALReports().GetDataTable(strQry);
			return MyCollection;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmWOInProcessMaterialCost_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.X))
		{
			Close();
		}
	}

	private void frmWOInProcessMaterialCost_Load(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			dtpFrom.Enabled = chkDate.Checked;
			dtpTo.Enabled = chkDate.Checked;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom, 30))
			{
				dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
			lstWorkOrders.ListItem.DataSource = null;
			lstWorkOrders.ListItem.DisplayMember = "WONO";
			lstWorkOrders.ListItem.ValueMember = "WorkOrderID";
			lstWorkOrders.ListItem.DataSource = GetInProcessWorkOrders();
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
			string value = string.Empty;
			if (chkDate.Checked)
			{
				value = " " + dtpFrom.Value.Date.ToString("dd-MMM-yyyy") + "    To    " + dtpTo.Value.Date.ToString("dd-MMM-yyyy") + " ";
			}
			if ((Operators.CompareString(lstWorkOrders.SelectedItems, null, TextCompare: false) == 0) | (Operators.CompareString(lstWorkOrders.SelectedItems, "", TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please select workorder..!");
				lstWorkOrders.Focus();
				return;
			}
			Hashtable hashtable = new Hashtable();
			string text = "AND MI.WorkORderId  in (" + lstWorkOrders.SelectedIDs + ")";
			if ((Operators.CompareString(lstDepartments.SelectedItems, null, TextCompare: false) == 0) | (Operators.CompareString(lstDepartments.SelectedItems, "", TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Please select department..!");
				lstDepartments.Focus();
				return;
			}
			text = text + " AND MID.DeptId in ( " + lstDepartments.SelectedIDs + ") ";
			hashtable.Add("ReportPath", "\\Production\\rptWOInProcessMaterialCost.rpt");
			hashtable.Add("pm_CompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("pm_CompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("DateFromTO", value);
			hashtable.Add("@strCriteria", text);
			hashtable.Add("@QtyRound", intQtyRound);
			hashtable.Add("@ValueRound", intValueRound);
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
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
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
		try
		{
			lstWorkOrders.ListItem.DataSource = null;
			lstWorkOrders.ListItem.DisplayMember = "WONO";
			lstWorkOrders.ListItem.ValueMember = "WorkOrderID";
			lstWorkOrders.ListItem.DataSource = GetInProcessWorkOrders();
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
}
