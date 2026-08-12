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
public class frmRestaurantSalesReport : Form, IGeneral
{
	private enum enumgridsum
	{
		Floor,
		TableName,
		Sale_date,
		Amount
	}

	private enum enumgriddetail
	{
		Floord,
		TableNamed,
		Sale_Id,
		Sale_dated,
		Amountd
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabRestaurantReport")]
	private TabControl _TabRestaurantReport;

	[AccessedThroughProperty("tbpgCriteria")]
	private TabPage _tbpgCriteria;

	[AccessedThroughProperty("tbpgResult")]
	private TabPage _tbpgResult;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("rdoSummary")]
	private RadioButton _rdoSummary;

	[AccessedThroughProperty("rdoDetail")]
	private RadioButton _rdoDetail;

	[AccessedThroughProperty("lstTable")]
	private uiListControl _lstTable;

	[AccessedThroughProperty("lstFloor")]
	private uiListControl _lstFloor;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strfloorids;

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

	internal virtual TabControl TabRestaurantReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabRestaurantReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabRestaurantReport = value;
		}
	}

	internal virtual TabPage tbpgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbpgCriteria = value;
		}
	}

	internal virtual TabPage tbpgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbpgResult = value;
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

	internal virtual RadioButton rdoSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDetail_CheckedChanged;
			if (_rdoSummary != null)
			{
				_rdoSummary.CheckedChanged -= value2;
			}
			_rdoSummary = value;
			if (_rdoSummary != null)
			{
				_rdoSummary.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdoDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDetail_CheckedChanged;
			if (_rdoDetail != null)
			{
				_rdoDetail.CheckedChanged -= value2;
			}
			_rdoDetail = value;
			if (_rdoDetail != null)
			{
				_rdoDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiListControl lstTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstTable = value;
		}
	}

	internal virtual uiListControl lstFloor
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstFloor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstFloor_SelectedIndexChaned;
			if (_lstFloor != null)
			{
				_lstFloor.SelectedIndexChaned -= obj;
			}
			_lstFloor = value;
			if (_lstFloor != null)
			{
				_lstFloor.SelectedIndexChaned += obj;
			}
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

	public frmRestaurantSalesReport()
	{
		base.KeyDown += frmRestaurantSalesReport_KeyDown;
		base.Load += frmRestaurantSalesReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		strfloorids = string.Empty;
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
		this.TabRestaurantReport = new System.Windows.Forms.TabControl();
		this.tbpgCriteria = new System.Windows.Forms.TabPage();
		this.lstTable = new Candela.uiListControl();
		this.lstFloor = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.rdoSummary = new System.Windows.Forms.RadioButton();
		this.rdoDetail = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.tbpgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.lblTitle = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.TabRestaurantReport.SuspendLayout();
		this.tbpgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.tbpgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabRestaurantReport.Controls.Add(this.tbpgCriteria);
		this.TabRestaurantReport.Controls.Add(this.tbpgResult);
		System.Windows.Forms.TabControl tabRestaurantReport = this.TabRestaurantReport;
		location = new System.Drawing.Point(0, 33);
		tabRestaurantReport.Location = location;
		this.TabRestaurantReport.Name = "TabRestaurantReport";
		this.TabRestaurantReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabRestaurantReport2 = this.TabRestaurantReport;
		size = new System.Drawing.Size(1028, 525);
		tabRestaurantReport2.Size = size;
		this.TabRestaurantReport.TabIndex = 8;
		this.tbpgCriteria.Controls.Add(this.lstTable);
		this.tbpgCriteria.Controls.Add(this.lstFloor);
		this.tbpgCriteria.Controls.Add(this.btnGenerateReport);
		this.tbpgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tbpgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tbpgCriteria.Name = "tbpgCriteria";
		System.Windows.Forms.TabPage tabPage2 = this.tbpgCriteria;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tbpgCriteria;
		size = new System.Drawing.Size(1020, 499);
		tabPage3.Size = size;
		this.tbpgCriteria.TabIndex = 0;
		this.tbpgCriteria.Text = "Criteria";
		this.tbpgCriteria.UseVisualStyleBackColor = true;
		this.lstTable.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstTable.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstTable.BackColor = System.Drawing.Color.Transparent;
		this.lstTable.disableWhenChecked = false;
		this.lstTable.HeadingLabelName = null;
		this.lstTable.HeadingText = "Table Info";
		Candela.uiListControl obj = this.lstTable;
		location = new System.Drawing.Point(640, 15);
		obj.Location = location;
		this.lstTable.Name = "lstTable";
		this.lstTable.ShopOwnerID = null;
		this.lstTable.ShowAddNewButton = false;
		this.lstTable.ShowFilterButton = true;
		this.lstTable.ShowInverse = true;
		this.lstTable.ShowMagnifierButton = false;
		this.lstTable.ShowNoCheck = false;
		this.lstTable.ShowResetAllButton = false;
		this.lstTable.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstTable;
		size = new System.Drawing.Size(198, 429);
		obj2.Size = size;
		this.lstTable.TabIndex = 8;
		this.lstTable.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstFloor.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstFloor.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstFloor.BackColor = System.Drawing.Color.Transparent;
		this.lstFloor.disableWhenChecked = false;
		this.lstFloor.HeadingLabelName = null;
		this.lstFloor.HeadingText = "Floor Info";
		Candela.uiListControl obj3 = this.lstFloor;
		location = new System.Drawing.Point(411, 13);
		obj3.Location = location;
		this.lstFloor.Name = "lstFloor";
		this.lstFloor.ShopOwnerID = null;
		this.lstFloor.ShowAddNewButton = false;
		this.lstFloor.ShowFilterButton = true;
		this.lstFloor.ShowInverse = true;
		this.lstFloor.ShowMagnifierButton = false;
		this.lstFloor.ShowNoCheck = false;
		this.lstFloor.ShowResetAllButton = false;
		this.lstFloor.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstFloor;
		size = new System.Drawing.Size(198, 429);
		obj4.Size = size;
		this.lstFloor.TabIndex = 7;
		this.lstFloor.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(774, 454);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.rdoSummary);
		this.GroupBox3.Controls.Add(this.rdoDetail);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(377, 121);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.rdoSummary.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoSummary;
		location = new System.Drawing.Point(92, 69);
		radioButton.Location = location;
		this.rdoSummary.Name = "rdoSummary";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoSummary;
		size = new System.Drawing.Size(68, 17);
		radioButton2.Size = size;
		this.rdoSummary.TabIndex = 1;
		this.rdoSummary.TabStop = true;
		this.rdoSummary.Text = "Summary";
		this.rdoSummary.UseVisualStyleBackColor = true;
		this.rdoDetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDetail;
		location = new System.Drawing.Point(197, 69);
		radioButton3.Location = location;
		this.rdoDetail.Name = "rdoDetail";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDetail;
		size = new System.Drawing.Size(52, 17);
		radioButton4.Size = size;
		this.rdoDetail.TabIndex = 1;
		this.rdoDetail.TabStop = true;
		this.rdoDetail.Text = "Detail";
		this.rdoDetail.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(337, 43);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(174, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(146, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(157, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(146, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.tbpgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage4 = this.tbpgResult;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tbpgResult.Name = "tbpgResult";
		System.Windows.Forms.TabPage tabPage5 = this.tbpgResult;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.tbpgResult;
		size = new System.Drawing.Size(1020, 499);
		tabPage6.Size = size;
		this.tbpgResult.TabIndex = 1;
		this.tbpgResult.Text = "Result";
		this.tbpgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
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
		size = new System.Drawing.Size(999, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(783, 33);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = this.lstTable;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstFloor;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(242, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 11;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(1, 0);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 12;
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.lblTitle;
		location = new System.Drawing.Point(0, 3);
		label3.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label4 = this.lblTitle;
		size = new System.Drawing.Size(558, 24);
		label4.Size = size;
		this.lblTitle.TabIndex = 9;
		this.lblTitle.Text = "Restaurant Sales Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.TabRestaurantReport);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmRestaurantSalesReport";
		this.Text = "frmRestaurantSalesReport";
		this.Panel1.ResumeLayout(false);
		this.TabRestaurantReport.ResumeLayout(false);
		this.tbpgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.tbpgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (rdoSummary.Checked)
			{
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.GroupTotals = GroupTotals.Never;
				GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup);
				GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
				gridEXGroup2.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
			}
			else if (rdoDetail.Checked)
			{
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[2].FormatString = "####";
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.GroupTotals = GroupTotals.Never;
				GridEXGroup gridEXGroup3 = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
				gridEXGroup3.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup3);
				GridEXGroup gridEXGroup4 = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
				gridEXGroup4.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup4);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			strQry = " Select groupid,groupname from tbltablegroups";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strQry);
			lstFloor.ListItem.DataSource = null;
			lstFloor.ListItem.DisplayMember = "GroupName";
			lstFloor.ListItem.ValueMember = "GroupId";
			lstFloor.ListItem.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		try
		{
			if (IsValidate())
			{
				if (rdoSummary.Checked)
				{
					strQry = " select groups.groupname as [Floor Name],ktchn.tablename as [Table Name], convert(datetime,Convert(varchar,left(sale_date,11),102),102) as [Sale Date],sum(gt_amount) as [Amount] from tblsales inner join  tbltables ktchn on tblsales.tableid = ktchn.tableid inner join tbltablegroups groups on ktchn.tablegroupid = groups.groupid  where ktchn.tablegroupid in (" + lstFloor.SelectedIDs + ") and tblsales.tableid in (" + lstTable.SelectedIDs + ")  and tblsales.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "  and convert(datetime,Convert(varchar,left(tblsales.sale_date,11),102),102) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' and convert(datetime,Convert(varchar,left(tblsales.sale_date,11),102),102) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'  group by groups.groupname,ktchn.tablename,convert(datetime,Convert(varchar,left(tblsales.sale_date,11), 102),102) ";
				}
				else if (rdoDetail.Checked)
				{
					strQry = " select groups.groupname as [Floor Name],ktchn.tablename as [Table Name],tblsales.sale_id as [Invoice No],  convert(datetime,Convert(varchar,left(tblsales.sale_date,11),102),102) as [Sale Date],gt_amount as [Amount] from tblsales  inner join  tbltables ktchn on tblsales.tableid = ktchn.tableid inner join tbltablegroups groups on ktchn.tablegroupid = groups.groupid  where ktchn.tablegroupid in (" + lstFloor.SelectedIDs + ") and tblsales.tableid in (" + lstTable.SelectedIDs + ")   and tblsales.shop_id = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and convert(datetime,Convert(varchar,left(tblsales.sale_date,11),102),102) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' and convert(datetime,Convert(varchar,left(tblsales.sale_date,11),102),102) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "'";
				}
				DataTable dataTable = new DAL.DALReports().GetDataTable(strQry);
				grdAllRecords.DataSource = dataTable;
				if (dataTable.Rows.Count > 0)
				{
					grdAllRecords.RetrieveStructure();
					TabRestaurantReport.SelectTab(tbpgResult);
					UiCtrlGridBar1.txtGridTitle.Text = "Restaurant Sales Report";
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		try
		{
			if (lstFloor.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstFloor.ListItem.Focus();
				result = false;
				return result;
			}
			if (lstTable.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstTable.ListItem.Focus();
				result = false;
				return result;
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			throw ex2;
		}
	}

	private void frmRestaurantSalesReport_KeyDown(object sender, KeyEventArgs e)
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
			throw ex2;
		}
	}

	private void frmRestaurantSalesReport_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
		{
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
		}
		dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		rdoSummary.Checked = true;
		FillCombos();
		UiCtrlReportTemplate1.ConfigureControl();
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

	private void rdoDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdoSummary.Checked)
			{
				rdoDetail.Checked = false;
			}
			else if (rdoDetail.Checked)
			{
				rdoSummary.Checked = false;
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

	private void lstFloor_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			if (Operators.CompareString(lstFloor.SelectedIDs.ToString(), "", TextCompare: false) != 0)
			{
				strQry = " Select tableid,TableName from tbltables where tablegroupid in (" + lstFloor.SelectedIDs + ")";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strQry);
				lstTable.ListItem.DataSource = null;
				lstTable.ListItem.DisplayMember = "TableName";
				lstTable.ListItem.ValueMember = "TableId";
				lstTable.ListItem.DataSource = dataTable;
			}
			else
			{
				lstTable.ListItem.DataSource = null;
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				rdoDetail.Checked = false;
				rdoSummary.Checked = true;
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
				}
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
				lstFloor.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
				lstFloor.ListItem.SelectedIndex = 0;
				lstFloor.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			}
			else
			{
				rdoDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(rdoDetail.Name)["Key_Values"]);
				rdoSummary.Checked = Conversions.ToBoolean(tbl.Rows.Find(rdoSummary.Name)["Key_Values"]);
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
