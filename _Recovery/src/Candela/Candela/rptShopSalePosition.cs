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
public class rptShopSalePosition : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkPrdDisc")]
	private CheckBox _chkPrdDisc;

	[AccessedThroughProperty("chkMktDisc")]
	private CheckBox _chkMktDisc;

	[AccessedThroughProperty("chkAdjDisc")]
	private CheckBox _chkAdjDisc;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiListControl1")]
	private uiListControl _UiListControl1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("chkSelectedDate")]
	private CheckBox _chkSelectedDate;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("TabDayWiseSalesReport")]
	private TabControl _TabDayWiseSalesReport;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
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

	internal virtual CheckBox chkPrdDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrdDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrdDisc = value;
		}
	}

	internal virtual CheckBox chkMktDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkMktDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkMktDisc = value;
		}
	}

	internal virtual CheckBox chkAdjDisc
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAdjDisc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAdjDisc = value;
		}
	}

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
			}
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

	internal virtual uiListControl UiListControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiListControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiListControl1 = value;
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

	internal virtual CheckBox chkSelectedDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectedDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectedDate_CheckedChanged;
			if (_chkSelectedDate != null)
			{
				_chkSelectedDate.CheckedChanged -= value2;
			}
			_chkSelectedDate = value;
			if (_chkSelectedDate != null)
			{
				_chkSelectedDate.CheckedChanged += value2;
			}
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
		}
	}

	internal virtual TabControl TabDayWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDayWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDayWiseSalesReport = value;
		}
	}

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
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

	public rptShopSalePosition()
	{
		base.KeyDown += rptShopSalePosition_KeyDown;
		base.Load += rptShopSalePosition_Load;
		base.Resize += rptShopSalePosition_Resize;
		base.Activated += rptShopSalePosition_Activated;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnNext = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkPrdDisc = new System.Windows.Forms.CheckBox();
		this.chkMktDisc = new System.Windows.Forms.CheckBox();
		this.chkAdjDisc = new System.Windows.Forms.CheckBox();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.chkSelectedDate = new System.Windows.Forms.CheckBox();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.TabDayWiseSalesReport = new System.Windows.Forms.TabControl();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.UiListControl1 = new Candela.uiListControl();
		this.Panel1.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabDayWiseSalesReport.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(5, 4);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(812, 24);
		label2.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "C-32 Day Wise Sales Report (With Customer Order)";
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 7;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button9.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button10 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnLast.TabIndex = 10;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button11.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button12 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button13.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button14 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 9;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox4;
		location = new System.Drawing.Point(394, 19);
		groupBox.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox2.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(124, 25);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		location = new System.Drawing.Point(238, 25);
		dateTimePicker3.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker4.Size = size;
		this.dtpToDate.TabIndex = 2;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(394, 150);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(200, 146);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.chkPrdDisc.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkPrdDisc;
		location = new System.Drawing.Point(28, 29);
		checkBox.Location = location;
		this.chkPrdDisc.Name = "chkPrdDisc";
		System.Windows.Forms.CheckBox checkBox2 = this.chkPrdDisc;
		size = new System.Drawing.Size(108, 17);
		checkBox2.Size = size;
		this.chkPrdDisc.TabIndex = 3;
		this.chkPrdDisc.Text = "Product Discount";
		this.chkPrdDisc.UseVisualStyleBackColor = true;
		this.chkMktDisc.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkMktDisc;
		location = new System.Drawing.Point(28, 64);
		checkBox3.Location = location;
		this.chkMktDisc.Name = "chkMktDisc";
		System.Windows.Forms.CheckBox checkBox4 = this.chkMktDisc;
		size = new System.Drawing.Size(104, 17);
		checkBox4.Size = size;
		this.chkMktDisc.TabIndex = 4;
		this.chkMktDisc.Text = "Market Discount";
		this.chkMktDisc.UseVisualStyleBackColor = true;
		this.chkAdjDisc.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkAdjDisc;
		location = new System.Drawing.Point(28, 105);
		checkBox5.Location = location;
		this.chkAdjDisc.Name = "chkAdjDisc";
		System.Windows.Forms.CheckBox checkBox6 = this.chkAdjDisc;
		size = new System.Drawing.Size(123, 17);
		checkBox6.Size = size;
		this.chkAdjDisc.TabIndex = 5;
		this.chkAdjDisc.Text = "Adjustment Discount";
		this.chkAdjDisc.UseVisualStyleBackColor = true;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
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
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 451);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.lstShopInfo);
		this.GroupBox3.Controls.Add(this.GroupBox5);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 443);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(39, 9);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = false;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(295, 321);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.chkSelectedDate);
		this.GroupBox5.Controls.Add(this.dtpFromDate);
		this.GroupBox5.Controls.Add(this.dtpToDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(394, 19);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(375, 57);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Date Range";
		this.chkSelectedDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSelectedDate;
		location = new System.Drawing.Point(26, 29);
		checkBox7.Location = location;
		this.chkSelectedDate.Name = "chkSelectedDate";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSelectedDate;
		size = new System.Drawing.Size(15, 14);
		checkBox8.Size = size;
		this.chkSelectedDate.TabIndex = 4;
		this.chkSelectedDate.UseVisualStyleBackColor = true;
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.DateTimePicker2;
		location = new System.Drawing.Point(44, 25);
		dateTimePicker5.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.DateTimePicker2;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker6.Size = size;
		this.DateTimePicker2.TabIndex = 1;
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.DateTimePicker1;
		location = new System.Drawing.Point(162, 25);
		dateTimePicker7.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.DateTimePicker1;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker8.Size = size;
		this.DateTimePicker1.TabIndex = 2;
		this.TabDayWiseSalesReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabDayWiseSalesReport = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(9, 35);
		tabDayWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabDayWiseSalesReport2 = this.TabDayWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabDayWiseSalesReport2.Margin = margin;
		this.TabDayWiseSalesReport.Name = "TabDayWiseSalesReport";
		System.Windows.Forms.TabControl tabDayWiseSalesReport3 = this.TabDayWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabDayWiseSalesReport3.Padding = location;
		this.TabDayWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabDayWiseSalesReport4 = this.TabDayWiseSalesReport;
		size = new System.Drawing.Size(1028, 519);
		tabDayWiseSalesReport4.Size = size;
		this.TabDayWiseSalesReport.TabIndex = 15;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1030, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 16;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(795, 37);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(228, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 14;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.UiListControl1.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UiListControl1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UiListControl1.BackColor = System.Drawing.Color.Transparent;
		this.UiListControl1.disableWhenChecked = false;
		this.UiListControl1.HeadingLabelName = null;
		this.UiListControl1.HeadingText = "Shop Info";
		Candela.uiListControl uiListControl2 = this.UiListControl1;
		location = new System.Drawing.Point(39, 9);
		uiListControl2.Location = location;
		this.UiListControl1.Name = "UiListControl1";
		this.UiListControl1.ShopOwnerID = null;
		this.UiListControl1.ShowAddNewButton = false;
		this.UiListControl1.ShowFilterButton = true;
		this.UiListControl1.ShowInverse = true;
		this.UiListControl1.ShowMagnifierButton = false;
		this.UiListControl1.ShowNoCheck = false;
		this.UiListControl1.ShowResetAllButton = false;
		this.UiListControl1.ShowSelectall = true;
		Candela.uiListControl uiListControl3 = this.UiListControl1;
		size = new System.Drawing.Size(295, 321);
		uiListControl3.Size = size;
		this.UiListControl1.TabIndex = 0;
		this.UiListControl1.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 646);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.TabDayWiseSalesReport);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "rptShopSalePosition";
		this.Text = "C-32 Day Wise Sale Report (With Customer Order)";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.TabDayWiseSalesReport.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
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
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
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
		try
		{
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (chkSelectedDate.Checked && DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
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
		string text = " SELECT   TOP 100 PERCENT  '[  ' + tblDefShops.shop_code + ' ] ' + tblDefShops.shop_name AS Shop,CONVERT(datetime, S.SalesDate) AS SalesDate, Isnull(S.SalesAmount,0)as SalesAmount ,isnull(S.ReturnAmount,0) As ReturnAmount,isnull(Abs(S.NetDisc),0) as NetDisc ,isnull(S.TotalValue,0) as TotalValue, isnull(tblSaleCredit.SalesAmount,0) as CSales,isnull(tblSaleCredit.ReturnAmount,0) as CReturn,isnull(abs(tblSaleCredit.NetDisc),0) as CDisc,isnull(tblSaleCredit.TotalValue,0) as CTotal,isnull(CustOrder.Cash,0) as Cash,isnull(CustOrder.CC,0) as CC ,(isnull(CustOrder.Cash,0) + Isnull(CustOrder.CC,0)) as CustTotal";
		text += "\r\n     FROM         tblDefShops LEFT OUTER JOIN";
		text += "\r\n  (SELECT     tblSales.shop_id, Left(CONVERT(varchar, tblSales.sale_date, 100),11) AS SalesDate,";
		text += "\r\n                       SUM(CASE WHEN tblsaleslineitems.qty > 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END) AS SalesAmount,";
		text += "\r\n  ";
		text += "\r\n                       Isnull(SUM(CASE WHEN tblsaleslineitems.qty < 0 THEN ABS(tblsaleslineitems.qty * tblsaleslineitems.unit_price) END),0) AS ReturnAmount,";
		text += "\r\n                     sum (IsNull(tblSalesLineItems.product_discount_amount, 0) * IsNull(tblSalesLineItems.Qty, 0))";
		text += "\r\n                     + SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))";
		text += "\r\n                    + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) + SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS NetDisc, SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price)";
		text += "\r\n                     - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
		text += "\r\n                     + SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))";
		text += "\r\n                     + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS TotalValue";
		text += "\r\n  FROM         tblSalesLineItems INNER JOIN";
		text += "\r\n                       tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN";
		text += "\r\n                       tblDefShops ON tblSales.shop_id = tblDefShops.shop_id";
		text += "\r\n  WHERE    (tblSales.credit_card_id IS NULL)  ";
		text = Conversions.ToString(Operators.ConcatenateObject(string.Concat(text + "\r\n", " "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + ")")));
		if (chkSelectedDate.Checked)
		{
			text = text + "\r\n AND (tblSales.sale_date BETWEEN  '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd 00:00:00") + "' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd 23:59:59") + "' ) ";
		}
		text += "\r\n  GROUP BY tblSales.shop_id,  Left(CONVERT(varchar, tblSales.sale_date, 100),11)) S ON tblDefShops.shop_id = S.shop_id LEFT OUTER JOIN";
		text += "\r\n   (SELECT    tblSales.shop_id,  Left(CONVERT(varchar, tblSales.sale_date, 100),11) AS SalesDate,";
		text += "\r\n                       SUM(CASE WHEN tblsaleslineitems.qty > 0 THEN (tblsaleslineitems.qty * tblsaleslineitems.unit_price) END) AS SalesAmount,";
		text += "\r\n                      Isnull(SUM(CASE WHEN tblsaleslineitems.qty < 0 THEN ABS(tblsaleslineitems.qty * tblsaleslineitems.unit_price) END),0) AS ReturnAmount,";
		text += "\r\n                    sum (IsNull(tblSalesLineItems.product_discount_amount, 0) * IsNull(tblSalesLineItems.Qty, 0))";
		text += "\r\n                    + SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))";
		text += "\r\n                    + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) + SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)) AS NetDisc, SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price)";
		text += "\r\n                    - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0))";
		text += "\r\n                    + SUM(case when(isnull(tblsaleslineitems.CustomerDiscount,0)=0) then isnull(tblsaleslineitems.mem_discount_amount,0) else isnull(tblsaleslineitems.CustomerDiscount,0) end * isnull(tblsaleslineitems.qty,0))";
		text += "\r\n                    + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) AS TotalValue";
		text += "\r\n   FROM         tblSalesLineItems INNER JOIN";
		text += "\r\n                       tblSales ON tblSalesLineItems.sale_id = tblSales.sale_id AND tblSalesLineItems.shop_id = tblSales.shop_id INNER JOIN";
		text += "\r\n                      tblDefShops ON tblSales.shop_id = tblDefShops.shop_id";
		text += "\r\n  WHERE     (tblSales.credit_card_id IS Not NULL)  ";
		text = Conversions.ToString(Operators.ConcatenateObject(string.Concat(text + "\r\n", " "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + ")")));
		if (chkSelectedDate.Checked)
		{
			text = text + "\r\n AND (tblSales.sale_date BETWEEN  '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd 00:00:00") + "' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd 23:59:59") + "' ) ";
		}
		text += "\r\n   GROUP BY tblSales.shop_id,  Left(CONVERT(varchar, tblSales.sale_date, 100),11)) tblSaleCredit On  tblDefShops.shop_id = tblSaleCredit.shop_id and tblSaleCredit.SalesDate =S.SalesDate";
		text += "\r\n   LEFT OUTER JOIN";
		text += "\r\n  (SELECT     shop_id, order_date, ISNULL(SUM(CASE WHEN Credit_Card_id_forAdvance IS NULL THEN (advance_received) END), 0)";
		text += "\r\n                      + ISNULL(SUM(CASE WHEN Credit_Card_id_forBalance IS NULL THEN (balance_Amount) END), 0) AS Cash,";
		text += "\r\n                      ISNULL(SUM(CASE WHEN Credit_Card_id_forAdvance IS NOT NULL THEN (advance_received) END), 0)";
		text += "\r\n                      + ISNULL(SUM(CASE WHEN Credit_Card_id_forBalance IS NOT NULL THEN (balance_Amount) END), 0) AS CC";
		text += "\r\n   From tblShopOrderAlteration";
		text = Conversions.ToString(Operators.ConcatenateObject(string.Concat(text + "\r\n", "   WHERE 1=1    "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblShopOrderAlteration.shop_id IN (" + lstShopInfo.SelectedIDs + ")")));
		if (chkSelectedDate.Checked)
		{
			text = text + "\r\n AND (order_date BETWEEN  '" + Strings.Format(dtpFromDate.Value, "yyyy-MM-dd") + "' AND '" + Strings.Format(dtpToDate.Value, "yyyy-MM-dd") + "' )";
		}
		text += "\r\n   GROUP BY shop_id, order_date) CustOrder On  tblDefShops.shop_id = CustOrder.shop_id and CustOrder.order_date =S.SalesDate";
		text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(text + "\r\n", "   Where 1=1 "), Interaction.IIf(Operators.CompareString(lstShopInfo.SelectedIDs, "", TextCompare: false) == 0, "", "  AND tblDefShops.shop_id IN (" + lstShopInfo.SelectedIDs + ") ")), " ORDER BY '[  ' + dbo.tblDefShops.shop_code + ' ] ' + dbo.tblDefShops.shop_name, CONVERT(datetime, S.SalesDate) "));
		text = "CREATE VIEW vwShopSalesPosition As \r\n" + text;
		DALReports dALReports = new DALReports();
		if (dALReports.ExecuteQuery(text))
		{
			return true;
		}
		return false;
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

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("ReportPath", "\\Sales Reports\\rptDateWiseSalesReport.rpt");
		hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
		hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
		if (chkSelectedDate.Checked)
		{
			hashtable.Add("FromDate", dtpFromDate.Value.Date);
			hashtable.Add("ToDate", dtpToDate.Value.Date);
		}
		else
		{
			hashtable.Add("FromDate", "---------");
			hashtable.Add("ToDate", "---------");
		}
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
		hashtable.Add("AmountRound", Conversion.Val(global::Utility.Utility.gintAmountRound));
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		if (IsValidate())
		{
			string strSql = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwShopSalesPosition]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwShopSalesPosition]";
			DALReports dALReports = new DALReports();
			if (dALReports.ExecuteQuery(strSql) && Save())
			{
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
			}
		}
	}

	private void rptShopSalePosition_Activated(object sender, EventArgs e)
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

	private void rptShopSalePosition_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void rptShopSalePosition_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_Resize(object sender, EventArgs e)
	{
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstShopInfo.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count < uiListControl2.ListItem.Items.Count)
				{
					strShopIDs = e.IDs;
				}
				else
				{
					strShopIDs = string.Empty;
				}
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void chkSelectedDate_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSelectedDate.Checked)
		{
			dtpFromDate.Enabled = true;
			dtpToDate.Enabled = true;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpToDate.Focus();
		}
		else
		{
			dtpFromDate.Enabled = false;
			dtpToDate.Enabled = false;
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				chkSelectedDate.Checked = true;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			}
			else
			{
				chkSelectedDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkSelectedDate.Name)["Key_Values"]);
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
