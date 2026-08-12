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
public class frmVendorBatchWiseStockreport : Form, IGeneral
{
	private enum enumgrdAll
	{
		ProductitemID,
		ProductName,
		ProductCode,
		SupplierNameOrBatchNo,
		OpeningQty,
		OpeningPrice,
		PurchaseQTY,
		PurchasePrice,
		SaleQTY,
		SalePrice,
		BalanceQty,
		BalancePrice
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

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

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabProductSaleReport")]
	private TabControl _TabProductSaleReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GrpGroupWise")]
	private GroupBox _GrpGroupWise;

	[AccessedThroughProperty("rdoSupplier")]
	private RadioButton _rdoSupplier;

	[AccessedThroughProperty("rdoProduct")]
	private RadioButton _rdoProduct;

	[AccessedThroughProperty("grpSupplier")]
	private GroupBox _grpSupplier;

	[AccessedThroughProperty("cboSupplier")]
	private ComboBox _cboSupplier;

	[AccessedThroughProperty("chkQtyOnly")]
	private CheckBox _chkQtyOnly;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	private NameValueCollection mobjControlList;

	private int colcount;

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

	internal virtual TabControl TabProductSaleReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductSaleReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductSaleReport = value;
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

	internal virtual GroupBox GrpGroupWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpGroupWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpGroupWise = value;
		}
	}

	internal virtual RadioButton rdoSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoSupplier = value;
		}
	}

	internal virtual RadioButton rdoProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoProduct = value;
		}
	}

	internal virtual GroupBox grpSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSupplier = value;
		}
	}

	internal virtual ComboBox cboSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSupplier = value;
		}
	}

	internal virtual CheckBox chkQtyOnly
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkQtyOnly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkQtyOnly_CheckedChanged;
			if (_chkQtyOnly != null)
			{
				_chkQtyOnly.CheckedChanged -= value2;
			}
			_chkQtyOnly = value;
			if (_chkQtyOnly != null)
			{
				_chkQtyOnly.CheckedChanged += value2;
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

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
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
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkQtyOnly = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.FlowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
		this.grpSupplier = new System.Windows.Forms.GroupBox();
		this.cboSupplier = new System.Windows.Forms.ComboBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GrpGroupWise = new System.Windows.Forms.GroupBox();
		this.rdoSupplier = new System.Windows.Forms.RadioButton();
		this.rdoProduct = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.btnCancel = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabProductSaleReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.FlowLayoutPanel1.SuspendLayout();
		this.grpSupplier.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GrpGroupWise.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabProductSaleReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.SuspendLayout();
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		System.Drawing.Point location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		System.Drawing.Size size = new System.Drawing.Size(1020, 488);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.chkQtyOnly);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.chkQtyOnly.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkQtyOnly;
		location = new System.Drawing.Point(14, 28);
		checkBox.Location = location;
		this.chkQtyOnly.Name = "chkQtyOnly";
		System.Windows.Forms.CheckBox checkBox2 = this.chkQtyOnly;
		size = new System.Drawing.Size(116, 17);
		checkBox2.Size = size;
		this.chkQtyOnly.TabIndex = 10;
		this.chkQtyOnly.Text = "Quantity fields Only";
		this.chkQtyOnly.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(1, 60);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1011, 421);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 9;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(147, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(856, 34);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.Button button = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button2 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(135, 17);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.FlowLayoutPanel1);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 64);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.FlowLayoutPanel1.Controls.Add(this.grpSupplier);
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel = this.FlowLayoutPanel1;
		location = new System.Drawing.Point(296, 15);
		flowLayoutPanel.Location = location;
		this.FlowLayoutPanel1.Name = "FlowLayoutPanel1";
		System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2 = this.FlowLayoutPanel1;
		size = new System.Drawing.Size(505, 45);
		flowLayoutPanel2.Size = size;
		this.FlowLayoutPanel1.TabIndex = 2;
		this.grpSupplier.Controls.Add(this.cboSupplier);
		System.Windows.Forms.GroupBox groupBox5 = this.grpSupplier;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.grpSupplier.Name = "grpSupplier";
		System.Windows.Forms.GroupBox groupBox6 = this.grpSupplier;
		size = new System.Drawing.Size(290, 42);
		groupBox6.Size = size;
		this.grpSupplier.TabIndex = 3;
		this.grpSupplier.TabStop = false;
		this.grpSupplier.Text = "Supplier";
		this.cboSupplier.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplier.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.cboSupplier.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplier;
		location = new System.Drawing.Point(13, 15);
		comboBox.Location = location;
		this.cboSupplier.Name = "cboSupplier";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplier;
		size = new System.Drawing.Size(263, 21);
		comboBox2.Size = size;
		this.cboSupplier.TabIndex = 4;
		this.cboSupplier.Tag = "IsRequired";
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(12, 15);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(278, 43);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(154, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker5.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GrpGroupWise.Controls.Add(this.rdoSupplier);
		this.GrpGroupWise.Controls.Add(this.rdoProduct);
		System.Windows.Forms.GroupBox grpGroupWise = this.GrpGroupWise;
		location = new System.Drawing.Point(531, 434);
		grpGroupWise.Location = location;
		this.GrpGroupWise.Name = "GrpGroupWise";
		System.Windows.Forms.GroupBox grpGroupWise2 = this.GrpGroupWise;
		size = new System.Drawing.Size(225, 48);
		grpGroupWise2.Size = size;
		this.GrpGroupWise.TabIndex = 2;
		this.GrpGroupWise.TabStop = false;
		this.GrpGroupWise.Text = "Group By";
		this.rdoSupplier.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoSupplier;
		location = new System.Drawing.Point(115, 20);
		radioButton.Location = location;
		this.rdoSupplier.Name = "rdoSupplier";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoSupplier;
		size = new System.Drawing.Size(63, 17);
		radioButton2.Size = size;
		this.rdoSupplier.TabIndex = 0;
		this.rdoSupplier.TabStop = true;
		this.rdoSupplier.Text = "Supplier";
		this.rdoSupplier.UseVisualStyleBackColor = true;
		this.rdoProduct.AutoSize = true;
		this.rdoProduct.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoProduct;
		location = new System.Drawing.Point(18, 20);
		radioButton3.Location = location;
		this.rdoProduct.Name = "rdoProduct";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoProduct;
		size = new System.Drawing.Size(62, 17);
		radioButton4.Size = size;
		this.rdoProduct.TabIndex = 0;
		this.rdoProduct.TabStop = true;
		this.rdoProduct.Text = "Product";
		this.rdoProduct.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox1;
		location = new System.Drawing.Point(5, 73);
		groupBox9.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox1;
		size = new System.Drawing.Size(1006, 356);
		groupBox10.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.Panel2.Controls.Add(this.chkProductGroup);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(768, 325);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(206, 25);
		panel2.Size = size;
		this.Panel2.TabIndex = 15;
		this.chkProductGroup.AutoSize = true;
		this.chkProductGroup.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.chkProductGroup;
		location = new System.Drawing.Point(5, 5);
		checkBox3.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox4 = this.chkProductGroup;
		size = new System.Drawing.Size(131, 17);
		checkBox4.Size = size;
		this.chkProductGroup.TabIndex = 13;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(768, 10);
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
		size = new System.Drawing.Size(232, 308);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 14;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(1, 10);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(1005, 342);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(3, 9);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(479, 24);
		label4.Size = size;
		this.Label2.TabIndex = 18;
		this.Label2.Text = "C-45 Vendor Wise Sales  Report";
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
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1025, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 20;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(778, 434);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 49);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabProductSaleReport.Controls.Add(this.TabPgCriteria);
		this.TabProductSaleReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabProductSaleReport = this.TabProductSaleReport;
		location = new System.Drawing.Point(-3, 42);
		tabProductSaleReport.Location = location;
		System.Windows.Forms.TabControl tabProductSaleReport2 = this.TabProductSaleReport;
		margin = new System.Windows.Forms.Padding(0);
		tabProductSaleReport2.Margin = margin;
		this.TabProductSaleReport.Name = "TabProductSaleReport";
		System.Windows.Forms.TabControl tabProductSaleReport3 = this.TabProductSaleReport;
		location = new System.Drawing.Point(0, 0);
		tabProductSaleReport3.Padding = location;
		this.TabProductSaleReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProductSaleReport4 = this.TabProductSaleReport;
		size = new System.Drawing.Size(1028, 514);
		tabProductSaleReport4.Size = size;
		this.TabProductSaleReport.TabIndex = 19;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.GrpGroupWise);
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
		size = new System.Drawing.Size(1020, 488);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabProductSaleReport);
		this.Name = "frmVendorBatchWiseStockreport";
		this.Text = "Vendor And Batch Wise Sales Report";
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.FlowLayoutPanel1.ResumeLayout(false);
		this.grpSupplier.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GrpGroupWise.ResumeLayout(false);
		this.GrpGroupWise.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabProductSaleReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				for (int i = 4; i < colcount; i += 2)
				{
					grdAllRecords.RootTable.Columns[i].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[i].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[i + 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[i + 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				grdAllRecords.RootTable.Columns[11].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[0].Visible = false;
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
					GridEXGroup gridEXGroup = ((!rdoProduct.Checked) ? new GridEXGroup(grdAllRecords.RootTable.Columns[3]) : new GridEXGroup(grdAllRecords.RootTable.Columns[1]));
					gridEXGroup.GroupPrefix = string.Empty;
					grdAllRecords.RootTable.Groups.Add(gridEXGroup);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(grdAllRecords.RootTable.Columns, null, "Item", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(rdoProduct.Checked, enumgrdAll.ProductName, enumgrdAll.SupplierNameOrBatchNo)) }, null, null, null), null, "HideWhenGrouped", new object[1] { InheritableBoolean.True }, null, null, OptimisticSet: false, RValueBase: true);
				}
				ShowAllQuantityFieldsOnly();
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
			SupplierDAL supplierDAL = new SupplierDAL();
			DataTable all = supplierDAL.GetAll();
			cboSupplier.ValueMember = "Supplier ID";
			cboSupplier.DisplayMember = "Supplier Name";
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = "---Select---";
			all.Rows.InsertAt(dataRow, 0);
			cboSupplier.DataSource = all;
			lstShopInfo.ShowResetAllButton = true;
			lstShopInfo.ShowMagnifierButton = true;
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstShopInfo);
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.lstLineItems.ListItem.SelectedIndex = 0;
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (Operators.ConditionalCompareObjectLess(cboSupplier.SelectedValue, 1, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				cboSupplier.Focus();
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

	private void rptSaletoStockRatio_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmproductReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			frmVendorBatchWiseStockreport objCtrl = new frmVendorBatchWiseStockreport();
			ModUtlGlobalFunctions.ApplyStyleSheet(objCtrl, "frmVendorBatchWiseStockreport");
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			KeyPreview = true;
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

	private void btnSave_Click(object sender, EventArgs e)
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

	public frmVendorBatchWiseStockreport()
	{
		base.KeyDown += rptSaletoStockRatio_KeyDown;
		base.Load += frmproductReport_Load;
		__ENCAddToList(this);
		colcount = 0;
		InitializeComponent();
	}

	private void chkQtyOnly_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			ShowAllQuantityFieldsOnly();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ShowResult()
	{
		try
		{
			grdAllRecords.DataSource = null;
			if (!IsValidate())
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			stringBuilder.AppendLine(" select tblProductItem.Product_Item_id ,tblDefProducts.item_name [Product Name],");
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine("tblDefProducts.product_code as [Product Code],");
			}
			else
			{
				stringBuilder.AppendLine("case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.product_code + '-'+ tbldefsizes.field_code +'-'+tbldefcombinitions.field_code else tblDefProducts.product_code end  as [Product Code],");
			}
			stringBuilder.AppendLine(" '" + cboSupplier.Text + "' AS [Supplier Name]  ");
			stringBuilder.AppendLine(" ,ISNULL(OP.[Purchase Qty], 0) - ISNULL(OS.[Sale Qty], 0) AS [Opening Qty], (ISNULL(OP.[Purchase Qty], 0)  ");
			stringBuilder.AppendLine(" - ISNULL(OS.[Sale Qty], 0)) * ISNULL(tblDefProductPrice.product_price, 0) AS [Opening Price], ISNULL ( P.[Purchase Qty], 0 ) AS [Purchase Qty],  ");
			stringBuilder.AppendLine(" ISNULL(tblDefProductPrice.product_price, 0) * ISNULL(P.[Purchase Qty], 0) AS [Purchase Price], isnull(S.[Sale Qty],0) AS [Sale Qty], ISNULL(S.[Sale Qty], 0)  ");
			stringBuilder.AppendLine(" * ISNULL(tblDefProductPrice.product_price, 0) AS [Sale Price], ISNULL(OP.[Purchase Qty], 0) - ISNULL(OS.[Sale Qty], 0) + ISNULL(P.[Purchase Qty], 0)  ");
			stringBuilder.AppendLine(" - ISNULL(S.[Sale Qty], 0) AS [Balance Qty], (ISNULL(OP.[Purchase Qty], 0) - ISNULL(OS.[Sale Qty], 0) + ISNULL(P.[Purchase Qty], 0)  ");
			stringBuilder.AppendLine(" - ISNULL(S.[Sale Qty], 0)) * ISNULL(tblDefProductPrice.product_price, 0) AS [Balance Price] ");
			stringBuilder.AppendLine(" FROM         (SELECT     tblSalesLineItems.Product_Item_ID, SUM(ISNULL(tblSalesLineItems.qty, 0)) AS [Sale Qty] ");
			stringBuilder.AppendLine(" FROM          tblSalesLineItems INNER JOIN ");
			stringBuilder.AppendLine(" tblSales ON tblSalesLineItems.shop_id = tblSales.shop_id AND tblSalesLineItems.sale_id = tblSales.sale_id ");
			stringBuilder.AppendLine(" WHERE      (tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND   ");
			stringBuilder.AppendLine("  '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "') AND (tblSalesLineItems.shop_id IN ( " + lstShopInfo.SelectedIDs + " )) AND ");
			stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" (tblSalesLineItems.VendorId = ", cboSupplier.SelectedValue), ") ")));
			stringBuilder.AppendLine(" GROUP BY tblSalesLineItems.Product_Item_ID) AS S RIGHT OUTER JOIN ");
			stringBuilder.AppendLine(" (SELECT     tblProductionInventory.Product_Item_ID, SUM(ISNULL(tblProductionInventory.Purchase_qty, 0)) AS [Purchase Qty] ");
			stringBuilder.AppendLine(" FROM          tblProductionInventory INNER JOIN ");
			stringBuilder.AppendLine(" tblSupplierInvoice ON tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND  ");
			stringBuilder.AppendLine(" tblProductionInventory.Batch_No = tblSupplierInvoice.batch_no ");
			stringBuilder.AppendLine(" WHERE      (tblProductionInventory.transaction_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' AND  ");
			stringBuilder.AppendLine("  '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "') AND (tblProductionInventory.shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND  ");
			stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" (tblSupplierInvoice.supplier_id = ", cboSupplier.SelectedValue), ")  ")));
			stringBuilder.AppendLine(" GROUP BY tblProductionInventory.Product_Item_ID) AS P RIGHT OUTER JOIN ");
			stringBuilder.AppendLine(" tblProductItem INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" (SELECT     tblProductionInventory_1.Product_Item_ID, SUM(ISNULL(tblProductionInventory_1.Purchase_qty, 0)) AS [Purchase Qty] ");
			stringBuilder.AppendLine(" FROM          tblProductionInventory AS tblProductionInventory_1 INNER JOIN ");
			stringBuilder.AppendLine(" tblSupplierInvoice AS tblSupplierInvoice_1 ON tblProductionInventory_1.shop_id = tblSupplierInvoice_1.shop_id AND  ");
			stringBuilder.AppendLine(" tblProductionInventory_1.Batch_No = tblSupplierInvoice_1.batch_no ");
			stringBuilder.AppendLine(" WHERE      (tblProductionInventory_1.transaction_date < '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "') AND  ");
			stringBuilder.AppendLine(" (tblProductionInventory_1.shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND ");
			stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" (tblSupplierInvoice_1.supplier_id = ", cboSupplier.SelectedValue), ") ")));
			stringBuilder.AppendLine(" GROUP BY tblProductionInventory_1.Product_Item_ID) AS OP ON tblProductItem.Product_Item_ID = OP.Product_Item_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" (SELECT     tblSalesLineItems_1.Product_Item_ID, SUM(ISNULL(tblSalesLineItems_1.qty, 0)) AS [Sale Qty] ");
			stringBuilder.AppendLine(" FROM          tblSalesLineItems AS tblSalesLineItems_1 INNER JOIN ");
			stringBuilder.AppendLine(" tblSales AS tblSales_1 ON tblSalesLineItems_1.sale_id = tblSales_1.sale_id AND  ");
			stringBuilder.AppendLine(" tblSalesLineItems_1.shop_id = tblSales_1.shop_id ");
			stringBuilder.AppendLine(" WHERE      (tblSales_1.sale_date < '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "') AND (tblSalesLineItems_1.shop_id IN (" + lstShopInfo.SelectedIDs + ")) AND  ");
			stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" (tblSalesLineItems_1.VendorId = ", cboSupplier.SelectedValue), ") ")));
			stringBuilder.AppendLine(" GROUP BY tblSalesLineItems_1.Product_Item_ID) AS OS ON tblProductItem.Product_Item_ID = OS.Product_Item_ID ON  ");
			stringBuilder.AppendLine(" P.Product_Item_ID = tblProductItem.Product_Item_ID ON S.Product_Item_ID = tblProductItem.Product_Item_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ");
			stringBuilder.AppendLine(" where   " + ctrlProductSelection.WhereString);
			stringBuilder.AppendLine(" AND ((P.[Purchase Qty] IS NOT NULL) or (OS.[Sale Qty] IS NOT NULL) OR (S.[Sale Qty] IS NOT NULL) OR (OP.[Purchase Qty] IS NOT NULL)) ");
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			colcount = dataTable.Columns.Count;
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			grdAllRecords.DataSource = dataTable;
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.RetrieveStructure();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
					Application.DoEvents();
					TabProductSaleReport.SelectTab(TabPgResult);
					UiCtrlGridBar1.txtGridTitle.Text = string.Format("Vendor Wise Stock Report ( {0} To {1} )", dtpFromDate.Value.ToString("dd/MMM/yyyy"), dtpToDate.Value.ToString("dd/MMM/yyyy"));
					Application.DoEvents();
					Application.DoEvents();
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void ShowAllQuantityFieldsOnly()
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				if (chkQtyOnly.Checked)
				{
					HideColumns(Show: false);
				}
				else
				{
					HideColumns(Show: true);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void HideColumns(bool Show)
	{
		try
		{
			grdAllRecords.RootTable.Columns[7].Visible = Show;
			grdAllRecords.RootTable.Columns[5].Visible = Show;
			grdAllRecords.RootTable.Columns[9].Visible = Show;
			grdAllRecords.RootTable.Columns[11].Visible = Show;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
