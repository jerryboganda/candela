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
public class rptFranchiseMovementANDAccountReport : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopID,
		Shop,
		SalesQty,
		SalesAmount,
		ReceiptAmount,
		ReceivableAmount,
		ReceivedStockQty,
		ReceivedStockAmount,
		ClosingStockQty,
		ClosingStockAmount,
		ShopShare
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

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

	[AccessedThroughProperty("TabShopSalesReport")]
	private TabControl _TabShopSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string pvOrderByFields;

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

	internal virtual TabControl TabShopSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopSalesReport = value;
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

	public rptFranchiseMovementANDAccountReport()
	{
		base.Leave += rptFranchiseMovementANDAccountReport_Leave;
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		__ENCAddToList(this);
		pvOrderByFields = string.Empty;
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
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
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
		this.TabShopSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Label3 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grpShopInfo.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabShopSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		System.Drawing.Point location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		System.Drawing.Size size = new System.Drawing.Size(237, 448);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = "1";
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 434);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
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
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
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
		this.TabShopSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabShopSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabShopSalesReport = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 33);
		tabShopSalesReport.Location = location;
		System.Windows.Forms.TabControl tabShopSalesReport2 = this.TabShopSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabShopSalesReport2.Margin = margin;
		this.TabShopSalesReport.Name = "TabShopSalesReport";
		System.Windows.Forms.TabControl tabShopSalesReport3 = this.TabShopSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabShopSalesReport3.Padding = location;
		this.TabShopSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopSalesReport4 = this.TabShopSalesReport;
		size = new System.Drawing.Size(1028, 525);
		tabShopSalesReport4.Size = size;
		this.TabShopSalesReport.TabIndex = 5;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 457);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 4;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 61);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 73);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 415);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 390);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 499);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 493);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 53);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 429);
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
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label3;
		location = new System.Drawing.Point(0, 0);
		label3.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label4 = this.Label3;
		size = new System.Drawing.Size(575, 24);
		label4.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "I-02  Franchise Movement and Account Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(786, 34);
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
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label3);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1022, 28);
		panel5.Size = size;
		this.Panel2.TabIndex = 6;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 610);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabShopSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptFranchiseMovementANDAccountReport";
		this.Text = "I-02 Franchise Movement and Account Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.grpShopInfo.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.TabShopSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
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
		try
		{
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				column.FormatString = string.Empty;
				if (column.Index == 0)
				{
					column.Visible = false;
				}
				else if (column.Index != 1)
				{
					column.AggregateFunction = AggregateFunction.Sum;
					column.TextAlignment = TextAlignment.Far;
					column.HeaderAlignment = TextAlignment.Far;
				}
			}
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].Position = 4;
			grdAllRecords.RootTable.HeaderLines = 2;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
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
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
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
			StringBuilder stringBuilder = new StringBuilder();
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			string style = "yyyy-MM-dd";
			DataTable dataTable = new DataTable();
			Application.DoEvents();
			DataColumn dataColumn = new DataColumn("Shop ID", typeof(int));
			dataColumn.Caption = "Shop ID";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Shop", typeof(string));
			dataColumn.Caption = "Shop";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Sales Qty", typeof(double));
			dataColumn.Caption = "Sales Qty";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Sales Amount", typeof(double));
			dataColumn.Caption = "Sales Amount";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Receipt Amount", typeof(double));
			dataColumn.Caption = "Receipt Amount";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Receivable Amount", typeof(double));
			dataColumn.Caption = "Receivable Amount";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Received Stock Qty", typeof(double));
			dataColumn.Caption = "Received Stock Qty";
			dataTable.Columns.Add(dataColumn);
			dataColumn = new DataColumn("Received Stock Amount", typeof(double));
			dataColumn.Caption = "Received Stock Amount";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Closing Stock Qty", typeof(double));
			dataColumn.Caption = "Closing Stock Qty";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Closing Stock Amount", typeof(double));
			dataColumn.Caption = "Closing Stock Amount";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			dataColumn = new DataColumn("Shop Share", typeof(double));
			dataColumn.Caption = "Shop Share";
			dataTable.Columns.Add(dataColumn);
			Application.DoEvents();
			foreach (object selectedItem in lstShopInfo.ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				Application.DoEvents();
				DataRowView dataRowView = (DataRowView)objectValue;
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
				dataRow[1] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
				stringBuilder = new StringBuilder();
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder.AppendLine(" SELECT     shop_id, shop_name, SUM(qty) AS qty, SUM(FanNetAmt) AS FanNetAmt, SUM([ShopShare]) AS [ShopShare] FROM ");
				stringBuilder.AppendLine(" (SELECT     shop_id, shop_name, SUM(qty) AS qty, CASE WHEN ([Retail Discount] <> 0) THEN SUM([Retail Net Sales] * [Product Discount]) ");
				stringBuilder.AppendLine(" ELSE SUM([Retail Net Sales] * [HOshare]) END AS FanNetAmt, CASE WHEN ([Retail Discount] <> 0) ");
				stringBuilder.AppendLine(" THEN SUM([Retail Net Sales] * (1 - [Product Discount])) ELSE SUM([Retail Net Sales] * (1 - [HOshare])) END AS [ShopShare] ");
				stringBuilder.AppendLine(" FROM  (SELECT  tblSales.shop_id, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS shop_name, ISNULL(tblSalesLineItems.qty, 0) AS qty, ");
				stringBuilder.AppendLine(" ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0) - (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) AS [Retail Net Sales], ");
				stringBuilder.AppendLine(" PDistMarge.Discount AS [product discount], SalesMarge.Discount AS HOShare, ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) AS [Retail Discount] ");
				stringBuilder.AppendLine(" FROM         tblDefProducts INNER JOIN");
				stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblSales INNER JOIN");
				stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON");
				stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
				stringBuilder.AppendLine(" tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN");
				stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id, line_item_id ");
				stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" WHERE  ( shop_id IN (", dataRow[0]), ")) and   (discount_id = 1)and  (('"), Strings.Format(dtpFromDate.Value, style)), "' >= start_date) AND ('"), Strings.Format(dtpFromDate.Value, style)), "' <= end_date OR  end_date IS NULL))) SalesMarge ON SalesMarge.shop_id = tblSales.shop_id AND SalesMarge.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN ")));
				stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id, line_item_id ");
				stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" WHERE   ( shop_id IN (", dataRow[0]), ")) and   (discount_id = 2)and  (('"), Strings.Format(dtpFromDate.Value, style)), "' >= start_date) AND ('"), Strings.Format(dtpFromDate.Value, style)), "' <= end_date OR  end_date IS NULL))) MemMarge ON MemMarge.shop_id = tblSales.shop_id AND MemMarge.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN ")));
				stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id, line_item_id ");
				stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" WHERE  ( shop_id IN (", dataRow[0]), ")) and    (discount_id = 3)and  (('"), Strings.Format(dtpFromDate.Value, style)), "' >= start_date) AND ('"), Strings.Format(dtpFromDate.Value, style)), "' <= end_date OR  end_date IS NULL))) PDistMarge ON PDistMarge.shop_id = tblSales.shop_id AND PDistMarge.line_item_id = tblDefProducts.line_item_id LEFT OUTER JOIN ")));
				stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id, line_item_id ");
				stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" WHERE     ( shop_id IN (", dataRow[0]), ")) and (discount_id = 4) and  (('"), Strings.Format(dtpFromDate.Value, style)), "' >= start_date AND ('"), Strings.Format(dtpFromDate.Value, style)), "' <= end_date OR  end_date IS NULL)))) MktMarge ON MktMarge.shop_id = tblSales.shop_id AND MktMarge.line_item_id = tblDefProducts.line_item_id ")));
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("   WHERE   tblDefShops.shop_id IN (", dataRow[0]), ")")));
				Application.DoEvents();
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" AND tblsales.shop_id IN(", dataRow[0]), ")")));
				}
				stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", ""));
				stringBuilder.AppendLine("  And tblSales.Sale_date <= '" + Strings.Format(dtpToDate.Value, style) + " 23:59:59' And tblSales.Sale_date >= '" + Strings.Format(dtpFromDate.Value, style) + " 00:00:00'");
				stringBuilder.AppendLine("   ) AS tabel GROUP BY shop_id, shop_name, [Retail Discount]) AS tab GROUP BY shop_id, shop_name ORDER BY shop_name ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataRow dataRow2 = new DALReports().ReturnDataRow(stringBuilder.ToString());
				if (dataRow2 != null)
				{
					dataRow[2] = RuntimeHelpers.GetObjectValue(dataRow2["qty"]);
					dataRow[3] = RuntimeHelpers.GetObjectValue(dataRow2["FanNetAmt"]);
					dataRow[10] = RuntimeHelpers.GetObjectValue(dataRow2["ShopShare"]);
				}
				stringBuilder = null;
				stringBuilder = new StringBuilder();
				Application.DoEvents();
				stringBuilder.AppendLine("SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS ToAmount");
				stringBuilder.AppendLine(" FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id");
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(" /* AND  tblAccountTransactions.amount < 0*/ and tblAccountTransactions.shop_id = ", dataRow[0])));
				stringBuilder.AppendLine(" AND tblAccountTransactions.transaction_date <= '" + Strings.Format(dtpToDate.Value.Date, style) + " 23:59:59' AND tblAccountTransactions.transaction_date >= '" + Strings.Format(dtpFromDate.Value.Date, style) + " 00:00:00'");
				stringBuilder.AppendLine(" GROUP BY tblDefAccountHeads.field_name");
				stringBuilder.AppendLine(" HAVING tblDefAccountHeads.field_name = 'Head Office'");
				Application.DoEvents();
				dataRow2 = new DALReports().ReturnDataRow(stringBuilder.ToString());
				if (dataRow2 != null)
				{
					dataRow[4] = Math.Abs(Conversion.Val(dataRow2[1].ToString()));
				}
				dataRow[5] = GetReceivable(Conversions.ToInteger(dataRow[0]), dtpToDate.Value.Date);
				Application.DoEvents();
				Application.DoEvents();
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("SELECT tblStrs.receive_shop_id, SUM(isnull(tblStrItems.receive_quantity,0)) AS StockInQty, SUM(isnull(tblStrItems.receive_quantity * tblDefProductPrice.product_price,0))");
				stringBuilder.AppendLine(" AS TotalAmount FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefProductPrice ON tblDefProductPrice.product_item_id = tblProductItem.product_item_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  ");
				stringBuilder.AppendLine(" Where  " + ctrlProductSelection.WhereString);
				stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" AND  (tblStrs.receive_shop_id = ", dataRow[0]), ") AND (tblStrs.receive_status = 'Received') AND (tblStrs.receive_date between  '"), Strings.Format(dtpFromDate.Value.Date, style)), " 00:00:00' and '"), Strings.Format(dtpToDate.Value.Date, style)), " 23:59:59' )  AND (tblDefProductPrice.end_date IS NULL) ")));
				stringBuilder.AppendLine(" GROUP BY tblStrs.receive_shop_id ORDER BY  tblStrs.receive_shop_id");
				Application.DoEvents();
				Application.DoEvents();
				dataRow2 = new DALReports().ReturnDataRow(stringBuilder.ToString());
				if (dataRow2 != null)
				{
					num2 = Conversion.Val(dataRow2[1].ToString());
					num3 = Conversion.Val(dataRow2[2].ToString());
				}
				else
				{
					num2 = 0.0;
					num3 = 0.0;
				}
				dataRow[6] = num2;
				dataRow[7] = num3;
				Application.DoEvents();
				string stockClosing = GetStockClosing(Conversions.ToString(dataRow[0]), dtpToDate.Value.Date, dtpToDate.Value.Date);
				dataRow2 = new DALReports().GetDataTable(stockClosing)?.Rows[0];
				if (dataRow2 != null)
				{
					num2 = Conversion.Val(dataRow2[1].ToString());
					num3 = Conversion.Val(dataRow2[2].ToString());
				}
				else
				{
					num2 = 0.0;
					num3 = 0.0;
				}
				dataRow[8] = num2;
				dataRow[9] = num3 * GetDiscount(Conversions.ToLong(dataRow[0]));
				dataTable.Rows.Add(dataRow);
			}
			grdAllRecords.DataSource = null;
			if (dataTable.Rows.Count > 0)
			{
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = dataTable;
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.RetrieveStructure();
				TabShopSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				ApplyGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = string.Format("Franchise Movement and Account Report Dated ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				Cursor = Cursors.Default;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
			throw ex2;
		}
	}

	private double GetReceivable(int ShopID, DateTime dtDate)
	{
		try
		{
			DateTime minValue = DateTime.MinValue;
			double num = 0.0;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string style = "yyyy-MM-dd";
			StringBuilder stringBuilder = new StringBuilder();
			if (Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type")) == 2.0)
			{
				stringBuilder.AppendLine("SELECT Dated as LastClosingDate, Frenchise_Closing_PayableTo_HO as LastClosingValue");
				stringBuilder.AppendLine(" FROM TblDefShopOpenBalance");
				stringBuilder.AppendLine(" WHERE Dated = (SELECT MAX(dated) FROM TblDefShopOpenBalance WHERE Shop_id = " + Conversions.ToString(ShopID) + " AND");
				stringBuilder.AppendLine(" DATED < '" + Strings.Format(dtDate.Date, style) + " 00:00:00')");
				stringBuilder.AppendLine(" AND shop_id = " + Conversions.ToString(ShopID));
			}
			else
			{
				stringBuilder.AppendLine("SELECT transaction_time as LastClosingDate, Frenchise_Closing_PayableTo_HO as LastClosingValue");
				stringBuilder.AppendLine(" FROM TblDefShopOpenBalance");
				stringBuilder.AppendLine(" WHERE transaction_time = (SELECT MAX(transaction_time) FROM TblDefShopOpenBalance WHERE Shop_id = " + Conversions.ToString(ShopID) + " AND");
				stringBuilder.AppendLine(" DATED <  '" + Strings.Format(dtDate.Date, style) + " 00:00:00')");
				stringBuilder.AppendLine(" AND shop_id = " + Conversions.ToString(ShopID));
			}
			DataRow dataRow = new DALReports().ReturnDataRow(stringBuilder.ToString());
			if (dataRow != null)
			{
				minValue = Conversions.ToDate(dataRow["LastClosingDate"]);
				num = Conversion.Val(dataRow["LastClosingValue"].ToString());
			}
			else
			{
				minValue = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
				num = 0.0;
			}
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT  tblsales.shop_id ,  SUM(ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)");
			stringBuilder.AppendLine(" * isnull(SalesMarge.Discount,1) - (ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)");
			stringBuilder.AppendLine(" * isnull(PDistMarge.Discount,1) + ISNULL(tblSalesLineItems.mem_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)");
			stringBuilder.AppendLine(" * isnull(MemMarge.Discount,1) + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) * isnull(MktMarge.Discount,1))) AS FanNetAmt ");
			stringBuilder.AppendLine(" FROM         tblDefProducts INNER JOIN");
			stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
			stringBuilder.AppendLine(" tblSales INNER JOIN");
			stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN");
			stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON");
			stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
			stringBuilder.AppendLine(" tblDefShops ON tblSales.shop_id = tblDefShops.shop_id LEFT OUTER JOIN");
			stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id");
			stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
			stringBuilder.AppendLine(" WHERE      (discount_id = 1)and (( '" + Strings.Format(minValue, style) + "' >=start_date ) AND ('" + Strings.Format(minValue, style) + "' <= end_date  OR end_date IS NULL))) SalesMarge ON SalesMarge.shop_id = tblSales.shop_id LEFT OUTER JOIN");
			stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id");
			stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
			stringBuilder.AppendLine(" WHERE      (discount_id = 2)and (('" + Strings.Format(minValue, style) + "' >=start_date) AND ('" + Strings.Format(minValue, style) + "' <= end_date OR end_date IS NULL))) MemMarge ON MemMarge.shop_id = tblSales.shop_id LEFT OUTER JOIN");
			stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id");
			stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
			stringBuilder.AppendLine(" WHERE      (discount_id = 3)and (('" + Strings.Format(minValue, style) + "' >=start_date) AND ('" + Strings.Format(minValue, style) + "' <= end_date OR end_date IS NULL))) PDistMarge ON PDistMarge.shop_id = tblSales.shop_id LEFT OUTER JOIN");
			stringBuilder.AppendLine(" (SELECT     (100- discount_percentage) / 100 AS Discount, shop_id");
			stringBuilder.AppendLine(" From tblDefShopCommissionSharing");
			stringBuilder.AppendLine(" WHERE      (discount_id = 4) and (('" + Strings.Format(minValue, style) + "' >=start_date) AND ('" + Strings.Format(minValue, style) + "' <= end_date OR end_date IS NULL)) ) MktMarge ON MktMarge.shop_id = tblSales.shop_id ");
			stringBuilder.AppendLine(" WHERE   tblsales.shop_id IN (" + Conversions.ToString(ShopID) + ")");
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + Conversions.ToString(ShopID) + ")");
			}
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString);
			stringBuilder.AppendLine(" And tblSales.Sale_date <= '" + Strings.Format(dtpToDate.Value, style) + " 23:59:59' And  tblSales.Sale_date >= '" + Strings.Format(minValue, style) + " 00:00:00'");
			stringBuilder.AppendLine(" GROUP BY tblsales.shop_id   ");
			dataRow = new DALReports().ReturnDataRow(stringBuilder.ToString());
			double num2 = default(double);
			if (dataRow != null)
			{
				num2 = Conversions.ToDouble(dataRow[1]);
			}
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT tblDefAccountHeads.field_name, SUM(tblAccountTransactions.amount) AS ToAmount");
			stringBuilder.AppendLine(" FROM tblDefAccountHeads INNER JOIN tblAccountTransactions ON tblDefAccountHeads.account_id = tblAccountTransactions.account_id");
			stringBuilder.AppendLine(" AND   tblAccountTransactions.shop_id = " + Conversions.ToString(ShopID));
			stringBuilder.AppendLine(" AND tblAccountTransactions.transaction_date <=  '" + Strings.Format(dtDate.Date, style) + " 00:00:00' AND tblAccountTransactions.transaction_date >= '" + Strings.Format(minValue.Date, style) + " 00:00:00' ");
			stringBuilder.AppendLine(" GROUP BY tblDefAccountHeads.field_name");
			stringBuilder.AppendLine(" HAVING tblDefAccountHeads.field_name = 'Head Office'");
			dataRow = new DALReports().ReturnDataRow(stringBuilder.ToString());
			double num3 = 0.0;
			if (dataRow != null)
			{
				num3 = Conversion.Val(dataRow[1].ToString());
			}
			double num4 = num + num2 + num3;
			double num5 = ((Conversion.Val(global::Utility.Utility.GetSystemConfigurationValue("Shift_Type")) != 2.0) ? GetMemFeeNew(Strings.Format(minValue.Date, style), Strings.Format(dtDate.AddDays(1.0).Date, style), ShopID) : GetMemFee(Strings.Format(minValue.Date, style), Strings.Format(dtDate.AddDays(1.0).Date, style), ShopID));
			return num4 + num5;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private double GetMemFee(string TranDate1, string TranDate2, int ShopID)
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT SUM(tblAccountTransactions.amount) AS MemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name In('Membership Cash','Credit Membership') AND tblAccountTransactions.transaction_date > '" + TranDate1 + " 00:00:00'  AND tblAccountTransactions.transaction_date <   '" + TranDate2 + " 00:00:00'  AND tblAccountTransactions.Shop_ID = " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			if (dataRow != null)
			{
				return Conversion.Val(dataRow[0].ToString());
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private double GetMemFeeNew(string TranDate1, string TranDate2, int ShopID)
	{
		try
		{
			string empty = string.Empty;
			empty = "SELECT SUM(tblAccountTransactions.amount) AS MemFee FROM tblAccountTransactions INNER JOIN tblDefAccountHeads ON tblAccountTransactions.account_id = tblDefAccountHeads.account_id WHERE tblDefAccountHeads.field_name In('Membership Cash','Credit Membership') AND tblAccountTransactions.transaction_time > '" + TranDate1 + " 00:00:00'  AND tblAccountTransactions.transaction_time <  '" + TranDate2 + " 00:00:00'  AND tblAccountTransactions.Shop_ID = " + Conversions.ToString(ShopID);
			DataRow dataRow = new DALReports().ReturnDataRow(empty);
			if (dataRow != null)
			{
				return Conversion.Val(dataRow[0].ToString());
			}
			return 0.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string GetStockClosing(string strShopId, DateTime dtSD, DateTime dtED)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string style = "yyyy-MM-dd";
		bool flag = true;
		bool flag2 = true;
		string text = string.Empty;
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine(" SELECT     product_price, tblDefProductPrice.product_item_id");
		stringBuilder2.AppendLine("    From dbo.tblDefProductPrice INNER JOIN    tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN        tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id ");
		stringBuilder2.AppendLine(" Where  " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", ""));
		stringBuilder2.AppendLine(" and (product_price_id IN");
		stringBuilder2.AppendLine("                      ((SELECT     MAX(product_price_id) AS Expr1");
		stringBuilder2.AppendLine("                          From tblDefProductPrice");
		stringBuilder2.AppendLine("                          WHERE     (start_date <= '" + Strings.Format(dtSD, style) + " 23:59:59')");
		stringBuilder2.AppendLine("                          GROUP BY product_item_id)))");
		stringBuilder.AppendLine("Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + strShopId + " AND Status = 'Close' AND (check_date < '" + Strings.Format(dtSD, style) + "')");
		DataRow dataRow = new DALReports().ReturnDataRow(stringBuilder.ToString());
		if (dataRow != null)
		{
			if (dataRow[0] != DBNull.Value)
			{
				DateTime dateTime = Conversions.ToDate(dataRow[0]).AddDays(1.0);
				return " SELECT     " + strShopId + " AS Shop_id, SUM(ClosingStock) AS Opening, SUM(OpeningAmt) AS OpeningAmt  FROM         (SELECT     A.Product_Item_ID, A.ClosingStock, A.ClosingStock * PriceActicle.product_price AS OpeningAmt  FROM          (SELECT     tblShopProductInventory.Product_Item_ID,  SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0)) + SUM(DISTINCT ISNULL(Production.Production, 0)) + SUM(DISTINCT ISNULL(SI.STockIn, 0)) - SUM( DISTINCT ISNULL(SO.STockOut, 0))  - SUM(DISTINCT ISNULL(S.Sales, 0)) + sum(isnull(r.salereturns,0)) AS ClosingStock,  SUM(ISNULL(tblPhysicalInventoryItems.Physical_Quantity, 0) * ISNULL(tblPhysicalInventoryItems.Product_price, 0))  + SUM(DISTINCT ISNULL(Production.ProductionAmt, 0)) + SUM(DISTINCT ISNULL(SI.STockInAmt, 0))  - SUM(DISTINCT ISNULL(0,0)) - SUM(DISTINCT ISNULL(S.SalesAmt, 0)) AS OpeningAmt  FROM          tblShopProductInventory LEFT OUTER JOIN  tblPhysicalInventoryChecks ON tblShopProductInventory.shop_id = tblPhysicalInventoryChecks.shop_id LEFT OUTER JOIN  tblPhysicalInventoryItems ON tblShopProductInventory.shop_id = tblPhysicalInventoryItems.shop_id AND  tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id AND  tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id AND  tblShopProductInventory.Product_Item_ID = tblPhysicalInventoryItems.Product_Item_ID LEFT OUTER JOIN  (SELECT     tblStrs.receive_shop_id AS ShopID, tblStrItems.Product_Item_ID, SUM(tblStrItems.receive_quantity) AS STockIn,  SUM(ISNULL(tblStrItems.receive_quantity * tblStrItems.product_price, 0)) AS STockInAmt,  SUM(ISNULL(tblStrItems.receive_quantity * tblStrItems.cost_price, 0)) AS STockInbAmt  FROM          tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE      (tblStrs.receive_date  BETWEEN  '" + dateTime.ToString("yyyy-MM-dd") + " 00:00:00'  AND  '" + Strings.Format(dtSD, style) + " 00:00:00' )  AND (tblStrs.receive_status = 'Received')  GROUP BY tblStrs.receive_shop_id, tblStrItems.Product_Item_ID  HAVING      (tblStrs.receive_shop_id = " + strShopId + ")) AS SI ON tblShopProductInventory.shop_id = SI.ShopID AND   tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT     tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.Net_Dispatch_qty), 0) AS STockOut,  SUM(ISNULL(tblStrItems.Net_Dispatch_qty, 0) * ISNULL(tblStrItems.cost_price, 0)) AS StockOutbAmt  FROM         tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id  WHERE     (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR  tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date  BETWEEN  '" + dateTime.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 00:00:00' )  GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID  HAVING      (tblStrs.dispatch_shop_id = " + strShopId + ")) AS SO  ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND  tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN  (SELECT     tblSales.shop_id AS ShopID, tblSalesLineItems.Product_Item_ID, SUM(tblSalesLineItems.qty) AS Sales,  SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) AS SalesAmt,  SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) AS SalesbAmt  FROM          tblSales INNER JOIN  tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND  tblSales.shop_id = tblSalesLineItems.shop_id  WHERE      ( tblSales.sale_date  BETWEEN '" + dateTime.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 23:59:59' )  and  (tblSalesLineItems.qty> 0) GROUP BY tblSales.shop_id, tblSalesLineItems.Product_Item_ID  HAVING      (tblSales.shop_id = " + strShopId + ")) AS S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND  tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN  (SELECT     tblSales.shop_id AS ShopID, tblSalesLineItems.Product_Item_ID, SUM(tblSalesLineItems.qty)  * - 1 AS SaleReturns  FROM          tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND  tblSales.shop_id = tblSalesLineItems.shop_id  WHERE      ( tblSales.sale_date  BETWEEN '" + dateTime.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 23:59:59' ) AND (tblSalesLineItems.is_return_item <> 0)  and  (tblSalesLineItems.qty < 0) GROUP BY tblSales.shop_id, tblSalesLineItems.Product_Item_ID  HAVING      (tblSales.shop_id = " + strShopId + ")) AS R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND  tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN  (SELECT     shop_id AS ShopID, Product_Item_ID, SUM(transfer_quantity) AS Production, SUM(transfer_quantity * price)  AS ProductionAmt, SUM(transfer_quantity * Product_Unit_Price) AS ProductionbAmt FROM tblProductionInventory  WHERE      (transaction_date BETWEEN '" + dateTime.ToString("yyyy-MM-dd") + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 23:59:59' )  GROUP BY shop_id, Product_Item_ID HAVING      (shop_id = " + strShopId + "))  AS Production ON tblShopProductInventory.shop_id = Production.ShopID AND  tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID  WHERE      (tblShopProductInventory.shop_id = " + strShopId + ") AND (tblPhysicalInventoryChecks.check_date = '" + dateTime.AddDays(-1.0).ToString("yyyy-MM-dd") + " 23:59:59') AND  (tblPhysicalInventoryChecks.status = 'Close') GROUP BY tblShopProductInventory.Product_Item_ID) AS A INNER JOIN  (SELECT     tblDefProductPrice.product_price, tblDefProductPrice.product_item_id  FROM          tblDefProductPrice INNER JOIN  tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  WHERE      (tblDefProducts.line_item_id IN (2)) AND (tblDefProductPrice.product_price_id IN  ((SELECT     MAX(product_price_id) AS Expr1  FROM tblDefProductPrice  WHERE     (start_date <= '" + Strings.Format(dtSD, style) + "')  GROUP BY product_item_id)))) AS PriceActicle ON A.Product_Item_ID = PriceActicle.product_item_id) AS b ";
			}
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'BUSINESS_START_DATE')");
			dataRow = new DALReports().ReturnDataRow(stringBuilder.ToString());
			text = global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE");
			if (Operators.CompareString(text, "0", TextCompare: false) != 0)
			{
				DateTime dateTime = Conversions.ToDate(text);
				stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("SELECT tblShopProductInventory.Product_Item_ID,  ");
				stringBuilder.AppendLine("  SUM(ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0)  - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0)) AS ClosingStock,");
				stringBuilder.AppendLine("              SUM(DISTINCT ISNULL(Production.ProductionAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutAmt, 0))");
				stringBuilder.AppendLine("             - SUM(DISTINCT ISNULL(S.SalesAmt, 0)) ");
				stringBuilder.AppendLine("            AS OpeningAmt,");
				stringBuilder.AppendLine("              SUM(DISTINCT ISNULL(Production.ProductionbAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInbAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutbAmt, 0))");
				stringBuilder.AppendLine("             - SUM(DISTINCT ISNULL(S.SalesbAmt, 0)) ");
				stringBuilder.AppendLine("            AS OpeningbAmt");
				stringBuilder.AppendLine(" FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt, ");
				stringBuilder.AppendLine("      SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt");
				stringBuilder.AppendLine(" FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN '" + Strings.Format(dateTime, style) + " 00:00:00'  AND  '" + Strings.Format(dtSD, style) + " 00:00:00' ) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + strShopId + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN ");
				stringBuilder.AppendLine(" (SELECT     tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.Net_Dispatch_qty), 0) AS STockOut,  ");
				stringBuilder.AppendLine(" SUM(ISNULL(tblStrItems.Net_Dispatch_qty, 0)) * SUM(DISTINCT ISNULL(tblStrItems.product_price, 0)) AS StockOutAmt,  ");
				stringBuilder.AppendLine(" SUM(ISNULL(tblStrItems.Net_Dispatch_qty, 0) * ISNULL(tblStrItems.cost_price, 0)) AS StockOutbAmt ");
				stringBuilder.AppendLine(" FROM         tblStrs INNER JOIN ");
				stringBuilder.AppendLine(" tblStrItems ON tblStrs.str_id = tblStrItems.str_id ");
				stringBuilder.AppendLine(" WHERE     (tblStrs.dispatch_status = 'Dispatched' OR ");
				stringBuilder.AppendLine(" tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN  '" + Strings.Format(dateTime, style) + " 00:00:00' AND '" + Strings.Format(dtSD, style) + " 00:00:00' ) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + strShopId + ")) SO");
				stringBuilder.AppendLine(" ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID");
				stringBuilder.AppendLine(" LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID ,");
				stringBuilder.AppendLine(" tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE ( tblSales.sale_date  BETWEEN '" + Strings.Format(dateTime, style) + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 23:59:59' ) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID");
				stringBuilder.AppendLine(" HAVING (tblSales.shop_id = " + strShopId + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE ( tblSales.sale_date BETWEEN");
				stringBuilder.AppendLine(" '" + Strings.Format(dateTime, style) + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 23:59:59' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + strShopId + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM");
				stringBuilder.AppendLine(" tblProductionInventory WHERE (transaction_date BETWEEN  '" + Strings.Format(dateTime, style) + " 00:00:00'  AND '" + Strings.Format(dtSD, style) + " 23:59:59' ) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + strShopId + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID");
				stringBuilder.AppendLine(" WHERE tblShopProductInventory.shop_id = " + strShopId + " Group By tblShopProductInventory.Product_Item_ID");
			}
		}
		string result = default(string);
		if (Operators.CompareString(text, "0", TextCompare: false) != 0)
		{
			result = "select  " + strShopId + " as Shop_id, SUM(b.ClosingStock) as Opening,SUM(b.OpeningAmt) as OpeningAmt From ( select A.Product_Item_ID ,A.ClosingStock ,A.ClosingStock * PriceActicle.product_price As OpeningAmt From ( " + stringBuilder.ToString() + ") A INNER JOIN    ( " + stringBuilder2.ToString() + ") PriceActicle ON A.Product_Item_ID = PriceActicle.product_item_id )b  ";
		}
		return result;
	}

	private double GetDiscount(long arg_shop_Id)
	{
		try
		{
			string strSql = "SELECT     discount_percentage FROM  tblDefShopCommissionSharing   WHERE     (shop_id = " + Conversions.ToString(arg_shop_Id) + ") AND (start_date =    (SELECT     MAX(start_date)  FROM     tblDefShopCommissionSharing    WHERE      (start_date <= " + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + ") AND (discount_id = 1) AND (shop_id = " + Conversions.ToString(arg_shop_Id) + "))) AND (discount_id = 1)";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				double num = (100.0 - Conversion.Val(dataRow[0].ToString())) / 100.0;
			}
			return 1.0;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void rptFranchiseMovementANDAccountReport_Leave(object sender, EventArgs e)
	{
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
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

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		if (tbl == null)
		{
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		}
	}
}
