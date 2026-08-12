using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmExportProdForLoader : Form, IGeneral
{
	private enum EnumGrid
	{
		prodCode,
		prodname,
		category,
		subcategory,
		prodGroup,
		prodVariabl1,
		prodVariabl4,
		prodVariabl2,
		prodVariabl3,
		prodVariabl5,
		calndrseason,
		acquiretype,
		purchasetype,
		supplier,
		supplieropening,
		comments,
		prodprice,
		costprice,
		barcode1,
		purconfactor,
		creationdate,
		numofpieces,
		manufacture,
		barcode2,
		barcode3,
		barcode4,
		barcode5,
		vendorcode,
		HSCode,
		SalesTax,
		VAT,
		TaxAtRetailPrice,
		VATType,
		TechnicalDetails,
		InternalComments,
		size,
		sizecode,
		color,
		colorcode
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("tabExportProd")]
	private TabControl _tabExportProd;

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

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("chkLastGRN")]
	private CheckBox _chkLastGRN;

	[AccessedThroughProperty("chkWeightedAvgCost")]
	private CheckBox _chkWeightedAvgCost;

	private NameValueCollection mobjControlList;

	private int LineItemID;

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

	internal virtual TabControl tabExportProd
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabExportProd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabExportProd = value;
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

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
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

	internal virtual CheckBox chkLastGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLastGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkLastGRN_CheckedChanged;
			if (_chkLastGRN != null)
			{
				_chkLastGRN.CheckedChanged -= value2;
			}
			_chkLastGRN = value;
			if (_chkLastGRN != null)
			{
				_chkLastGRN.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkWeightedAvgCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWeightedAvgCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkWeightedAvgCost_CheckedChanged;
			if (_chkWeightedAvgCost != null)
			{
				_chkWeightedAvgCost.CheckedChanged -= value2;
			}
			_chkWeightedAvgCost = value;
			if (_chkWeightedAvgCost != null)
			{
				_chkWeightedAvgCost.CheckedChanged += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmExportProdForLoader()
	{
		base.FormClosing += frmExportProdForLoader_FormClosing;
		base.KeyDown += frmExportProdForLoader_KeyDown;
		base.Load += frmExportProdForLoader_Load;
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
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.chkLastGRN = new System.Windows.Forms.CheckBox();
		this.chkWeightedAvgCost = new System.Windows.Forms.CheckBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.tabExportProd = new System.Windows.Forms.TabControl();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.TabPage1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.tabExportProd.SuspendLayout();
		this.TabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPage1.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		System.Drawing.Point location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		System.Drawing.Size size = new System.Drawing.Size(1016, 528);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Criteria";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox10.Controls.Add(this.chkLastGRN);
		this.GroupBox10.Controls.Add(this.chkWeightedAvgCost);
		this.GroupBox10.Controls.Add(this.btnGenerateReport);
		this.GroupBox10.Controls.Add(this.ctrlProductSelection);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox10;
		location = new System.Drawing.Point(8, 6);
		groupBox.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox10;
		size = new System.Drawing.Size(1001, 516);
		groupBox2.Size = size;
		this.GroupBox10.TabIndex = 44;
		this.GroupBox10.TabStop = false;
		this.chkLastGRN.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkLastGRN;
		location = new System.Drawing.Point(635, 25);
		checkBox.Location = location;
		this.chkLastGRN.Name = "chkLastGRN";
		System.Windows.Forms.CheckBox checkBox2 = this.chkLastGRN;
		size = new System.Drawing.Size(73, 17);
		checkBox2.Size = size;
		this.chkLastGRN.TabIndex = 36;
		this.chkLastGRN.Text = "Last GRN";
		this.chkLastGRN.UseVisualStyleBackColor = true;
		this.chkWeightedAvgCost.AutoSize = true;
		this.chkWeightedAvgCost.Checked = true;
		this.chkWeightedAvgCost.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox3 = this.chkWeightedAvgCost;
		location = new System.Drawing.Point(511, 25);
		checkBox3.Location = location;
		this.chkWeightedAvgCost.Name = "chkWeightedAvgCost";
		System.Windows.Forms.CheckBox checkBox4 = this.chkWeightedAvgCost;
		size = new System.Drawing.Size(118, 17);
		checkBox4.Size = size;
		this.chkWeightedAvgCost.TabIndex = 35;
		this.chkWeightedAvgCost.Text = "Weighted Avg Cost";
		this.chkWeightedAvgCost.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 471);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(225, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 34;
		this.btnGenerateReport.Text = "Generate Lodaer";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ctrlProductSelection.ImeMode = System.Windows.Forms.ImeMode.NoControl;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(989, 491);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.tabExportProd.Controls.Add(this.TabPage1);
		this.tabExportProd.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabControl = this.tabExportProd;
		location = new System.Drawing.Point(0, 1);
		tabControl.Location = location;
		this.tabExportProd.Name = "tabExportProd";
		this.tabExportProd.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabExportProd;
		size = new System.Drawing.Size(1024, 554);
		tabControl2.Size = size;
		this.tabExportProd.TabIndex = 0;
		this.TabPage2.Controls.Add(this.grdAllRecords);
		this.TabPage2.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		size = new System.Drawing.Size(1016, 528);
		tabPage5.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Export Product For Candela Loader";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 57);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1010, 464);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 42;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 4);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1003, 43);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 40;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(992, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 40;
		this.UiCtrlGridBar1.TabStop = false;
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
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 33;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(946, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 7;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabExportProd);
		this.KeyPreview = true;
		this.Name = "frmExportProdForLoader";
		this.Text = "Export Product For Candela Loader";
		this.TabPage1.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox10.PerformLayout();
		this.tabExportProd.ResumeLayout(false);
		this.TabPage2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[17].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[19].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[29].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[30].TextAlignment = TextAlignment.Far;
				grdAllRecords.ScrollBars = Janus.Windows.GridEX.ScrollBars.Both;
				grdAllRecords.RootTable.TotalRow = InheritableBoolean.False;
				int num = 0;
				int num2 = grdAllRecords.RootTable.Columns.Count - 1;
				num = 0;
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 <= num4)
					{
						grdAllRecords.RootTable.Columns[num].AutoSize();
						num++;
						continue;
					}
					break;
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
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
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
			ctrlProductSelection.ConfigureControl();
			ctrlProductSelection.lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new DataTable();
			LineItemID = Convert.ToInt32(RuntimeHelpers.GetObjectValue(ctrlProductSelection.lstLineItems.ListItem.SelectedValue));
			DataRowView dataRowView = (DataRowView)ctrlProductSelection.lstLineItems.ListItem.SelectedItem;
			stringBuilder.AppendLine("SELECT tblDefProducts.Product_number AS [Product Number], tblDefProducts.item_name ");
			stringBuilder.AppendLine("AS [Product Name],tblDefCategory.field_name AS [Category], tblDefDefects.field_name AS [Sub Category], ");
			stringBuilder.AppendLine("tblDefProductGroups.field_name AS [Product Group],tblDefAgeGroups.field_name AS [Product Variable1],");
			stringBuilder.AppendLine("cboProductGender.field_name AS [Product Variabel4],tblDefPackagingCodes.field_name AS [Product Variable2],");
			stringBuilder.AppendLine(" cboProductLifeType.field_name AS [Product Variable3],tblDefProductValueAdditionBy_2.Field_Name AS [Product Variable5],");
			stringBuilder.AppendLine("tblDefCalendarSeasons.field_name AS [Calendar Season], a1.ENGL_US AS [Acquire Type],");
			stringBuilder.AppendLine("b1.ENGL_US AS [Purchase Type ], tblDefSuppliers.field_name AS [Supplier Name],");
			stringBuilder.AppendLine("tblSupplierClosingBalance.closing_balance AS [Supplier Opening], tblDefProducts.Technical_details AS Comments,");
			if (chkWeightedAvgCost.Checked)
			{
				stringBuilder.AppendLine("tblDefProductPrice.product_price AS [Product Price], tblProductItem.Avg_Cost_Price AS [Cost Price],");
			}
			else if (chkLastGRN.Checked)
			{
				stringBuilder.AppendLine("tblDefProductPrice.product_price AS [Product Price], Price.Rate AS [Cost Price],");
			}
			stringBuilder.AppendLine("tblProductItem.CustomerSKUCode AS [Alternate Barcode1], tblDefProducts.Pur_Con_factor AS [Purchase Conversion Factor],");
			stringBuilder.AppendLine("tblDefProducts.Creation_Date, tblDefProducts.number_of_pieces AS [NO. Of Pieces], c1.ENGL_US AS [Additional Attribute],");
			stringBuilder.AppendLine("tblProductItem.CustomerSKUCode2 AS [Alternate Barcode2],tblProductItem.CustomerSKUCode3 AS [Alternate Barcode3], ");
			stringBuilder.AppendLine("tblProductItem.CustomerSKUCode4 AS [Alternate Barcode4], tblProductItem.CustomerSKUCode5 AS [Alternate Barcode5]");
			stringBuilder.AppendLine(",tbldefproducts.other_code AS [Vendor Code],");
			stringBuilder.AppendLine("tblDefProducts.HSCode AS [HS Code], tblDefProducts.Sale_Tax AS [Purchase Tax],tblDefProducts.vat AS [Sales Tax],");
			stringBuilder.AppendLine("Convert(int,tblDefProducts.Tax_At_Retail_Price) AS [Tax at Retail Price (0 or 1)], tblDefProducts.vat_type AS [VAT Type],tblDefProducts.Technical_Details AS [Technical Details],");
			stringBuilder.AppendLine("tblDefProducts.InternalComments AS [Internal Comments]");
			if (Operators.CompareString(dataRowView["With Size Color"].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine(",tblDefSizes.field_name AS Size, tblDefSizes.field_code AS [Size Code],");
				stringBuilder.AppendLine("tblDefCombinitions.field_name AS Color,tblDefCombinitions.field_code AS [Color Code]");
			}
			stringBuilder.AppendLine("FROM tblSupplierClosingBalance RIGHT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefSuppliers ON tblSupplierClosingBalance.supplier_id = tblDefSuppliers.supplier_id RIGHT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefLineItems INNER JOIN tblDefProducts INNER JOIN tblDefProductPrice INNER JOIN ");
			stringBuilder.AppendLine("tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID ON ");
			stringBuilder.AppendLine("tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefSizes ON tblProductItem.Size_ID ");
			stringBuilder.AppendLine("= tblDefSizes.size_id ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefProductValueAdditionBy AS tblDefProductValueAdditionBy_2 ON ");
			stringBuilder.AppendLine("tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy_2.Value_Addition_By_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine("cboProductLifeType ON tblDefProducts.product_life_type = cboProductLifeType.Product_Life_Type_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine("cboProductGender ON tblDefProducts.Gender = cboProductGender.Product_Gender_ID LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefCalendarSeasons ON tblDefProducts.calendar_season_id = tblDefCalendarSeasons.calendar_season_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefPackagingCodes ON tblDefProducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("(Select ENGL_US,CboID,cboTableName from cboTableCollection where cboTableName='cboProductAcquireType') As a1 ON a1.CboID=tblDefProducts.Acquire_type LEFT OUTER JOIN ");
			stringBuilder.AppendLine("(Select ENGL_US,CboID,cboTableName from cboTableCollection where cboTableName='cboProductPurchaseType') As b1 ON b1.CboID=tblDefProducts.Purchase_type LEFT OUTER JOIN ");
			stringBuilder.AppendLine("(Select ENGL_US,CboID,cboTableName from cboTableCollection where cboTableName='cboProductManufacturedBy') As c1 ON c1.CboID=tblDefProducts.Manufacture_type ON ");
			stringBuilder.AppendLine("tblDefSuppliers.supplier_id = tblDefProducts.supplier_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefAgeGroups ON tblDefProducts.Age_groups_id = tblDefAgeGroups.age_group_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefDefects ON tblDefProducts.subcategory_id = tblDefDefects.defect_id LEFT OUTER JOIN ");
			stringBuilder.AppendLine("tblDefCategory ON tblDefProducts.category_id = tblDefCategory.category_id ");
			if (chkLastGRN.Checked)
			{
				stringBuilder.AppendLine(" inner join (select distinct tblProductItem.product_item_id, isnull(case when (Cost is not null and Cost <> 0.00000000) then Cost else (isNull(tblProductItem.Avg_Cost_Price, 0)) End,0) Rate from (  select * from(  SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) GRNDate,  dbo.tblProductionInventory.Product_Item_ID, Isnull(dbo.tblProductionInventory.Gross_Unit_Price,0) / case when Isnull(Purchase_factor,0) < 1 then 1 else Purchase_factor end  ");
				stringBuilder.AppendLine("   as Cost  FROM dbo.tblSupplierInvoice INNER JOIN dbo.tblProductionInventory ON  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id inner Join ((SELECT max(DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date), tblsupplierinvoice.invoice_date)) InvDate,  dbo.tblProductionInventory.Product_Item_ID FROM dbo.tblSupplierInvoice INNER JOIN  dbo.tblProductionInventory ON    ");
				stringBuilder.AppendLine("  dbo.tblSupplierInvoice.batch_no = dbo.tblProductionInventory.Batch_No and dbo.tblSupplierInvoice.shop_id = dbo.tblProductionInventory.shop_id Where tblProductionInventory.batch_type = 'Purchase' and tblSupplierInvoice.invoice_date <=GETDATE()GROUP BY dbo.tblProductionInventory.Product_Item_ID)) LatestInv  on LatestInv.product_item_id = dbo.tblProductionInventory.Product_Item_ID and latestinv.InvDate= DATEADD(ms, -DATEPART(ms, tblsupplierinvoice.invoice_date),   ");
				stringBuilder.AppendLine("   tblsupplierinvoice.invoice_date) Where tblProductionInventory.batch_type <> 'Return' and tblSupplierInvoice.invoice_date <=GETDATE() GROUP BY dbo.tblProductionInventory.Product_Item_ID, dbo.tblProductionInventory.Gross_Unit_Price,Purchase_factor) as CostQuery ) as CalculatedCostPrice right OUTER JOIN tblproductItem on CalculatedCostPrice.product_item_id=tblProductItem.product_item_id  ) as Price on Price.product_item_id=tblProductItem.product_item_id ");
			}
			stringBuilder.AppendLine("WHERE     (tblDefProductPrice.end_date IS NULL) ");
			stringBuilder.AppendLine(" AND " + ctrlProductSelection.WhereString + "");
			dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			DataRow row = dataTable.NewRow();
			dataTable.Rows.InsertAt(row, 0);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			UiCtrlGridBar1.txtGridTitle.Text = "Export Product For Product Loader";
			ApplyGridSettings();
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
			if (Operators.CompareString(ctrlProductSelection.lstLineItems.SelectedIDs, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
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

	private void frmExportProdForLoader_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmExportProdForLoader_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Export Product For Product Loader");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void frmExportProdForLoader_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ctrlProductSelection.lstLineItems.btnSelectAll.Visible = false;
			ctrlProductSelection.lstLineItems.btnInverse.Visible = false;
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				GetAllRecords();
				tabExportProd.SelectedIndex = 1;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void chkWeightedAvgCost_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkWeightedAvgCost.Checked)
			{
				chkLastGRN.Checked = false;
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

	private void chkLastGRN_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkLastGRN.Checked)
			{
				chkWeightedAvgCost.Checked = false;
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
