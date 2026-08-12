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
public class frmWareHouseStcokTransferReport : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopID,
		Shop,
		ItemID,
		ProductCode,
		Qty,
		CostValue,
		RetailValue,
		GrossMargin
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnFill")]
	private Button _btnFill;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("dtpEnd")]
	private DateTimePicker _dtpEnd;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	private NameValueCollection mobjControlList;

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

	internal virtual Button btnFill
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFill_Click;
			if (_btnFill != null)
			{
				_btnFill.Click -= value2;
			}
			_btnFill = value;
			if (_btnFill != null)
			{
				_btnFill.Click += value2;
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

	internal virtual DateTimePicker dtpEnd
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpEnd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpEnd = value;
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

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductGroup = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmWareHouseStcokTransferReport()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.KeyDown += frmDefCity_KeyDown;
		base.Resize += frmShopSalesReport_Resize;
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
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.dtpEnd = new System.Windows.Forms.DateTimePicker();
		this.lstShopInfo = new Candela.uiListControl();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnFill = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.UiCtrlReportTemplate1);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(766, 43);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(244, 27);
		panel2.Size = size;
		this.Panel1.TabIndex = 4;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpEnd;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(4, 2);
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
		size = new System.Drawing.Size(236, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFrom;
		this.UiCtrlReportTemplate1.TabIndex = 0;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.dtpEnd.CustomFormat = "dd/MMM/yyyy";
		this.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpEnd;
		location = new System.Drawing.Point(136, 14);
		dateTimePicker.Location = location;
		this.dtpEnd.Name = "dtpEnd";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpEnd;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker2.Size = size;
		this.dtpEnd.TabIndex = 2;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(7, 72);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(273, 483);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 2;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.dtpFrom.CustomFormat = "dd/MMM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(6, 14);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnNext;
		location = new System.Drawing.Point(110, 0);
		button3.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button4 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupTotals = Janus.Windows.GridEX.GroupTotals.Always;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 34);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(711, 442);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		System.Windows.Forms.Button button5 = this.btnFill;
		location = new System.Drawing.Point(401, 38);
		button5.Location = location;
		this.btnFill.Name = "btnFill";
		System.Windows.Forms.Button button6 = this.btnFill;
		size = new System.Drawing.Size(171, 32);
		button6.Size = size;
		this.btnFill.TabIndex = 3;
		this.btnFill.Text = "Generate Report>>>>>";
		this.btnFill.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(56, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(958, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		this.Panel2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(284, 72);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(726, 483);
		panel4.Size = size;
		this.Panel2.TabIndex = 5;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(7, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(718, 30);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(2, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(164, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(3, 1);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(374, 24);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "D-28 Warehouse Stock Transfer Report";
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
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(0, 556);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1012, 50);
		panel7.Size = size;
		this.Panel3.TabIndex = 26;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpEnd);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 26);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(251, 41);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(117, 14);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(284, 53);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 27;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.Panel4.Controls.Add(this.Panel2);
		this.Panel4.Controls.Add(this.btnFill);
		this.Panel4.Controls.Add(this.Panel1);
		this.Panel4.Controls.Add(this.chkProductGroup);
		this.Panel4.Controls.Add(this.lstShopInfo);
		this.Panel4.Controls.Add(this.GroupBox1);
		this.Panel4.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel8 = this.Panel4;
		location = new System.Drawing.Point(2, 0);
		panel8.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel9 = this.Panel4;
		size = new System.Drawing.Size(1010, 555);
		panel9.Size = size;
		this.Panel4.TabIndex = 28;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1015, 605);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.Panel3);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmWareHouseStcokTransferReport";
		this.Text = "D-28 Warehouse Stcok Transfer Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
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
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[0].FormatString = string.Empty;
				grdAllRecords.RootTable.Columns[2].FormatString = string.Empty;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num2++;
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
				if (!ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					grdAllRecords.RootTable.Columns[5].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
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
			dtpFrom.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpEnd.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
			if (DateTime.Compare(dtpFrom.Value, dtpEnd.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFrom.Focus();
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
		try
		{
			if (IsValidate())
			{
				if (chkProductGroup.Checked)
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
				stringBuilder.AppendLine("SELECT     dbo.tblStrs.dispatch_shop_id AS ShopID, '(' +  tbldefshops.shop_code + ')   ' + tbldefshops.shop_name as Shop,   dbo.tblStrItems.Product_Item_ID,");
				Application.DoEvents();
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" tblDefProducts.Product_number  AS [Product Code] , ");
				}
				else
				{
					stringBuilder.AppendLine(" case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code else tblDefProducts.Product_number  end AS [Product Code], ");
				}
				Application.DoEvents();
				stringBuilder.AppendLine("  ISNULL(SUM(dbo.tblStrItems.dispatch_quantity), 0) ");
				stringBuilder.AppendLine("- ISNULL(SUM(ChildStrs.ChildStrQty), 0) AS Qty , ");
				stringBuilder.AppendLine("sum(tblstritems.dispatch_quantity * tblstritems.cost_price) as [Cost Value] , sum(tblstritems.dispatch_quantity * tblstritems.product_price) as [Retail Value] , ");
				stringBuilder.AppendLine(" abs(isnull(sum(tblstritems.dispatch_quantity * tblstritems.cost_price) -  sum(tblstritems.dispatch_quantity * tblstritems.product_price), 0)) as [Gross Margin]");
				Application.DoEvents();
				stringBuilder.AppendLine("FROM         dbo.tblStrs INNER JOIN");
				stringBuilder.AppendLine("dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN");
				stringBuilder.AppendLine("dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder.AppendLine("dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id inner join");
				Application.DoEvents();
				stringBuilder.AppendLine(" dbo.tblDefsizes on dbo.tblProductItem.Size_ID  = tblDefsizes.Size_ID inner join");
				stringBuilder.AppendLine(" dbo.tbldefCombinitions on dbo.tblProductItem.combinition_ID  = tbldefCombinitions.combinition_ID inner join");
				stringBuilder.AppendLine(" dbo.tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id inner join ");
				stringBuilder.AppendLine(" tbldefshops on tbldefshops.shop_id = tblstrs.dispatch_shop_id  LEFT OUTER JOIN");
				stringBuilder.AppendLine("(SELECT         dbo.tblStrChain.str_id AS ParentStrID, dbo.tblStrs.dispatch_shop_id, dbo.tblStrItems.Product_Item_ID, ");
				Application.DoEvents();
				stringBuilder.AppendLine("SUM(dbo.tblStrItems.dispatch_quantity) AS ChildStrQty");
				stringBuilder.AppendLine("FROM          dbo.tblStrItems INNER JOIN");
				stringBuilder.AppendLine("dbo.tblStrs ON dbo.tblStrItems.str_id = dbo.tblStrs.str_id Inner join");
				stringBuilder.AppendLine("dbo.tblStrChain ON dbo.tblStrs.str_id = dbo.tblStrChain.next_str_id INNER JOIN");
				stringBuilder.AppendLine("dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder.AppendLine("dbo.tblDefProducts ON dbo.tblProductItem.Product_ID = dbo.tblDefProducts.product_id");
				Application.DoEvents();
				stringBuilder.AppendLine("WHERE      (dbo.tblStrs.dispatch_status = 'Dispatched')                      ");
				stringBuilder.AppendLine("GROUP BY dbo.tblStrChain.str_id, dbo.tblStrs.dispatch_shop_id, dbo.tblStrItems.Product_Item_ID) ChildStrs ON ");
				stringBuilder.AppendLine("dbo.tblStrItems.str_id = ChildStrs.ParentStrID And dbo.tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID");
				stringBuilder.AppendLine("WHERE     (dbo.tblStrs.dispatch_status = 'Dispatched') AND (dbo.tblStrs.dispatch_date BETWEEN '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00'");
				stringBuilder.AppendLine("AND  '" + dtpEnd.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59') AND (dbo.tblStrs.dispatch_shop_id in (" + lstShopInfo.SelectedIDs + "))");
				Application.DoEvents();
				stringBuilder.AppendLine("GROUP BY dbo.tblStrs.dispatch_shop_id, dbo.tblStrItems.Product_Item_ID, '(' +  tbldefshops.shop_code + ')   ' + tbldefshops.shop_name , ");
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(" tblDefProducts.Product_number  ");
				}
				else
				{
					stringBuilder.AppendLine(" tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tbldefCombinitions.field_code ,tbldeflineitems.isassortmentenabled ,tbldefproducts.product_number");
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					Application.DoEvents();
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = "Warehouse Stock Transfer Report Dated ( " + dtpFrom.Value.ToString("dd/MMM/yyyy") + "  to  " + dtpEnd.Value.ToString("dd/MMM/yyyy") + " ) ";
				ModUtlGlobalFunctions.EndProgressBar(this);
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
		}
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			FillCombos();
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

	private void btnFill_Click(object sender, EventArgs e)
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (tbl == null)
			{
				ReSetControls();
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
