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
public class rptProductRetailPriceReport : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductNo,
		Name,
		Size,
		Combinition,
		Price,
		Disc,
		DiscType,
		DiscountName,
		DiscPrice,
		PicName,
		StartDate,
		EndDate,
		Pic
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("TabProductRetail")]
	private TabControl _TabProductRetail;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("lblDate")]
	private Label _lblDate;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("UiCtrlReportTemplate")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("chkViewDiscProduct")]
	private CheckBox _chkViewDiscProduct;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("chkProductWise")]
	private CheckBox _chkProductWise;

	[AccessedThroughProperty("chkProductPic")]
	private CheckBox _chkProductPic;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("chkDiscountHistory")]
	private CheckBox _chkDiscountHistory;

	[AccessedThroughProperty("Label__")]
	private Label _Label__;

	private NameValueCollection mobjControlList;

	private StringBuilder strQry;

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

	internal virtual TabControl TabProductRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductRetail = value;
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

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
		}
	}

	internal virtual Label lblDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDate = value;
		}
	}

	internal virtual DateTimePicker dtpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDate = value;
		}
	}

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate != null)
			{
				_UiCtrlReportTemplate.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate = value;
			if (_UiCtrlReportTemplate != null)
			{
				_UiCtrlReportTemplate.SelectIndexChange += obj;
			}
		}
	}

	internal virtual CheckBox chkProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductDetail_CheckedChanged;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged -= value2;
			}
			_chkProductDetail = value;
			if (_chkProductDetail != null)
			{
				_chkProductDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkViewDiscProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkViewDiscProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkViewDiscProduct = value;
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

	internal virtual CheckBox chkProductWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductWise = value;
		}
	}

	internal virtual CheckBox chkProductPic
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductPic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkProductPic_CheckedChanged;
			if (_chkProductPic != null)
			{
				_chkProductPic.CheckedChanged -= value2;
			}
			_chkProductPic = value;
			if (_chkProductPic != null)
			{
				_chkProductPic.CheckedChanged += value2;
			}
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

	internal virtual CheckBox chkDiscountHistory
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDiscountHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDiscountHistory_CheckedChanged;
			if (_chkDiscountHistory != null)
			{
				_chkDiscountHistory.CheckedChanged -= value2;
			}
			_chkDiscountHistory = value;
			if (_chkDiscountHistory != null)
			{
				_chkDiscountHistory.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label__
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label__;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label__ = value;
		}
	}

	[DebuggerNonUserCode]
	public rptProductRetailPriceReport()
	{
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		base.KeyDown += frmShopSalesReport_KeyDown;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptProductRetailPriceReport));
		this.Label2 = new System.Windows.Forms.Label();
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
		this.TabProductRetail = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label__ = new System.Windows.Forms.Label();
		this.chkDiscountHistory = new System.Windows.Forms.CheckBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.chkProductPic = new System.Windows.Forms.CheckBox();
		this.chkProductWise = new System.Windows.Forms.CheckBox();
		this.chkViewDiscProduct = new System.Windows.Forms.CheckBox();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.lblDate = new System.Windows.Forms.Label();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate = new Candela.uiCtrlReportTemplate();
		this.Panel3.SuspendLayout();
		this.TabProductRetail.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(3, 3);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(512, 24);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "G-02 Product Retail Price Report";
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
		location = new System.Drawing.Point(0, 551);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		size = new System.Drawing.Size(1027, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 1;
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
		this.TabProductRetail.Controls.Add(this.TabPgCriteria);
		this.TabProductRetail.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabProductRetail = this.TabProductRetail;
		location = new System.Drawing.Point(0, 31);
		tabProductRetail.Location = location;
		System.Windows.Forms.TabControl tabProductRetail2 = this.TabProductRetail;
		margin = new System.Windows.Forms.Padding(0);
		tabProductRetail2.Margin = margin;
		this.TabProductRetail.Name = "TabProductRetail";
		System.Windows.Forms.TabControl tabProductRetail3 = this.TabProductRetail;
		location = new System.Drawing.Point(0, 0);
		tabProductRetail3.Padding = location;
		this.TabProductRetail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProductRetail4 = this.TabProductRetail;
		size = new System.Drawing.Size(1027, 518);
		tabProductRetail4.Size = size;
		this.TabProductRetail.TabIndex = 0;
		this.TabPgCriteria.Controls.Add(this.chkProductGroup);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox6);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1019, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(824, 423);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 2;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(824, 446);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(195, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 3;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.ctrlProductSelection);
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(7, 85);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(811, 400);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 1;
		this.GroupBox6.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(799, 404);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.Label__);
		this.GroupBox3.Controls.Add(this.chkDiscountHistory);
		this.GroupBox3.Controls.Add(this.dtpFromDate);
		this.GroupBox3.Controls.Add(this.chkProductPic);
		this.GroupBox3.Controls.Add(this.chkProductWise);
		this.GroupBox3.Controls.Add(this.chkViewDiscProduct);
		this.GroupBox3.Controls.Add(this.dtpDate);
		this.GroupBox3.Controls.Add(this.lblDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(6, 4);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(812, 75);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.Label__.AutoSize = true;
		System.Windows.Forms.Label label__ = this.Label__;
		location = new System.Drawing.Point(206, 15);
		label__.Location = location;
		this.Label__.Name = "Label__";
		System.Windows.Forms.Label label__2 = this.Label__;
		size = new System.Drawing.Size(13, 13);
		label__2.Size = size;
		this.Label__.TabIndex = 7;
		this.Label__.Text = "_";
		this.chkDiscountHistory.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDiscountHistory;
		location = new System.Drawing.Point(354, 41);
		checkBox3.Location = location;
		this.chkDiscountHistory.Name = "chkDiscountHistory";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDiscountHistory;
		size = new System.Drawing.Size(133, 17);
		checkBox4.Size = size;
		this.chkDiscountHistory.TabIndex = 6;
		this.chkDiscountHistory.Text = "Show Discount History";
		this.chkDiscountHistory.UseVisualStyleBackColor = true;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromDate;
		location = new System.Drawing.Point(84, 16);
		dateTimePicker.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromDate;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.dtpFromDate.TabIndex = 5;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		System.DateTime value = new System.DateTime(2020, 10, 8, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.chkProductPic.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkProductPic;
		location = new System.Drawing.Point(655, 16);
		checkBox5.Location = location;
		this.chkProductPic.Name = "chkProductPic";
		System.Windows.Forms.CheckBox checkBox6 = this.chkProductPic;
		size = new System.Drawing.Size(129, 17);
		checkBox6.Size = size;
		this.chkProductPic.TabIndex = 4;
		this.chkProductPic.Text = "Show Product Picture";
		this.chkProductPic.UseVisualStyleBackColor = true;
		this.chkProductWise.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkProductWise;
		location = new System.Drawing.Point(521, 18);
		checkBox7.Location = location;
		this.chkProductWise.Name = "chkProductWise";
		System.Windows.Forms.CheckBox checkBox8 = this.chkProductWise;
		size = new System.Drawing.Size(125, 17);
		checkBox8.Size = size;
		this.chkProductWise.TabIndex = 3;
		this.chkProductWise.Text = "Product Wise Report";
		this.chkProductWise.UseVisualStyleBackColor = true;
		this.chkViewDiscProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkViewDiscProduct;
		location = new System.Drawing.Point(353, 18);
		checkBox9.Location = location;
		this.chkViewDiscProduct.Name = "chkViewDiscProduct";
		System.Windows.Forms.CheckBox checkBox10 = this.chkViewDiscProduct;
		size = new System.Drawing.Size(158, 17);
		checkBox10.Size = size;
		this.chkViewDiscProduct.TabIndex = 2;
		this.chkViewDiscProduct.Text = "View Only Discounted Items";
		this.chkViewDiscProduct.UseVisualStyleBackColor = true;
		this.dtpDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpDate;
		location = new System.Drawing.Point(225, 16);
		dateTimePicker4.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpDate;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker5.Size = size;
		this.dtpDate.TabIndex = 1;
		this.lblDate.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblDate;
		location = new System.Drawing.Point(2, 20);
		label3.Location = location;
		this.lblDate.Name = "lblDate";
		System.Windows.Forms.Label label4 = this.lblDate;
		size = new System.Drawing.Size(68, 13);
		label4.Size = size;
		this.lblDate.TabIndex = 0;
		this.lblDate.Text = "Date Range ";
		this.TabPgResult.Controls.Add(this.GroupBox8);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1019, 492);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.chkProductDetail);
		this.GroupBox8.Controls.Add(this.grdAllRecords);
		this.GroupBox8.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox8.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox8;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox8;
		size = new System.Drawing.Size(1011, 485);
		groupBox6.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		System.Windows.Forms.CheckBox checkBox11 = this.chkProductDetail;
		location = new System.Drawing.Point(6, 18);
		checkBox11.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox12 = this.chkProductDetail;
		size = new System.Drawing.Size(119, 17);
		checkBox12.Size = size;
		this.chkProductDetail.TabIndex = 8;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 43);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 436);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar obj3 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(131, 11);
		obj3.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj4 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(878, 30);
		obj4.Size = size;
		this.UiCtrlGridBar.TabIndex = 6;
		this.UiCtrlGridBar.TabStop = false;
		this.Panel1.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel1;
		location = new System.Drawing.Point(3, 1);
		panel4.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1020, 27);
		panel5.Size = size;
		this.Panel1.TabIndex = 3;
		this.UiCtrlReportTemplate.AdvanceComments = "";
		this.UiCtrlReportTemplate.AdvanceQuery = "";
		this.UiCtrlReportTemplate.CategoryIDs = "";
		this.UiCtrlReportTemplate.Control = null;
		this.UiCtrlReportTemplate.EndDateTimePicker = null;
		this.UiCtrlReportTemplate.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate.FromDate = dateTime;
		this.UiCtrlReportTemplate.GroupIDs = "";
		this.UiCtrlReportTemplate.HashTable = null;
		this.UiCtrlReportTemplate.IsBasicReport = false;
		this.UiCtrlReportTemplate.LineItemIDs = "";
		Candela.uiCtrlReportTemplate obj5 = this.UiCtrlReportTemplate;
		location = new System.Drawing.Point(749, 28);
		obj5.Location = location;
		this.UiCtrlReportTemplate.Name = "UiCtrlReportTemplate";
		this.UiCtrlReportTemplate.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate.ReportHeader = "";
		this.UiCtrlReportTemplate.ReportReference = "";
		this.UiCtrlReportTemplate.SalePersonIDs = "";
		this.UiCtrlReportTemplate.SalePersonList = null;
		this.UiCtrlReportTemplate.ShopIDs = "";
		this.UiCtrlReportTemplate.ShopList = null;
		Candela.uiCtrlReportTemplate obj6 = this.UiCtrlReportTemplate;
		size = new System.Drawing.Size(275, 22);
		obj6.Size = size;
		this.UiCtrlReportTemplate.StartDateTimePicker = this.dtpDate;
		this.UiCtrlReportTemplate.TabIndex = 2;
		this.UiCtrlReportTemplate.TemplateID = 0;
		this.UiCtrlReportTemplate.TemplateName = "";
		this.UiCtrlReportTemplate.ToDate = dateTime;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1026, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.UiCtrlReportTemplate);
		this.Controls.Add(this.TabProductRetail);
		this.Controls.Add(this.Panel3);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptProductRetailPriceReport";
		this.Text = "G-02 Product Retail Price Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		this.Panel3.ResumeLayout(false);
		this.TabProductRetail.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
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
				chkProductDetail_CheckedChanged(chkProductDetail, null);
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				GridEXTable rootTable = grdAllRecords.RootTable;
				rootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				rootTable.Columns[4].TextAlignment = TextAlignment.Far;
				rootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				rootTable.Columns[5].TextAlignment = TextAlignment.Far;
				rootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
				rootTable.Columns[8].TextAlignment = TextAlignment.Far;
				rootTable = null;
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
				grdAllRecords.RootTable.Columns[9].Visible = false;
				chkProductPic_CheckedChanged(null, null);
				grdAllRecords.RootTable.Columns[10].Visible = chkDiscountHistory.Checked;
				grdAllRecords.RootTable.Columns[11].Visible = chkDiscountHistory.Checked;
				grdAllRecords.RootTable.Columns["Pic"].Visible = chkProductPic.Checked;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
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
		try
		{
			chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
			chkProductDetail_CheckedChanged(chkProductDetail, null);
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
		try
		{
			if (chkDiscountHistory.Checked)
			{
				if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
				{
					dtpFromDate.Value = dtpDate.Value.AddMonths(-1);
				}
			}
			else
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime();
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
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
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
		finally
		{
			strQry = null;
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
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			if (!chkDiscountHistory.Checked)
			{
				stringBuilder.AppendLine("SELECT discount_id,discount_name,discount_start_date,discount_end_date,which_products,which_shops,discount," + global::Utility.Utility.gstrSystemLanguage + " as discount_type,charged_to,tblDefDiscounts.discount_type as DiscType");
				stringBuilder.AppendLine("FROM tblDefDiscounts INNER JOIN cbotableCollection ON tbldefDiscounts.discount_type = cbotableCollection.cboID ");
				stringBuilder.AppendLine("WHERE (discount_start_date <= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "') AND (discount_end_date >= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "') ");
				stringBuilder.AppendLine("And Charged_To = 1 AND cbotableCollection.cboTableName = 'cboDiscountType' ");
			}
			else
			{
				stringBuilder.AppendLine("SELECT discount_id,discount_name,discount_start_date,discount_end_date,which_products,which_shops,discount," + global::Utility.Utility.gstrSystemLanguage + " as discount_type,charged_to,tblDefDiscounts.discount_type as DiscType");
				stringBuilder.AppendLine("FROM tblDefDiscounts INNER JOIN cbotableCollection ON tbldefDiscounts.discount_type = cbotableCollection.cboID ");
				stringBuilder.AppendLine("WHERE ");
				stringBuilder.AppendLine("  ((('" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' between ( convert(datetime, convert(varchar , left(discount_start_date,11),102),102)) and  (convert(datetime, convert(varchar , left(discount_end_date,11),102),102)) ");
				stringBuilder.AppendLine(" Or  '" + dtpDate.Value.ToString("yyyy-MM-dd") + "' between ( convert(datetime, convert(varchar , left(discount_start_date,11),102),102)) and  ( convert(datetime, convert(varchar , left(discount_end_date,11),102),102) )))");
				stringBuilder.AppendLine(" Or ((convert(datetime, convert(varchar , left(discount_start_date,11),102),102) between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'  and '" + dtpDate.Value.ToString("yyyy-MM-dd") + "' ");
				stringBuilder.AppendLine(" Or (convert(datetime, convert(varchar , left(discount_end_date,11),102),102) between '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'  and '" + dtpDate.Value.ToString("yyyy-MM-dd") + "'))))");
				stringBuilder.AppendLine("And Charged_To = 1 AND cbotableCollection.cboTableName = 'cboDiscountType' ");
				stringBuilder.AppendLine(" Order by which_products");
			}
			Application.DoEvents();
			DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
			stringBuilder = null;
			DataTable dataTable = default(DataTable);
			IntPtr callbackData = default(IntPtr);
			DataTable dataTable2 = default(DataTable);
			if (chkDiscountHistory.Checked)
			{
				if (records.Rows.Count != 0)
				{
					foreach (DataRow row in records.Rows)
					{
						if (Operators.ConditionalCompareObjectEqual(row["charged_to"], 1, TextCompare: false))
						{
							if (Operators.ConditionalCompareObjectEqual(row["which_products"], "All", TextCompare: false))
							{
								Application.DoEvents();
								stringBuilder = new StringBuilder();
								if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									stringBuilder.AppendLine("SELECT Product_Info.Product_Item_ID,Product_Info.Product_number AS [Product Code],");
								}
								else
								{
									stringBuilder.AppendLine("SELECT Product_Info.Product_Item_ID,case when Product_Info.isassortmentenabled=1 then Product_Info.Product_number + '-' + Size + '-' + combinition else Product_Info.Product_number end AS [Product Code] ,");
								}
								Application.DoEvents();
								if (chkProductWise.Checked)
								{
									stringBuilder.AppendLine("Product_Info.Product_number, ");
								}
								stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("item_name AS Name,size_name as Size,Color_Name as Color,Product_Price as Price,'", row["Discount"]), "' AS [Discount],'"), row["Discount_type"]), "' AS [Discount Type],")));
								stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" '", row["Discount_name"]), "' as [Discount Name], ")));
								if (Operators.ConditionalCompareObjectEqual(row["DiscType"], 1, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(row["Discount"], " as [Discount Price]")));
								}
								else if (Operators.ConditionalCompareObjectEqual(row["DiscType"], 2, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Price-", row["Discount"]), " as [Discount Price]")));
								}
								else if (Operators.ConditionalCompareObjectEqual(row["DiscType"], 3, TextCompare: false))
								{
									stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Price-((Product_Price*", row["Discount"]), ")/100) as [Discount Price]")));
								}
								stringBuilder.AppendLine(",product_info.product_pic ");
								stringBuilder.AppendLine(" ,'" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_start_date"])).ToString("yyyy-MM-dd") + "' As [Start Date],'" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "' As [End Date] ");
								stringBuilder.AppendLine(" FROM (SELECT tbldeflineitems.isassortmentenabled,tblProductItem.Product_Item_ID,tblDefProducts.item_name,tblDefProducts.Product_number,tblDefSizes.field_code as size,tblDefCombinitions.field_code AS combinition,tblDefSizes.size_id,tblDefCombinitions.combinition_id,tblDefProductPrice.product_price,tblDefProductPrice.start_date, tblDefProductPrice.end_date, tblDefSizes.sort_order AS sizeSort, tblDefCombinitions.Sort_Order AS CombSort, tblDefSizes.field_name as Size_Name,  tblDefCombinitions.field_name as Color_Name  ");
								stringBuilder.AppendLine(" ,tbldefproducts.product_pic  ");
								stringBuilder.AppendLine(" FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblDefCombinitions.Combinition_ID = tblProductItem.combinition_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
								stringBuilder.AppendLine("WHERE (tblDefProducts.Status =1) And " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", "") + " And (('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "' between start_date and isnull(end_date,CASE when (getdate() <'" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "') then '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "' else getDate() end )))) Product_Info ");
								stringBuilder.AppendLine(" ORDER BY product_number, combSort, sizeSort ");
								Application.DoEvents();
								Application.DoEvents();
								dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
								if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
								{
									dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
									Application.DoEvents();
								}
								dataTable.Columns.Remove("Product_Item_ID");
								if (dataTable.Rows.Count != 0)
								{
									Application.DoEvents();
									Application.DoEvents();
									if (chkProductWise.Checked)
									{
										dataTable = ProductWiseReport(dataTable);
									}
									dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
									string text = ModUtlVariables.gstrReportPath + "\\..";
									foreach (DataRow row2 in dataTable.Rows)
									{
										Application.DoEvents();
										if (Operators.CompareString(row2["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
										{
											try
											{
												row2["Pic"] = Image.FromFile(text + "\\Images\\Products\\" + row2["Product_pic"].ToString()).GetThumbnailImage(48, 48, null, callbackData);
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
							}
							else if (Operators.ConditionalCompareObjectEqual(row["which_products"], "Selected", TextCompare: false))
							{
								Application.DoEvents();
								stringBuilder = new StringBuilder();
								if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
								{
									stringBuilder.AppendLine("SELECT  Product_Info.Product_number AS [Product Code],");
								}
								else
								{
									stringBuilder.AppendLine("SELECT case when Product_Info.isassortmentenabled=1 then Product_Info.Product_number + '-' + size + '-' + combinition else Product_Info.Product_number end AS [Product Code] ,");
								}
								Application.DoEvents();
								if (chkProductWise.Checked)
								{
									stringBuilder.AppendLine(" Product_Info.Product_number, ");
								}
								stringBuilder.AppendLine("Product_Info.Product_Item_ID,Product_Info.item_name AS Name,Product_Info.size_name as Size,Product_Info.color_name as Color,Product_Price as Price,ISNULL(Product_Discount_info.discount,0) [Discount],cbotableCollection." + global::Utility.Utility.gstrSystemLanguage + " as [Discount Type],");
								stringBuilder.AppendLine(" Product_Discount_info.Discount_Name as [Discount Name], ");
								stringBuilder.AppendLine("Case Product_Discount_info.discount_type When 1 then ISNULL(Product_Discount_info.discount,0) when 2 then Product_Price-ISNULL(Product_Discount_info.discount,0) When 3 then Product_Price-((Product_Price*ISNULL(Product_Discount_info.discount,0))/100) End as  [Discount Price]");
								stringBuilder.AppendLine(" ,product_info.product_pic ");
								stringBuilder.AppendLine(" ,'" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_start_date"])).ToString("yyyy-MM-dd") + "' As [Start Date],'" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "' As [End Date] ");
								stringBuilder.AppendLine(" FROM (SELECT DP.discount,DP.discount_type,D .discount_start_date,d .discount_end_date,DP.Product_Item_ID, D.Discount_Name");
								stringBuilder.AppendLine(" FROM tblDefDiscounts D INNER JOIN tblDefDiscountProducts DP ON D .discount_id = DP.discount_id ");
								stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" WHERE (D .discount_id = ", row["discount_id"]), "))  Product_Discount_info RIGHT OUTER JOIN ")));
								stringBuilder.AppendLine(" (SELECT tbldeflineitems.isassortmentenabled,tblProductItem.product_item_id, tblDefProducts.item_name,  tblDefProducts.Product_number, tblDefSizes.field_code AS size, tblDefSizes.field_name AS size_name, tblDefCombinitions.field_code AS combinition, tblDefCombinitions.field_name AS Color_Name,  tblDefSizes.sort_order AS sizeSort, tblDefCombinitions.field_code AS CombSort, ");
								stringBuilder.AppendLine(" tblDefSizes.size_id,tblDefCombinitions.combinition_id,tblDefProductPrice.Product_Price,tblDefProductPrice.start_date,tblDefProductPrice.end_date");
								stringBuilder.AppendLine("  ,tbldefproducts.product_pic ");
								stringBuilder.AppendLine(" FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
								Application.DoEvents();
								stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
								stringBuilder.AppendLine(" Where (tblDefProducts.Status = 1) And (('" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "' between start_date and isnull(end_date,CASE when(getdate()<'" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "') then '" + Convert.ToDateTime(RuntimeHelpers.GetObjectValue(row["discount_end_date"])).ToString("yyyy-MM-dd") + "'else getDate() end )))");
								stringBuilder.AppendLine(" And " + ctrlProductSelection.WhereString.Replace("AND tblDefProductPrice.end_date Is Null", "") + ") Product_Info ");
								stringBuilder.AppendLine(" ON Product_Discount_info.Product_Item_ID = Product_Info.product_item_id left outer join");
								stringBuilder.AppendLine(" (select " + global::Utility.Utility.gstrSystemLanguage + ", cboID from cboTableCollection");
								stringBuilder.AppendLine(" where CboTableName = 'cboDiscountType') as cboTableCollection");
								stringBuilder.AppendLine(" ON Product_Discount_info.discount_type = cboTableCollection.CboID ");
								if (chkViewDiscProduct.Checked | (dataTable2 != null))
								{
									stringBuilder.AppendLine("Where NOT Product_Discount_info.discount IS NULL");
								}
								stringBuilder.AppendLine(" ORDER BY product_number, combSort , sizeSort");
								dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
								if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
								{
									Application.DoEvents();
									dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
								}
								dataTable.Columns.Remove("Product_Item_ID");
								if (dataTable.Rows.Count == 0)
								{
									Application.DoEvents();
								}
								else
								{
									Application.DoEvents();
									if (chkProductWise.Checked)
									{
										dataTable = ProductWiseReport(dataTable);
									}
									dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
									string text2 = ModUtlVariables.gstrReportPath + "\\..";
									foreach (DataRow row3 in dataTable.Rows)
									{
										Application.DoEvents();
										if (Operators.CompareString(row3["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
										{
											try
											{
												row3["Pic"] = Image.FromFile(text2 + "\\Images\\Products\\" + row3["Product_pic"].ToString()).GetThumbnailImage(81, 81, null, callbackData).GetThumbnailImage(48, 48, null, callbackData);
											}
											catch (Exception ex3)
											{
												ProjectData.SetProjectError(ex3);
												Exception ex4 = ex3;
												ProjectData.ClearProjectError();
											}
										}
									}
								}
							}
						}
						if (dataTable.Rows.Count > 0)
						{
							if (dataTable2 == null)
							{
								dataTable2 = new DataTable();
								DataColumn column = new DataColumn("Product Code", typeof(string));
								dataTable2.Columns.Add(column);
								DataColumn column2 = new DataColumn("Name", typeof(string));
								dataTable2.Columns.Add(column2);
								DataColumn column3 = new DataColumn("Size", typeof(string));
								dataTable2.Columns.Add(column3);
								DataColumn column4 = new DataColumn("Color", typeof(string));
								dataTable2.Columns.Add(column4);
								DataColumn column5 = new DataColumn("Price", typeof(double));
								dataTable2.Columns.Add(column5);
								DataColumn column6 = new DataColumn("Discount", typeof(double));
								dataTable2.Columns.Add(column6);
								DataColumn column7 = new DataColumn("Discount Type", typeof(string));
								dataTable2.Columns.Add(column7);
								DataColumn column8 = new DataColumn("Discount Name", typeof(string));
								dataTable2.Columns.Add(column8);
								DataColumn column9 = new DataColumn("Discount Price", typeof(double));
								dataTable2.Columns.Add(column9);
								DataColumn column10 = new DataColumn("product_pic", typeof(Image));
								dataTable2.Columns.Add(column10);
								DataColumn column11 = new DataColumn("Pic", typeof(Image));
								dataTable2.Columns.Add(column11);
								DataColumn column12 = new DataColumn("Start Date", typeof(Image));
								dataTable2.Columns.Add(column12);
								DataColumn column13 = new DataColumn("End Date", typeof(Image));
								dataTable2.Columns.Add(column13);
								dataTable2 = dataTable;
							}
							else
							{
								dataTable2.Merge(dataTable, preserveChanges: false, MissingSchemaAction.Ignore);
							}
						}
					}
					if (dataTable2 == null)
					{
						Application.DoEvents();
						grdAllRecords.DataSource = dataTable;
						grdAllRecords.RetrieveStructure();
						ModUtlGlobalFunctions.EndProgressBar(this);
					}
					else
					{
						grdAllRecords.DataSource = dataTable2;
						grdAllRecords.RetrieveStructure();
						ModUtlGlobalFunctions.EndProgressBar(this);
					}
				}
				else
				{
					Application.DoEvents();
					stringBuilder = new StringBuilder();
					if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine("SELECT Product_Item_ID ,   Product_number AS [Product Code],");
					}
					else
					{
						stringBuilder.AppendLine("SELECT Product_Item_ID , case when isassortmentenabled=1 then  Product_number + '-' + Size_code + '-' + Color_Code else Product_number end AS [Product Code] ,");
					}
					Application.DoEvents();
					if (chkProductWise.Checked)
					{
						stringBuilder.AppendLine(" Product_number, ");
					}
					stringBuilder.AppendLine(" item_name as Name,Size_Name as Size,Color_Name as Color,Product_Price as Price,Discount as [Discount],DiscType as [Discount Type], '' as [Discount Name], 0 as [Discount Price]");
					stringBuilder.AppendLine(" ,product_pic ");
					stringBuilder.AppendLine(",'' As [Start Date],'' As [End Date] ");
					stringBuilder.AppendLine(" from (SELECT  tbldeflineitems.isassortmentenabled,tblProductItem.Product_Item_ID,tblDefProducts.Product_number as Product_number, tblDefProducts.item_name ,0 as Discount, '' as DiscType, tblDefSizes.field_code AS Size, tblDefCombinitions.field_code AS Combinition, tblDefProductPrice.product_price as Product_Price, tblDefSizes.sort_order as sizeSort,   tblDefCombinitions.sort_order as CombSort, tblDefSizes.Field_Code as Size_Code, tblDefSizes.Field_Name as Size_Name, tblDefCombinitions.field_code as Color_Code, tblDefCombinitions.field_Name as Color_Name  ");
					stringBuilder.AppendLine(" ,tbldefproducts.product_pic  ");
					stringBuilder.AppendLine(" FROM tblProductItem INNER JOIN tblDefCombinitions ON  tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
					stringBuilder.AppendLine(" AND (tblDefProducts.Status =1) And '" + dtpDate.Value.ToString("yyyy-MM-dd") + "' BETWEEN  convert(datetime , convert(varchar, left(start_date,11),102),102) AND ISNULL( convert(datetime , convert(varchar, left(end_date,11),102),102), '" + dtpDate.Value.ToString("yyyy-MM-dd") + "') And " + ctrlProductSelection.WhereString + ") subQry ");
					if (chkViewDiscProduct.Checked)
					{
						stringBuilder.AppendLine("Where Discount <> 0 ");
					}
					stringBuilder.AppendLine(" ORDER BY product_number, combSort, sizeSort");
					Application.DoEvents();
					dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						Application.DoEvents();
						dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
					}
					dataTable.Columns.Remove("Product_Item_ID");
					Application.DoEvents();
					Application.DoEvents();
					if (chkProductWise.Checked)
					{
						dataTable = ProductWiseReport(dataTable);
					}
					dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
					string text3 = ModUtlVariables.gstrReportPath + "\\..";
					foreach (DataRow row4 in dataTable.Rows)
					{
						Application.DoEvents();
						if (Operators.CompareString(row4["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
						{
							try
							{
								row4["Pic"] = Image.FromFile(text3 + "\\Images\\Products\\" + row4["Product_pic"].ToString()).GetThumbnailImage(48, 48, null, callbackData);
							}
							catch (Exception ex5)
							{
								ProjectData.SetProjectError(ex5);
								Exception ex6 = ex5;
								ProjectData.ClearProjectError();
							}
						}
					}
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
				}
			}
			else if (records.Rows.Count != 0)
			{
				if (Operators.ConditionalCompareObjectEqual(records.Rows[0]["charged_to"], 1, TextCompare: false))
				{
					if (Operators.ConditionalCompareObjectEqual(records.Rows[0]["which_products"], "All", TextCompare: false))
					{
						Application.DoEvents();
						stringBuilder = new StringBuilder();
						if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							stringBuilder.AppendLine("SELECT Product_Info.Product_Item_ID,Product_Info.Product_number AS [Product Code],");
						}
						else
						{
							stringBuilder.AppendLine("SELECT Product_Info.Product_Item_ID,case when Product_Info.isassortmentenabled=1 then Product_Info.Product_number + '-' + Size + '-' + combinition else Product_Info.Product_number end AS [Product Code] ,");
						}
						Application.DoEvents();
						if (chkProductWise.Checked)
						{
							stringBuilder.AppendLine("Product_Info.Product_number, ");
						}
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("item_name AS Name,size_name as Size,Color_Name as Color,Product_Price as Price,'", records.Rows[0]["Discount"]), "' AS [Discount],'"), records.Rows[0]["Discount_type"]), "' AS [Discount Type],")));
						stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" '", records.Rows[0]["Discount_name"]), "' as [Discount Name], ")));
						if (Operators.ConditionalCompareObjectEqual(records.Rows[0]["DiscType"], 1, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(records.Rows[0]["Discount"], " as [Discount Price]")));
						}
						else if (Operators.ConditionalCompareObjectEqual(records.Rows[0]["DiscType"], 2, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Price-", records.Rows[0]["Discount"]), " as [Discount Price]")));
						}
						else if (Operators.ConditionalCompareObjectEqual(records.Rows[0]["DiscType"], 3, TextCompare: false))
						{
							stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Price-((Product_Price*", records.Rows[0]["Discount"]), ")/100) as [Discount Price]")));
						}
						stringBuilder.AppendLine(",product_info.product_pic ");
						stringBuilder.AppendLine(" FROM (SELECT tbldeflineitems.isassortmentenabled,tblProductItem.Product_Item_ID,tblDefProducts.item_name,tblDefProducts.Product_number,tblDefSizes.field_code as size,tblDefCombinitions.field_code AS combinition,tblDefSizes.size_id,tblDefCombinitions.combinition_id,tblDefProductPrice.product_price,tblDefProductPrice.start_date, tblDefProductPrice.end_date, tblDefSizes.sort_order AS sizeSort, tblDefCombinitions.Sort_Order AS CombSort, tblDefSizes.field_name as Size_Name,  tblDefCombinitions.field_name as Color_Name  ");
						stringBuilder.AppendLine(" ,tbldefproducts.product_pic  ");
						stringBuilder.AppendLine(" FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN tblDefCombinitions ON tblDefCombinitions.Combinition_ID = tblProductItem.combinition_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
						stringBuilder.AppendLine("WHERE (tblDefProducts.Status =1) And " + ctrlProductSelection.WhereString + ") Product_Info");
						stringBuilder.AppendLine(" ORDER BY product_number, combSort, sizeSort ");
						Application.DoEvents();
						Application.DoEvents();
						dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
						if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
						{
							dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
							Application.DoEvents();
						}
						dataTable.Columns.Remove("Product_Item_ID");
						if (dataTable.Rows.Count == 0)
						{
							Application.DoEvents();
							Application.DoEvents();
							grdAllRecords.DataSource = dataTable;
							grdAllRecords.RetrieveStructure();
							ModUtlGlobalFunctions.EndProgressBar(this);
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
						}
						else
						{
							Application.DoEvents();
							Application.DoEvents();
							if (chkProductWise.Checked)
							{
								dataTable = ProductWiseReport(dataTable);
							}
							dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
							string text4 = ModUtlVariables.gstrReportPath + "\\..";
							foreach (DataRow row5 in dataTable.Rows)
							{
								Application.DoEvents();
								if (Operators.CompareString(row5["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
								{
									try
									{
										row5["Pic"] = Image.FromFile(text4 + "\\Images\\Products\\" + row5["Product_pic"].ToString()).GetThumbnailImage(48, 48, null, callbackData);
									}
									catch (Exception ex7)
									{
										ProjectData.SetProjectError(ex7);
										Exception ex8 = ex7;
										ProjectData.ClearProjectError();
									}
								}
							}
							grdAllRecords.DataSource = dataTable;
							grdAllRecords.RetrieveStructure();
						}
					}
					else if (Operators.ConditionalCompareObjectEqual(records.Rows[0]["which_products"], "Selected", TextCompare: false))
					{
						Application.DoEvents();
						stringBuilder = new StringBuilder();
						if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							stringBuilder.AppendLine("SELECT  Product_Info.Product_number AS [Product Code],");
						}
						else
						{
							stringBuilder.AppendLine("SELECT case when Product_Info.isassortmentenabled=1 then Product_Info.Product_number + '-' + size + '-' + combinition else Product_Info.Product_number end AS [Product Code] ,");
						}
						Application.DoEvents();
						if (chkProductWise.Checked)
						{
							stringBuilder.AppendLine(" Product_Info.Product_number, ");
						}
						stringBuilder.AppendLine("Product_Info.Product_Item_ID,Product_Info.item_name AS Name,Product_Info.size_name as Size,Product_Info.color_name as Color,Product_Price as Price,ISNULL(Product_Discount_info.discount,0) [Discount],cbotableCollection." + global::Utility.Utility.gstrSystemLanguage + " as [Discount Type],");
						stringBuilder.AppendLine(" Product_Discount_info.Discount_Name as [Discount Name], ");
						stringBuilder.AppendLine("Case Product_Discount_info.discount_type When 1 then ISNULL(Product_Discount_info.discount,0) when 2 then Product_Price-ISNULL(Product_Discount_info.discount,0) When 3 then Product_Price-((Product_Price*ISNULL(Product_Discount_info.discount,0))/100) End as  [Discount Price]");
						stringBuilder.AppendLine(" ,product_info.product_pic ");
						stringBuilder.AppendLine(" FROM (SELECT DP.discount,DP.discount_type,D .discount_start_date,d .discount_end_date,DP.Product_Item_ID, D.Discount_Name");
						stringBuilder.AppendLine(" FROM tblDefDiscounts D INNER JOIN tblDefDiscountProducts DP ON D .discount_id = DP.discount_id ");
						stringBuilder.AppendLine(" WHERE (D .discount_start_date <= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "') AND (D .discount_end_date >= '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'))  Product_Discount_info RIGHT OUTER JOIN ");
						stringBuilder.AppendLine(" (SELECT tbldeflineitems.isassortmentenabled,tblProductItem.product_item_id, tblDefProducts.item_name,  tblDefProducts.Product_number, tblDefSizes.field_code AS size, tblDefSizes.field_name AS size_name, tblDefCombinitions.field_code AS combinition, tblDefCombinitions.field_name AS Color_Name,  tblDefSizes.sort_order AS sizeSort, tblDefCombinitions.field_code AS CombSort, ");
						stringBuilder.AppendLine(" tblDefSizes.size_id,tblDefCombinitions.combinition_id,tblDefProductPrice.Product_Price,tblDefProductPrice.start_date,tblDefProductPrice.end_date");
						stringBuilder.AppendLine("  ,tbldefproducts.product_pic ");
						stringBuilder.AppendLine(" FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
						Application.DoEvents();
						stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
						stringBuilder.AppendLine(" Where (tblDefProducts.Status = 1) And '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' >= start_date And (('" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' <= end_date) OR (end_date IS NULL))");
						stringBuilder.AppendLine(" And " + ctrlProductSelection.WhereString + ") Product_Info ");
						stringBuilder.AppendLine(" ON Product_Discount_info.Product_Item_ID = Product_Info.product_item_id left outer join");
						stringBuilder.AppendLine(" (select " + global::Utility.Utility.gstrSystemLanguage + ", cboID from cboTableCollection");
						stringBuilder.AppendLine(" where CboTableName = 'cboDiscountType') as cboTableCollection");
						stringBuilder.AppendLine(" ON Product_Discount_info.discount_type = cboTableCollection.CboID ");
						if (chkViewDiscProduct.Checked)
						{
							stringBuilder.AppendLine("Where NOT Product_Discount_info.discount IS NULL");
						}
						stringBuilder.AppendLine(" ORDER BY product_number, combSort , sizeSort");
						dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
						if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
						{
							Application.DoEvents();
							dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
						}
						dataTable.Columns.Remove("Product_Item_ID");
						if (dataTable.Rows.Count == 0)
						{
							Application.DoEvents();
							grdAllRecords.DataSource = dataTable;
							grdAllRecords.RetrieveStructure();
							ModUtlGlobalFunctions.EndProgressBar(this);
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
						}
						else
						{
							Application.DoEvents();
							if (chkProductWise.Checked)
							{
								dataTable = ProductWiseReport(dataTable);
							}
							dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
							string text5 = ModUtlVariables.gstrReportPath + "\\..";
							foreach (DataRow row6 in dataTable.Rows)
							{
								Application.DoEvents();
								if (Operators.CompareString(row6["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
								{
									try
									{
										row6["Pic"] = Image.FromFile(text5 + "\\Images\\Products\\" + row6["Product_pic"].ToString()).GetThumbnailImage(81, 81, null, callbackData).GetThumbnailImage(48, 48, null, callbackData);
									}
									catch (Exception ex9)
									{
										ProjectData.SetProjectError(ex9);
										Exception ex10 = ex9;
										ProjectData.ClearProjectError();
									}
								}
							}
							grdAllRecords.DataSource = dataTable;
							grdAllRecords.RetrieveStructure();
						}
					}
				}
			}
			else
			{
				Application.DoEvents();
				stringBuilder = new StringBuilder();
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine("SELECT Product_Item_ID ,   Product_number AS [Product Code],");
				}
				else
				{
					stringBuilder.AppendLine("SELECT Product_Item_ID , case when isassortmentenabled=1 then  Product_number + '-' + Size_code + '-' + Color_Code else Product_number end AS [Product Code] ,");
				}
				Application.DoEvents();
				if (chkProductWise.Checked)
				{
					stringBuilder.AppendLine(" Product_number, ");
				}
				stringBuilder.AppendLine(" item_name as Name,Size_Name as Size,Color_Name as Color,Product_Price as Price,Discount as [Discount],DiscType as [Discount Type], '' as [Discount Name], 0 as [Discount Price]");
				stringBuilder.AppendLine(" ,product_pic ");
				stringBuilder.AppendLine(",'' As [Start Date],'' As [End Date] ");
				stringBuilder.AppendLine(" from (SELECT  tbldeflineitems.isassortmentenabled,tblProductItem.Product_Item_ID,tblDefProducts.Product_number as Product_number, tblDefProducts.item_name ,0 as Discount, '' as DiscType, tblDefSizes.field_code AS Size, tblDefCombinitions.field_code AS Combinition, tblDefProductPrice.product_price as Product_Price, tblDefSizes.sort_order as sizeSort,   tblDefCombinitions.sort_order as CombSort, tblDefSizes.Field_Code as Size_Code, tblDefSizes.Field_Name as Size_Name, tblDefCombinitions.field_code as Color_Code, tblDefCombinitions.field_Name as Color_Name  ");
				stringBuilder.AppendLine(" ,tbldefproducts.product_pic  ");
				stringBuilder.AppendLine(" FROM tblProductItem INNER JOIN tblDefCombinitions ON  tblProductItem.Combinition_ID = tblDefCombinitions.combinition_id INNER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
				stringBuilder.AppendLine(" AND (tblDefProducts.Status =1) And '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "' BETWEEN  convert(datetime , convert(varchar, left(start_date,11),102),102) AND ISNULL( convert(datetime , convert(varchar, left(end_date,11),102),102), '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "') And " + ctrlProductSelection.WhereString + ") subQry ");
				if (chkViewDiscProduct.Checked)
				{
					stringBuilder.AppendLine("Where Discount <> 0 ");
				}
				stringBuilder.AppendLine(" ORDER BY product_number, combSort, sizeSort");
				Application.DoEvents();
				dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					Application.DoEvents();
					dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
				}
				dataTable.Columns.Remove("Product_Item_ID");
				Application.DoEvents();
				Application.DoEvents();
				if (chkProductWise.Checked)
				{
					dataTable = ProductWiseReport(dataTable);
				}
				dataTable.Columns.Add(new DataColumn("Pic", typeof(Image)));
				string text6 = ModUtlVariables.gstrReportPath + "\\..";
				foreach (DataRow row7 in dataTable.Rows)
				{
					Application.DoEvents();
					if (Operators.CompareString(row7["Product_Pic"].ToString(), string.Empty, TextCompare: false) != 0)
					{
						try
						{
							row7["Pic"] = Image.FromFile(text6 + "\\Images\\Products\\" + row7["Product_pic"].ToString()).GetThumbnailImage(48, 48, null, callbackData);
						}
						catch (Exception ex11)
						{
							ProjectData.SetProjectError(ex11);
							Exception ex12 = ex11;
							ProjectData.ClearProjectError();
						}
					}
				}
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			Application.DoEvents();
			if ((dataTable.Rows.Count > 0) | (dataTable2 != null))
			{
				TabProductRetail.SelectTab(TabPgResult);
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			ApplyGridSettings();
			if (chkDiscountHistory.Checked)
			{
				UiCtrlGridBar.txtGridTitle.Text = "Product Price List Report Dated ( " + dtpFromDate.Value.ToString("dd/MMM/yyyy") + " to " + dtpDate.Value.ToString("dd/MMM/yyyy") + " )";
			}
			else
			{
				UiCtrlGridBar.txtGridTitle.Text = "Product Price List Report Dated ( " + dtpFromDate.Value.ToString("dd/MMM/yyyy") + " )";
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex13)
		{
			ProjectData.SetProjectError(ex13);
			Exception ex14 = ex13;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex14;
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private DataTable ProductWiseReport(DataTable result)
	{
		checked
		{
			try
			{
				DataTable dataTable = result.Clone();
				int num = result.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					DataRow[] array = result.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_number = '", result.Rows[num2]["Product_number"]), "'")), "Product_number");
					if (array.Length > 0)
					{
						dataTable.ImportRow(array[0]);
						if (array.Length > 1)
						{
							num2 = num2 + array.Length - 1;
						}
					}
					num2++;
				}
				dataTable.Columns.Remove("Product_number");
				dataTable.AcceptChanges();
				return dataTable;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private string WhereClause()
	{
		string result = default(string);
		return result;
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			chkDiscountHistory.Checked = false;
			dtpDate.Visible = false;
			lblDate.Text = "Date ";
			Label__.Visible = false;
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			SetConfigurationBaseSetting();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate.ConfigureControl();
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

	private void frmShopSalesReport_KeyDown(object sender, KeyEventArgs e)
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
				UiCtrlReportTemplate.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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
			if (chkDiscountHistory.Checked && DateTime.Compare(dtpFromDate.Value.Date, dtpDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
			}
			else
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			string name = checkBox.Name;
			if (Operators.CompareString(name, chkProductDetail.Name, TextCompare: false) == 0 && grdAllRecords.RootTable != null)
			{
				grdAllRecords.RootTable.Columns[1].Visible = checkBox.Checked;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[2].Visible = false;
					grdAllRecords.RootTable.Columns[3].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[2].Visible = checkBox.Checked;
					grdAllRecords.RootTable.Columns[3].Visible = checkBox.Checked;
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

	private void txtProductNo_Leave(object sender, EventArgs e)
	{
	}

	private void txtSize_Leave(object sender, EventArgs e)
	{
	}

	private void txtColor_Leave(object sender, EventArgs e)
	{
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate.cmbTemplate.SelectedIndex == 0)
			{
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				dtpDate.Value = CBOCollectionDAL.GetServerDateTime();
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				frmImageViewer frmImageViewer2 = new frmImageViewer();
				if (Operators.CompareString(grdAllRecords.GetRow().Cells[12].Text, string.Empty, TextCompare: false) != 0)
				{
					frmImageViewer2.ImageSource = Image.FromFile(ModUtlVariables.gstrReportPath + "\\..\\Images\\Products\\" + grdAllRecords.GetRow().Cells[9].Text);
					frmImageViewer2.ShowDialog();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkProductPic_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkProductPic.Checked)
			{
				grdAllRecords.RootTable.Columns[12].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[12].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void chkDiscountHistory_CheckedChanged(object sender, EventArgs e)
	{
		if (chkDiscountHistory.Checked)
		{
			dtpDate.Visible = true;
			lblDate.Text = "Date Range";
			Label__.Visible = true;
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = dtpDate.Value.AddMonths(-1);
			}
		}
		else
		{
			dtpDate.Visible = false;
			lblDate.Text = "Date ";
			Label__.Visible = false;
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime();
		}
	}
}
