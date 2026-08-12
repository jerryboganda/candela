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
public class frmInventoryAgeingReport_SaleBased : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductImage,
		ProductID,
		ProductCode,
		ProductName,
		ShopCode,
		ClosingInv,
		Cost,
		Price,
		Creation_Date,
		GRNDate,
		FirstStockDispatched,
		LastStockDispatched,
		FirstStockReceived,
		LastStockReceived,
		FirstSaleDate,
		LastSaleDate,
		SaleDays,
		StockDays,
		ReceivedQty,
		Image
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPgSummary")]
	private TabControl _TabPgSummary;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("dtpAgeingDate")]
	private DateTimePicker _dtpAgeingDate;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("optNotSold")]
	private RadioButton _optNotSold;

	[AccessedThroughProperty("optSold")]
	private RadioButton _optSold;

	[AccessedThroughProperty("chkPic")]
	private CheckBox _chkPic;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("dtpDeletedRec")]
	private DateTimePicker _dtpDeletedRec;

	[AccessedThroughProperty("btnRounding")]
	private Button _btnRounding;

	[AccessedThroughProperty("UiCtrlReportTemplate2")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate2;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabPgSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSummary = value;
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

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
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

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpShopInfo = value;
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
			_lstShopInfo = value;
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

	internal virtual DateTimePicker dtpAgeingDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpAgeingDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpAgeingDate = value;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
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
			_UiCtrlReportTemplate1 = value;
		}
	}

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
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

	internal virtual RadioButton optNotSold
	{
		[DebuggerNonUserCode]
		get
		{
			return _optNotSold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optNotSold = value;
		}
	}

	internal virtual RadioButton optSold
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSold = value;
		}
	}

	internal virtual CheckBox chkPic
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPic = value;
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

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpDeletedRec
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeletedRec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeletedRec = value;
		}
	}

	internal virtual Button btnRounding
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRounding;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRounding_Click;
			if (_btnRounding != null)
			{
				_btnRounding.Click -= value2;
			}
			_btnRounding = value;
			if (_btnRounding != null)
			{
				_btnRounding.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate2_SelectIndexChange;
			if (_UiCtrlReportTemplate2 != null)
			{
				_UiCtrlReportTemplate2.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate2 = value;
			if (_UiCtrlReportTemplate2 != null)
			{
				_UiCtrlReportTemplate2.SelectIndexChange += obj;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmInventoryAgeingReport_SaleBased()
	{
		base.Load += frmInventoryAgeingReport_SaleBased__Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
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
		this.TabPgSummary = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optNotSold = new System.Windows.Forms.RadioButton();
		this.optSold = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkPic = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.dtpAgeingDate = new System.Windows.Forms.DateTimePicker();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnRounding = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.dtpDeletedRec = new System.Windows.Forms.DateTimePicker();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.Label3 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate2 = new Candela.uiCtrlReportTemplate();
		this.TabPgSummary.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPgSummary.Controls.Add(this.TabPgCriteria);
		this.TabPgSummary.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabPgSummary = this.TabPgSummary;
		System.Drawing.Point location = new System.Drawing.Point(7, 25);
		tabPgSummary.Location = location;
		System.Windows.Forms.TabControl tabPgSummary2 = this.TabPgSummary;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgSummary2.Margin = margin;
		this.TabPgSummary.Name = "TabPgSummary";
		System.Windows.Forms.TabControl tabPgSummary3 = this.TabPgSummary;
		location = new System.Drawing.Point(0, 0);
		tabPgSummary3.Padding = location;
		this.TabPgSummary.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPgSummary4 = this.TabPgSummary;
		System.Drawing.Size size = new System.Drawing.Size(1017, 528);
		tabPgSummary4.Size = size;
		this.TabPgSummary.TabIndex = 36;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.CheckBox1);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1009, 502);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.optNotSold);
		this.GroupBox1.Controls.Add(this.optSold);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 456);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(304, 37);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 19;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Report Options";
		this.optNotSold.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optNotSold;
		location = new System.Drawing.Point(167, 14);
		radioButton.Location = location;
		this.optNotSold.Name = "optNotSold";
		System.Windows.Forms.RadioButton radioButton2 = this.optNotSold;
		size = new System.Drawing.Size(132, 17);
		radioButton2.Size = size;
		this.optNotSold.TabIndex = 0;
		this.optNotSold.TabStop = true;
		this.optNotSold.Text = "Not ever sold products";
		this.optNotSold.UseVisualStyleBackColor = true;
		this.optSold.AutoSize = true;
		this.optSold.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSold;
		location = new System.Drawing.Point(15, 15);
		radioButton3.Location = location;
		this.optSold.Name = "optSold";
		System.Windows.Forms.RadioButton radioButton4 = this.optSold;
		size = new System.Drawing.Size(91, 17);
		radioButton4.Size = size;
		this.optSold.TabIndex = 0;
		this.optSold.TabStop = true;
		this.optSold.Text = "Sold Products";
		this.optSold.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 456);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(219, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.CheckBox1.AutoSize = true;
		this.CheckBox1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(652, 478);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 18;
		this.CheckBox1.Text = "Attribute Grouping";
		this.CheckBox1.UseVisualStyleBackColor = false;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 3);
		groupBox3.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShopInfo;
		size = new System.Drawing.Size(219, 447);
		groupBox4.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(2, 22);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(211, 411);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox2.Controls.Add(this.chkPic);
		this.GroupBox2.Controls.Add(this.GroupBox5);
		this.GroupBox2.Controls.Add(this.ctrlProductSelection);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(5, 3);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(767, 447);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPic;
		location = new System.Drawing.Point(588, 26);
		checkBox3.Location = location;
		this.chkPic.Name = "chkPic";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPic;
		size = new System.Drawing.Size(170, 18);
		checkBox4.Size = size;
		this.chkPic.TabIndex = 39;
		this.chkPic.Text = "Show Product Picture";
		this.chkPic.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.dtpAgeingDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(462, 8);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(111, 43);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Ageing Date";
		this.dtpAgeingDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpAgeingDate;
		location = new System.Drawing.Point(6, 16);
		dateTimePicker.Location = location;
		this.dtpAgeingDate.Name = "dtpAgeingDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpAgeingDate;
		size = new System.Drawing.Size(99, 20);
		dateTimePicker2.Size = size;
		this.dtpAgeingDate.TabIndex = 0;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 428);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1009, 502);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.btnRounding);
		this.GroupBox3.Controls.Add(this.Button1);
		this.GroupBox3.Controls.Add(this.dtpDeletedRec);
		this.GroupBox3.Controls.Add(this.grdAllRecords);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(992, 486);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnRounding;
		location = new System.Drawing.Point(584, 21);
		button3.Location = location;
		this.btnRounding.Name = "btnRounding";
		System.Windows.Forms.Button button4 = this.btnRounding;
		size = new System.Drawing.Size(85, 23);
		button4.Size = size;
		this.btnRounding.TabIndex = 10;
		this.btnRounding.Text = "Rounding";
		this.btnRounding.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.Button1;
		location = new System.Drawing.Point(674, 20);
		button5.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button6 = this.Button1;
		size = new System.Drawing.Size(201, 23);
		button6.Size = size;
		this.Button1.TabIndex = 6;
		this.Button1.Text = "Delete Recent Record. Created After:";
		this.Button1.UseVisualStyleBackColor = true;
		this.dtpDeletedRec.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpDeletedRec;
		location = new System.Drawing.Point(878, 21);
		dateTimePicker3.Location = location;
		this.dtpDeletedRec.Name = "dtpDeletedRec";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpDeletedRec;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker4.Size = size;
		this.dtpDeletedRec.TabIndex = 5;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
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
		size = new System.Drawing.Size(980, 427);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(573, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 37;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(958, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(2, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(56, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(110, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(164, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(3, 1);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(396, 24);
		label2.Size = size;
		this.Label3.TabIndex = 38;
		this.Label3.Text = "D-31 Inventory Ageing Report Sale Based";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate1.EndDateTimePicker = null;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(778, 24);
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
		size = new System.Drawing.Size(238, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpAgeingDate;
		this.UiCtrlReportTemplate1.TabIndex = 36;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(7, 3);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = null;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(481, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.Panel1.Controls.Add(this.UiCtrlReportTemplate2);
		this.Panel1.Controls.Add(this.Label3);
		this.Panel1.Controls.Add(this.TabPgSummary);
		System.Windows.Forms.Panel panel4 = this.Panel1;
		location = new System.Drawing.Point(0, 1);
		panel4.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1024, 552);
		panel5.Size = size;
		this.Panel1.TabIndex = 39;
		this.UiCtrlReportTemplate2.AdvanceComments = "";
		this.UiCtrlReportTemplate2.AdvanceQuery = "";
		this.UiCtrlReportTemplate2.CategoryIDs = "";
		this.UiCtrlReportTemplate2.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate2.EndDateTimePicker = null;
		this.UiCtrlReportTemplate2.Form = this;
		this.UiCtrlReportTemplate2.FromDate = dateTime;
		this.UiCtrlReportTemplate2.GroupIDs = "";
		this.UiCtrlReportTemplate2.HashTable = null;
		this.UiCtrlReportTemplate2.IsBasicReport = false;
		this.UiCtrlReportTemplate2.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate4 = this.UiCtrlReportTemplate2;
		location = new System.Drawing.Point(782, 22);
		uiCtrlReportTemplate4.Location = location;
		this.UiCtrlReportTemplate2.Name = "UiCtrlReportTemplate2";
		this.UiCtrlReportTemplate2.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate2.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate2.ReportHeader = "";
		this.UiCtrlReportTemplate2.ReportReference = "";
		this.UiCtrlReportTemplate2.SalePersonIDs = "";
		this.UiCtrlReportTemplate2.SalePersonList = null;
		this.UiCtrlReportTemplate2.ShopIDs = "";
		this.UiCtrlReportTemplate2.ShopList = this.lstShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate5 = this.UiCtrlReportTemplate2;
		size = new System.Drawing.Size(238, 22);
		uiCtrlReportTemplate5.Size = size;
		this.UiCtrlReportTemplate2.StartDateTimePicker = this.dtpAgeingDate;
		this.UiCtrlReportTemplate2.TabIndex = 39;
		this.UiCtrlReportTemplate2.TemplateID = 0;
		this.UiCtrlReportTemplate2.TemplateName = "";
		this.UiCtrlReportTemplate2.ToDate = dateTime;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 608);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Panel3);
		this.KeyPreview = true;
		this.Name = "frmInventoryAgeingReport_SaleBased";
		this.Text = "D-31 Inventory Ageing Report(Sale Based)";
		this.TabPgSummary.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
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
		try
		{
			lstShopInfo.ConfigureControl();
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

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[1].FormatString = string.Empty;
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Center;
				grdAllRecords.RootTable.Columns[18].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[18].HeaderAlignment = TextAlignment.Center;
				grdAllRecords.RootTable.Columns[19].Visible = false;
				if (chkPic.Checked)
				{
					grdAllRecords.RootTable.Columns[0].Visible = true;
				}
				else
				{
					grdAllRecords.RootTable.Columns[0].Visible = false;
				}
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[6].Visible = true;
					grdAllRecords.RootTable.Columns["Total Cost"].Visible = true;
					grdAllRecords.RootTable.Columns["Total Cost"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				else
				{
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns["Total Cost"].Visible = false;
				}
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Center;
				grdAllRecords.RootTable.Columns[16].FormatString = "";
				grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Center;
				grdAllRecords.RootTable.Columns[17].FormatString = "";
				grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Center;
				grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Near;
				grdAllRecords.RootTable.Columns[9].HeaderAlignment = TextAlignment.Near;
				grdAllRecords.RootTable.Columns["Total"].CellStyle.ForeColor = Color.Red;
				int num = Enum.GetNames(typeof(EnumGrid)).Length;
				int index = grdAllRecords.RootTable.Columns["Total"].Index;
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					int num4 = index;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num2].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num2].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[num2].HeaderAlignment = TextAlignment.Center;
					num2++;
				}
				int num5 = grdAllRecords.RootTable.Columns["Total"].Index + 1;
				int index2 = grdAllRecords.RootTable.Columns["Total Retail"].Index;
				int num6 = num5;
				while (true)
				{
					int num7 = num6;
					int num4 = index2;
					if (num7 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num6].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[num6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[num6].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[num6].HeaderAlignment = TextAlignment.Center;
					num6++;
				}
				if (mobjControlList["HideVal"] != null)
				{
					grdAllRecords.RootTable.Columns[6].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
					grdAllRecords.RootTable.Columns["Total Cost"].Visible = false;
					grdAllRecords.RootTable.Columns["Total Retail"].Visible = false;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num8 = array.Length - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num9].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num9].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num9++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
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

	public void SetConfigurationBaseSetting()
	{
		if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "1", TextCompare: false) == 0)
		{
			lstShopInfo.Visible = false;
			lstShopInfo.ListItem.SelectedIndex = 0;
		}
		else
		{
			lstShopInfo.Visible = true;
			lstShopInfo.ListItem.SelectedIndex = 0;
		}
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
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			dtpAgeingDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (lstShopInfo.SelectedIDs.Length == 0)
			{
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			if (ctrlProductSelection.BasicLineItemIDs.Length == 0)
			{
				ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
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

	public void FillModel(string Condition = "")
	{
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void ShowResult()
	{
		checked
		{
			try
			{
				if (!IsValidate())
				{
					return;
				}
				if (CheckBox1.Checked)
				{
					frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
					frmAttributeSelection2.ShowInTaskbar = false;
					ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
					frmAttributeSelection2.ShowDialog();
				}
				else
				{
					ModUtlVariables.gstrSelectedAttribute = "";
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Cursor = Cursors.WaitCursor;
				StringBuilder stringBuilder = new StringBuilder();
				DateTime date = CBOCollectionDAL.GetServerDateTime().Date;
				Application.DoEvents();
				stringBuilder.AppendLine(" Select   a.Product_ID , a.product_Code as [Product Code], a.Item_name as [Product Name], a.Shop_code, a.[Closing Inv],a.Avg_Cost_Price [Cost Price],d.product_price as [Retail Price], A.Creation_Date, b.GRNDate [Last GRN Date], E.MInDdate [First Stock Dispatched Date], E.MAxDdate [Last Stock Dispatched Date], E.MInRDate [First Stock Received Date], E.MAxRDate [Last Stock Received Date], c.FsaleDate [First Sale Date],c.SaleDate [Last Sale Date], Datediff(dd,c.SaleDate,'" + Conversions.ToString(date.Date) + "') [Sale Days], ");
				stringBuilder.AppendLine("case when (b.GRNDate is null and E.MAxRDate is null) then null else  case when (isnull(b.GRNDate, '1900-01-01') > isnull(E.MAxRDate, '1900-01-01')) then ");
				stringBuilder.AppendLine("Datediff(dd,isnull(b.GRNDate, '1900-01-01'),'" + Conversions.ToString(date.Date) + "') else Datediff(dd,isnull(E.MAxRDate, '1900-01-01'),'" + Conversions.ToString(date.Date) + "') end  end as [Stock Days], ");
				stringBuilder.AppendLine("E.rcvQty as [Receive Qty], a.Product_Pic as [Product Picture] from ");
				stringBuilder.AppendLine(" (SELECT     tblDefProducts.product_id, tblDefProducts.Product_code, tblDefProducts.item_name, min(tblProductItem.Avg_Cost_Price) as Avg_Cost_Price, tblDefShops.shop_code,  ");
				stringBuilder.AppendLine(" SUM(tblShopProductInventory.quantity) AS [Closing Inv], tblDefShops.shop_id,tblDefProducts.Product_Pic, tblDefProducts.Creation_Date ");
				stringBuilder.AppendLine(" FROM         tblDefProducts INNER JOIN ");
				stringBuilder.AppendLine("   tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblShopProductInventory ON tblProductItem.Product_Item_ID = tblShopProductInventory.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefShops ON tblShopProductInventory.shop_id = tblDefShops.shop_id ");
				stringBuilder.AppendLine(" Inner Join tbldefproductPrice on tbldefproductprice.Product_Item_Id = tblProductItem.Product_Item_ID ");
				stringBuilder.AppendLine(" WHERE  (tblDefShops.shop_id IN (" + lstShopInfo.SelectedIDs + ")) ");
				stringBuilder.AppendLine(Conversions.ToString(Interaction.IIf(ctrlProductSelection.WhereString.Length > 0, " AND " + ctrlProductSelection.WhereString, "")));
				stringBuilder.AppendLine(" AND tblDefProductPrice.end_date Is Null ");
				stringBuilder.AppendLine(" GROUP BY tblDefProducts.product_id, tblDefProducts.Product_code, tblDefProducts.item_name, tblDefShops.shop_code, tblDefShops.shop_id,tblDefProducts.Product_Pic, tblDefProducts.Creation_Date Having SUM(tblShopProductInventory.quantity) > 0) A  Left Outer Join ");
				stringBuilder.AppendLine(" (SELECT     MIN(tblStrs.receive_date) AS MInRDate, MAX(tblStrs.receive_date) AS MAxRDate, MIN(tblStrs.dispatch_date) AS MInDdate, MAX(tblStrs.dispatch_date) AS MAxDdate, tblProductItem_4.Product_ID, min(tblStrItems.receive_quantity) as rcvQty  ");
				stringBuilder.AppendLine(" FROM        tblStrItems INNER JOIN  ");
				stringBuilder.AppendLine(" tblProductItem AS tblProductItem_4 ON tblStrItems.Product_Item_ID = tblProductItem_4.Product_Item_ID INNER JOIN  ");
				stringBuilder.AppendLine(" tblStrs ON tblStrItems.str_id = tblStrs.str_id  ");
				stringBuilder.AppendLine(" where tblStrs.dispatch_shop_id in ( " + lstShopInfo.SelectedIDs + " ) or tblStrs.receive_shop_id in ( " + lstShopInfo.SelectedIDs + " )");
				stringBuilder.AppendLine(" GROUP BY tblProductItem_4.Product_ID) AS E ON   ");
				stringBuilder.AppendLine(" A.product_id = E.Product_ID LEFT OUTER JOIN  ");
				stringBuilder.AppendLine(" (SELECT     MAX(tblSupplierInvoice.invoice_date) AS GRNDate, tblProductItem.Product_ID ");
				stringBuilder.AppendLine(" FROM      tblProductItem    INNER JOIN  ");
				stringBuilder.AppendLine(" tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblSupplierInvoice ON  tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no and tblProductionInventory.shop_id = tblSupplierInvoice.shop_id");
				stringBuilder.AppendLine(" GROUP BY  tblProductItem.Product_ID ");
				stringBuilder.AppendLine(" Having ('" + dtpAgeingDate.Value.ToString("yyyy-MM-dd") + "' >= convert(datetime, convert(varchar , left(MAX(tblSupplierInvoice.invoice_date), 11) , 102),102))) B ");
				stringBuilder.AppendLine(" on a.product_id = b.product_id  INNER JOIN ");
				if (optSold.Checked)
				{
					stringBuilder.AppendLine(" (SELECT     tblProductItem.Product_ID, MAX(tblSales.sale_date) AS SaleDate, MIN(tblSales.sale_date) AS FsaleDate");
					stringBuilder.AppendLine(" FROM          tblProductItem INNER JOIN ");
					stringBuilder.AppendLine(" tblSales INNER JOIN ");
					stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id And ");
					stringBuilder.AppendLine(" tblSales.shop_id = tblSalesLineItems.shop_id ON ");
					stringBuilder.AppendLine(" tblProductItem.Product_Item_ID = tblSalesLineItems.Product_Item_ID ");
					stringBuilder.AppendLine(" Where tblSales.shop_id IN (" + lstShopInfo.SelectedIDs + ") ");
					stringBuilder.AppendLine(" GROUP BY tblProductItem.Product_ID  ");
					stringBuilder.AppendLine(" Having     ('" + dtpAgeingDate.Value.ToString("yyyy-MM-dd") + "' >= CONVERT(datetime, CONVERT(varchar, LEFT(MAX(tblSales.sale_date), 11), 102), 102))) AS c");
					stringBuilder.AppendLine(" ON A.product_id = c.Product_ID   Inner JOIN ");
				}
				else
				{
					stringBuilder.AppendLine(" (SELECT     tblProductItem.Product_ID, null AS SaleDate, null AS FsaleDate");
					stringBuilder.AppendLine(" FROM          tblProductItem ");
					stringBuilder.AppendLine(" Where  Product_ID not in (SELECT     tblProductItem.Product_ID FROM         tblSalesLineItems INNER JOIN tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID WHERE     (tblSalesLineItems.shop_id IN ( " + lstShopInfo.SelectedIDs + ")))");
					stringBuilder.AppendLine("   GROUP BY tblProductItem.product_id   )  as c");
					stringBuilder.AppendLine(" ON A.product_id = c.Product_ID   LEFT OUTER JOIN ");
				}
				stringBuilder.AppendLine(" (SELECT     Max(tblDefProductPrice.product_price)AS product_price, tblProductItem.Product_ID ");
				stringBuilder.AppendLine(" FROM         tblDefProductPrice INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID ");
				stringBuilder.AppendLine(" WHERE(tblDefProductPrice.end_date Is NULL) ");
				stringBuilder.AppendLine(" Group by tblProductItem.Product_ID) As D ");
				stringBuilder.AppendLine(" on a.Product_ID = d.Product_ID ");
				stringBuilder.AppendLine(" order by  a.Product_Code ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					return;
				}
				string text = "";
				foreach (object selectedItem in lstShopInfo.ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					string text2 = Conversions.ToString(((DataRowView)objectValue)["Shop Code"]);
					if (!dataTable.Columns.Contains(text2))
					{
						dataTable.Columns.Add(text2, typeof(double));
					}
				}
				dataTable.Columns.Add("Total", typeof(double));
				dataTable.Columns.Add("Total Cost", typeof(double));
				dataTable.Columns.Add("Total Retail", typeof(double));
				DataTable dataTable2 = dataTable.Clone();
				dataTable2.ImportRow(dataTable.Rows[0]);
				NewLateBinding.LateSet(dataTable2.Rows[0], null, "Item", new object[2]
				{
					RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Shop_Code"]),
					RuntimeHelpers.GetObjectValue(dataTable.Rows[0]["Closing Inv"])
				}, null, null);
				dataTable2.Constraints.Add(new UniqueConstraint("PID", dataTable2.Columns[0], isPrimaryKey: true));
				foreach (DataRow row in dataTable.Rows)
				{
					if (dataTable.Rows.IndexOf(row) == 0)
					{
						continue;
					}
					DataRow dataRow2 = dataTable2.Rows.Find(RuntimeHelpers.GetObjectValue(row[0]));
					if (dataRow2 == null)
					{
						DataRow dataRow3 = dataTable.NewRow();
						dataRow3 = row;
						NewLateBinding.LateSet(dataRow3, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(row["Shop_Code"]),
							RuntimeHelpers.GetObjectValue(row["Closing Inv"])
						}, null, null);
						dataTable2.ImportRow(dataRow3);
						continue;
					}
					NewLateBinding.LateSet(dataRow2, null, "Item", new object[2]
					{
						RuntimeHelpers.GetObjectValue(row["Shop_Code"]),
						RuntimeHelpers.GetObjectValue(row["Closing Inv"])
					}, null, null);
					if (dataRow2["Last GRN Date"] == DBNull.Value)
					{
						dataRow2["Last GRN Date"] = RuntimeHelpers.GetObjectValue(row["Last GRN Date"]);
					}
					if (dataRow2["Retail Price"] == DBNull.Value)
					{
						dataRow2["Retail Price"] = RuntimeHelpers.GetObjectValue(row["Retail Price"]);
					}
				}
				int num = dataTable2.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					int num5 = dataTable2.Columns["Product Picture"].Ordinal + 1;
					int num6 = dataTable2.Columns["Total"].Ordinal - 1;
					int num7 = num5;
					while (true)
					{
						int num8 = num7;
						num4 = num6;
						if (num8 > num4)
						{
							break;
						}
						dataTable2.Rows[num2]["Total"] = Conversion.Val(dataTable2.Rows[num2]["Total"].ToString()) + Conversion.Val(dataTable2.Rows[num2][num7].ToString());
						dataTable2.Rows[num2]["Total Cost"] = Conversion.Val(dataTable2.Rows[num2]["Total"].ToString()) * Conversion.Val(dataTable2.Rows[num2]["Cost Price"].ToString());
						dataTable2.Rows[num2]["Total Retail"] = Conversion.Val(dataTable2.Rows[num2]["Total"].ToString()) * Conversion.Val(dataTable2.Rows[num2]["Retail Price"].ToString());
						num7++;
					}
					num2++;
				}
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					Application.DoEvents();
					Application.DoEvents();
					dataTable2 = ModUtlGlobalFunctions.MergeProductBasedAttribute(dataTable2, "Product_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataColumn dataColumn = dataTable2.Columns.Add("Picture", typeof(Image));
				dataColumn.SetOrdinal(0);
				if (chkPic.Checked)
				{
					string text3 = ModUtlVariables.gstrReportPath + "\\..";
					IntPtr callbackData = default(IntPtr);
					foreach (DataRow row2 in dataTable2.Rows)
					{
						Application.DoEvents();
						if (Operators.CompareString(row2["Product Picture"].ToString(), string.Empty, TextCompare: false) != 0)
						{
							try
							{
								row2["Picture"] = Image.FromFile(text3 + "\\Images\\Products\\" + row2["Product Picture"].ToString()).GetThumbnailImage(81, 81, null, callbackData);
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								ProjectData.ClearProjectError();
							}
						}
					}
				}
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
				TabPgSummary.SelectedTab = TabPgResult;
				TextBox txtGridTitle = UiCtrlGridBar2.txtGridTitle;
				object instance = dtpAgeingDate.Value;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(global::Utility.Utility.gstrDisplayDateFormat) };
				bool[] array2 = new bool[1] { true };
				object right = NewLateBinding.LateGet(instance, null, "ToString", array, null, null, array2);
				if (array2[0])
				{
					global::Utility.Utility.gstrDisplayDateFormat = RuntimeHelpers.GetObjectValue(array[0]);
				}
				txtGridTitle.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Inventory Ageing Report for ( ", right), " ) "));
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.EndProgressBar(this);
				throw ex4;
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
	}

	private void frmInventoryAgeingReport_SaleBased__Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ctrlProductSelection.ConfigureControl();
			UiCtrlReportTemplate2.ConfigureControl();
			dtpDeletedRec.Value = DateAndTime.DateAdd(DateInterval.Month, -3.0, DateTime.Now);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
				UiCtrlReportTemplate2.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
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

	private void ddlSortOn_SelectedIndexChanged(object sender, EventArgs e)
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

	private void dtpFromDate_TextChanged(object sender, EventArgs e)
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

	private void Button1_Click(object sender, EventArgs e)
	{
		DataTable objDataTable = (DataTable)grdAllRecords.DataSource;
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Creation_Date] < '" + Conversions.ToString(dtpDeletedRec.Value) + "'");
		grdAllRecords.DataSource = filterDataFromDataTable.ToTable();
	}

	private void btnRounding_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (!grdAllRecords.RootTable.Columns.Contains("Conversion Factor"))
				{
					MessageBox.Show("To use this functionality, Please generate the report with Attribute grouping on 'Conversion Factor'");
					return;
				}
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataTable.Rows[num2]["Total"] = Conversions.ToDouble(dataTable.Rows[num2]["Total"].ToString()) - Conversion.Val(Conversions.ToString(Conversions.ToDouble(dataTable.Rows[num2]["Total"].ToString()) % Conversions.ToDouble(dataTable.Rows[num2]["Conversion Factor"].ToString())) + "");
					dataTable.Rows[num2]["Total Cost"] = Conversion.Val(dataTable.Rows[num2]["Total"].ToString()) * Conversion.Val(dataTable.Rows[num2]["Cost Price"].ToString());
					dataTable.Rows[num2]["Total Retail"] = Conversion.Val(dataTable.Rows[num2]["Total"].ToString()) * Conversion.Val(dataTable.Rows[num2]["Retail Price"].ToString());
					num2++;
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.Refetch();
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

	private void UiCtrlReportTemplate2_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate2.cmbTemplate.SelectedIndex == 0)
			{
				optSold.Checked = true;
				return;
			}
			optSold.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSold.Name)["Key_Values"]);
			optNotSold.Checked = Conversions.ToBoolean(tbl.Rows.Find(optNotSold.Name)["Key_Values"]);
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
