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
public class frmRptInTransitStock : Form, IGeneral
{
	private enum EnumGridDetail
	{
		ProductCode,
		Size,
		Colour,
		Quantity,
		Value,
		Shop,
		CostValue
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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("OptWithShopSummary")]
	private RadioButton _OptWithShopSummary;

	[AccessedThroughProperty("optWithShopDetail")]
	private RadioButton _optWithShopDetail;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("dtpUptoDate")]
	private DateTimePicker _dtpUptoDate;

	[AccessedThroughProperty("grpDateRange")]
	private GroupBox _grpDateRange;

	[AccessedThroughProperty("chkDate")]
	private CheckBox _chkDate;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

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

	internal virtual TabControl TabCategoryWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCategoryWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCategoryWiseSalesReport = value;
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

	internal virtual RadioButton OptWithShopSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptWithShopSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptWithShopSummary = value;
		}
	}

	internal virtual RadioButton optWithShopDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optWithShopDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optWithShopDetail = value;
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

	internal virtual DateTimePicker dtpUptoDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpUptoDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpUptoDate = value;
		}
	}

	internal virtual GroupBox grpDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDateRange = value;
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

	public frmRptInTransitStock()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmRptInTransitStock));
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.OptWithShopSummary = new System.Windows.Forms.RadioButton();
		this.optWithShopDetail = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpDateRange = new System.Windows.Forms.GroupBox();
		this.chkDate = new System.Windows.Forms.CheckBox();
		this.dtpUptoDate = new System.Windows.Forms.DateTimePicker();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpDateRange.SuspendLayout();
		this.TabPgResult.SuspendLayout();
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
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 11;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 40);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 518);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 10;
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.OptWithShopSummary);
		this.GroupBox3.Controls.Add(this.optWithShopDetail);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(5, 432);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(765, 57);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.OptWithShopSummary.Checked = true;
		System.Windows.Forms.RadioButton optWithShopSummary = this.OptWithShopSummary;
		location = new System.Drawing.Point(6, 19);
		optWithShopSummary.Location = location;
		this.OptWithShopSummary.Name = "OptWithShopSummary";
		System.Windows.Forms.RadioButton optWithShopSummary2 = this.OptWithShopSummary;
		size = new System.Drawing.Size(159, 24);
		optWithShopSummary2.Size = size;
		this.OptWithShopSummary.TabIndex = 0;
		this.OptWithShopSummary.TabStop = true;
		this.OptWithShopSummary.Text = "With Shop Summary";
		this.OptWithShopSummary.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton = this.optWithShopDetail;
		location = new System.Drawing.Point(171, 19);
		radioButton.Location = location;
		this.optWithShopDetail.Name = "optWithShopDetail";
		System.Windows.Forms.RadioButton radioButton2 = this.optWithShopDetail;
		size = new System.Drawing.Size(294, 24);
		radioButton2.Size = size;
		this.optWithShopDetail.TabIndex = 2;
		this.optWithShopDetail.Text = "With Shop Detail";
		this.optWithShopDetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(776, 442);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(237, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShopInfo;
		location = new System.Drawing.Point(776, 3);
		groupBox3.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox4 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 429);
		groupBox4.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(2, 19);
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
		size = new System.Drawing.Size(225, 387);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox1.Controls.Add(this.grpDateRange);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(767, 429);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.grpDateRange.Controls.Add(this.chkDate);
		this.grpDateRange.Controls.Add(this.dtpUptoDate);
		System.Windows.Forms.GroupBox groupBox7 = this.grpDateRange;
		location = new System.Drawing.Point(479, 9);
		groupBox7.Location = location;
		this.grpDateRange.Name = "grpDateRange";
		System.Windows.Forms.GroupBox groupBox8 = this.grpDateRange;
		size = new System.Drawing.Size(166, 41);
		groupBox8.Size = size;
		this.grpDateRange.TabIndex = 1;
		this.grpDateRange.TabStop = false;
		this.grpDateRange.Text = "Report Date";
		this.chkDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDate;
		location = new System.Drawing.Point(15, 18);
		checkBox.Location = location;
		this.chkDate.Name = "chkDate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDate;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkDate.TabIndex = 1;
		this.chkDate.UseVisualStyleBackColor = true;
		this.dtpUptoDate.Enabled = false;
		this.dtpUptoDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpUptoDate;
		location = new System.Drawing.Point(36, 15);
		dateTimePicker.Location = location;
		this.dtpUptoDate.Name = "dtpUptoDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpUptoDate;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpUptoDate.TabIndex = 0;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(768, 404);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 492);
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
		size = new System.Drawing.Size(1011, 486);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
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
		size = new System.Drawing.Size(999, 427);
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
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(5, 8);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(308, 24);
		label2.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "D-01 In Transit Stock";
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, -1);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1030, 38);
		panel5.Size = size;
		this.Panel2.TabIndex = 18;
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
		location = new System.Drawing.Point(780, 41);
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
		size = new System.Drawing.Size(241, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 1;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 608);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmRptInTransitStock";
		this.Text = "D-01 In Transit Stock";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpDateRange.ResumeLayout(false);
		this.grpDateRange.PerformLayout();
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
			lstShopInfo.ListItem.DataSource = null;
			lstShopInfo.ListItem.DisplayMember = "Shop";
			lstShopInfo.ListItem.ValueMember = "Shop ID";
			lstShopInfo.ListItem.DataSource = new AtsShopInventoryExceedingDal().GetShops(ModUtlVariables.gObjUserInfo);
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
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[6].Visible = true;
			}
			if (OptWithShopSummary.Checked)
			{
				grdAllRecords.RootTable.Groups.Clear();
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[5].Visible = true;
				grdAllRecords.RootTable.Columns[0].Visible = true;
				grdAllRecords.RootTable.Columns[1].Visible = true;
				grdAllRecords.RootTable.Columns[2].Visible = true;
				grdAllRecords.RootTable.Groups.Clear();
				GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[5]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup);
				grdAllRecords.RootTable.Columns[5].HideWhenGrouped = InheritableBoolean.True;
				GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
				gridEXGroup2.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
				grdAllRecords.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
			}
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"), "1", TextCompare: false) == 0)
			{
				grpShopInfo.Visible = false;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
			else
			{
				grpShopInfo.Visible = true;
				lstShopInfo.ListItem.SelectedIndex = 0;
			}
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				lstShopInfo.ListItem.Focus();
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			string text;
			if (optWithShopDetail.Checked)
			{
				Application.DoEvents();
				text = "Select Shop,Product_code,Sizename,Colorname,sum(Qty) as Qty,sum(Value) as Value,sum([Cost Value]) as [Cost Value] from( ";
				text += "SELECT   tblDefShops.shop_name AS Shop, tblDefProducts.Product_number AS Product_code , tblDefSizes.field_code AS Sizename, ";
				text += " tblDefCombinitions.field_code AS Colorname, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END) AS Qty,";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * (ISNULL(tblStrItems.Product_price, 0))) AS [Value], ";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * (ISNULL(tblStrItems.cost_price, 0))) AS [Cost Value]";
				text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
				Application.DoEvents();
				text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
				text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
				text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
				text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
				Application.DoEvents();
				text += " tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id";
				text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') ";
				if (!chkDate.Checked)
				{
					text += "  AND (tblStrs.receive_status <> 'Received') ";
				}
				else
				{
					text = text + "  AND (tblStrs.dispatch_date <=  '" + Conversions.ToString(dtpUptoDate.Value.Date) + "' ) ";
					text = text + " And (receive_date is null or receive_date > '" + Conversions.ToString(dtpUptoDate.Value.Date) + "') ";
				}
				text = text + " AND (tblStrs.receive_shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND";
				text += " (tblDefProductPrice.end_date IS NULL) AND \r\n";
				text = text + ctrlProductSelection.WhereString + "\r\n";
				text += " GROUP BY tblDefShops.shop_name, tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code,";
				Application.DoEvents();
				text += " tblDefShops.sort_order, tblDefProducts.sort_order, tblDefSizes.sort_order,tblDefCombinitions.sort_order";
				text += " Union ";
				text += "SELECT   tblDefShops.shop_name AS Shop, tblDefProducts.Product_number AS Product_code , tblDefSizes.field_code AS Sizename, ";
				text += " tblDefCombinitions.field_code AS Colorname, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) AS Qty,";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * (ISNULL(tblStrItems.Product_price, 0))) AS [Value], ";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * (ISNULL(tblStrItems.cost_price, 0))) AS [Cost Value]";
				text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
				Application.DoEvents();
				text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
				text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
				text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
				text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
				Application.DoEvents();
				text += " tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id";
				text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') and (tblStrs.str_status <> 'Close') ";
				text += "     AND (tblStrs.str_status <> 'Open') ";
				if (!chkDate.Checked)
				{
					text += "  AND (tblStrs.receive_status = 'Received') ";
				}
				else
				{
					text = text + "  AND (tblStrs.dispatch_date <=  '" + Conversions.ToString(dtpUptoDate.Value.Date) + "' ) ";
					text = text + " And (receive_date is null or receive_date > '" + Conversions.ToString(dtpUptoDate.Value.Date) + "') ";
				}
				text = text + " AND (tblStrs.dispatch_shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND";
				text += " (tblDefProductPrice.end_date IS NULL) AND \r\n";
				text = text + ctrlProductSelection.WhereString + "\r\n";
				text += " GROUP BY tblDefShops.shop_name, tblDefProducts.Product_number, tblDefSizes.field_code, tblDefCombinitions.field_code,";
				Application.DoEvents();
				text += " tblDefProductPrice.product_price, tblDefShops.sort_order, tblDefProducts.sort_order, tblDefSizes.sort_order,tblDefCombinitions.sort_order";
				text += " ) as Intransit  group by Shop,Product_code,Sizename,Colorname ORDER BY Shop ";
			}
			else
			{
				Application.DoEvents();
				text = "select Shop,sum(Qty) as Qty,sum(value) as Value,sum([Cost Value]) as [Cost Value] from (";
				text += "SELECT   tblDefShops.shop_name AS Shop, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END) AS Qty,";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * (ISNULL(tblStrItems.Product_price, 0))) AS [Value], ";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END ) * (ISNULL(tblStrItems.cost_price, 0))) AS [Cost Value]";
				text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
				text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
				text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
				Application.DoEvents();
				text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
				text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
				text += " tblDefShops ON tblStrs.receive_shop_id = tblDefShops.shop_id";
				text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') ";
				if (!chkDate.Checked)
				{
					text += "  AND (tblStrs.receive_status <> 'Received') ";
				}
				else
				{
					text = text + "  AND (tblStrs.dispatch_date <=  '" + Conversions.ToString(dtpUptoDate.Value.Date) + "' ) ";
					text = text + " And (receive_date is null or receive_date > '" + Conversions.ToString(dtpUptoDate.Value.Date) + "') ";
				}
				text = text + " AND (tblStrs.receive_shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND";
				Application.DoEvents();
				text = text + ctrlProductSelection.WhereString + "\r\n";
				text += " GROUP BY tblDefShops.shop_name";
				text += " Union ";
				text += "SELECT   tblDefShops.shop_name AS Shop, sum(CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR  ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) AS Qty, ";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * (ISNULL(tblStrItems.Product_price, 0))) AS [Value], ";
				text += " sum((CASE WHEN (ISNULL(tblStrItems.net_dispatch_qty, 0) = 0 OR ISNULL(tblStrItems.net_dispatch_qty, 0) IS NULL) THEN ISNULL(tblStrItems.dispatch_quantity, 0) ELSE ISNULL(tblStrItems.net_dispatch_qty, 0) END - ISNULL(tblStrItems.receive_quantity, 0)) * (ISNULL(tblStrItems.cost_price, 0))) AS [Cost Value]";
				text += " FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN";
				text += " tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN";
				text += " tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN";
				Application.DoEvents();
				text += " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text += " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN";
				text += " tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN";
				text += " tblDefShops ON tblStrs.dispatch_shop_id = tblDefShops.shop_id";
				text += " WHERE     (tblStrs.dispatch_status <> 'Awaited') and (tblStrs.str_status <> 'Close') ";
				text += "    AND (tblStrs.str_status <> 'Open') ";
				if (!chkDate.Checked)
				{
					text += "  AND (tblStrs.receive_status = 'Received') ";
				}
				else
				{
					text = text + "  AND (tblStrs.dispatch_date <=  '" + Conversions.ToString(dtpUptoDate.Value.Date) + "' ) ";
					text = text + " And (receive_date is null or receive_date > '" + Conversions.ToString(dtpUptoDate.Value.Date) + "') ";
				}
				text = text + " AND (tblStrs.dispatch_shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND";
				text = text + ctrlProductSelection.WhereString + "\r\n";
				text += " GROUP BY tblDefShops.shop_name";
				text += " ) as Intransit  group by shop   ORDER BY  shop";
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable records = new AtsShopInventoryExceedingDal().GetRecords(text);
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.DataSource = records;
			if (grdAllRecords.RecordCount > 0)
			{
				TabCategoryWiseSalesReport.SelectTab(TabPgResult);
				Cursor = Cursors.Default;
				Application.DoEvents();
				ApplyGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = "In Transit Stock";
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
			throw ex2;
		}
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.ShowResetAllButton = true;
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpUptoDate;
			UiCtrlReportTemplate1.ConfigureControl();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalePersonWiseSalesReport_Activated(object sender, EventArgs e)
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

	private void frmSalePersonWiseSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ShowResult();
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				OptWithShopSummary.Checked = true;
				chkDate.Checked = false;
				dtpUptoDate.Value = CBOCollectionDAL.GetServerDateTime();
			}
			else
			{
				OptWithShopSummary.Checked = Conversions.ToBoolean(tbl.Rows.Find(OptWithShopSummary.Name)["Key_Values"]);
				optWithShopDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(optWithShopDetail.Name)["Key_Values"]);
				chkDate.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkDate.Name)["Key_Values"]);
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

	private void chkDate_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDate.Checked)
		{
			dtpUptoDate.Enabled = true;
		}
		else
		{
			dtpUptoDate.Enabled = false;
		}
	}
}
