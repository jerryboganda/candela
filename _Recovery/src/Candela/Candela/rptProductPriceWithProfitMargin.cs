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
public class rptProductPriceWithProfitMargin : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductNumber,
		ItemName,
		Size,
		Color,
		CostPrice,
		RetailPrice,
		Profit,
		Difference,
		ProductID,
		DiscountedPrice
	}

	private enum EnumGridNested
	{
		ProductNumber,
		ItemName,
		Size,
		Color,
		NestedCode,
		CostPrice,
		RetailPrice,
		Profit,
		Difference,
		ProductID,
		Qty,
		DiscountedPrice
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("TabProductPriceWithprofitMargin")]
	private TabControl _TabProductPriceWithprofitMargin;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("optDisPrice")]
	private RadioButton _optDisPrice;

	[AccessedThroughProperty("optRetailPrice")]
	private RadioButton _optRetailPrice;

	[AccessedThroughProperty("chkAttribute")]
	private CheckBox _chkAttribute;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("chkNestedProduct")]
	private CheckBox _chkNestedProduct;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdAllRecordsNested")]
	private GridEX _grdAllRecordsNested;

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

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PaintEventHandler value2 = Panel5_Paint;
			if (_Panel5 != null)
			{
				_Panel5.Paint -= value2;
			}
			_Panel5 = value;
			if (_Panel5 != null)
			{
				_Panel5.Paint += value2;
			}
		}
	}

	internal virtual TabControl TabProductPriceWithprofitMargin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductPriceWithprofitMargin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductPriceWithprofitMargin = value;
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

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual RadioButton optDisPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDisPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDisPrice = value;
		}
	}

	internal virtual RadioButton optRetailPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetailPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRetailPrice = value;
		}
	}

	internal virtual CheckBox chkAttribute
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAttribute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkAttribute = value;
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

	internal virtual CheckBox chkNestedProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNestedProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkNestedProduct = value;
		}
	}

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

	internal virtual GridEX grdAllRecordsNested
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecordsNested;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecordsNested = value;
		}
	}

	[DebuggerNonUserCode]
	public rptProductPriceWithProfitMargin()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmShopSalesReport_Load;
		base.Activated += frmShopSalesReport_Activated;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.Panel4 = new System.Windows.Forms.Panel();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.TabProductPriceWithprofitMargin = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkNestedProduct = new System.Windows.Forms.CheckBox();
		this.chkAttribute = new System.Windows.Forms.CheckBox();
		this.Panel7 = new System.Windows.Forms.Panel();
		this.optDisPrice = new System.Windows.Forms.RadioButton();
		this.optRetailPrice = new System.Windows.Forms.RadioButton();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdAllRecordsNested = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.TabProductPriceWithprofitMargin.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel7.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsNested).BeginInit();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(462, 24);
		label2.Size = size;
		this.Label2.TabIndex = 9;
		this.Label2.Text = "G-01 Product Price With Profit Margin";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 3);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(1005, 507);
		panel2.Size = size;
		this.Panel2.TabIndex = 11;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Type here for search.....</FilterRowInfoText></LocalizableData>";
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 37);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1000, 436);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(997, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 4;
		this.UiCtrlGridBar1.TabStop = false;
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
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(0, 553);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel5 = this.Panel3;
		size = new System.Drawing.Size(1025, 50);
		panel5.Size = size;
		this.Panel3.TabIndex = 12;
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
		location = new System.Drawing.Point(544, 0);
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
		location = new System.Drawing.Point(490, 0);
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
		location = new System.Drawing.Point(436, 0);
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
		location = new System.Drawing.Point(382, 0);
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
		location = new System.Drawing.Point(328, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.UiCtrlReportTemplate1);
		System.Windows.Forms.Panel panel6 = this.Panel4;
		location = new System.Drawing.Point(776, 34);
		panel6.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel7 = this.Panel4;
		size = new System.Drawing.Size(244, 27);
		panel7.Size = size;
		this.Panel4.TabIndex = 23;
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
		location = new System.Drawing.Point(3, 2);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(236, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 355);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.Panel5.Controls.Add(this.Panel4);
		this.Panel5.Controls.Add(this.TabProductPriceWithprofitMargin);
		this.Panel5.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel8 = this.Panel5;
		location = new System.Drawing.Point(1, 7);
		panel8.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel9 = this.Panel5;
		size = new System.Drawing.Size(1024, 545);
		panel9.Size = size;
		this.Panel5.TabIndex = 24;
		this.TabProductPriceWithprofitMargin.Controls.Add(this.TabPgCriteria);
		this.TabProductPriceWithprofitMargin.Controls.Add(this.TabPgResult);
		this.TabProductPriceWithprofitMargin.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabProductPriceWithprofitMargin = this.TabProductPriceWithprofitMargin;
		location = new System.Drawing.Point(6, 40);
		tabProductPriceWithprofitMargin.Location = location;
		this.TabProductPriceWithprofitMargin.Name = "TabProductPriceWithprofitMargin";
		this.TabProductPriceWithprofitMargin.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabProductPriceWithprofitMargin2 = this.TabProductPriceWithprofitMargin;
		size = new System.Drawing.Size(1018, 507);
		tabProductPriceWithprofitMargin2.Size = size;
		this.TabProductPriceWithprofitMargin.TabIndex = 26;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		this.TabPgCriteria.Controls.Add(this.chkAttribute);
		this.TabPgCriteria.Controls.Add(this.Panel7);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(3);
		tabPgCriteria2.Padding = margin;
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1010, 481);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.chkNestedProduct);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 40);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(767, 381);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 28;
		this.GroupBox1.TabStop = false;
		this.chkNestedProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkNestedProduct;
		location = new System.Drawing.Point(624, 29);
		checkBox.Location = location;
		this.chkNestedProduct.Name = "chkNestedProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkNestedProduct;
		size = new System.Drawing.Size(100, 17);
		checkBox2.Size = size;
		this.chkNestedProduct.TabIndex = 12;
		this.chkNestedProduct.Text = "Nested Product";
		this.chkNestedProduct.UseVisualStyleBackColor = true;
		this.chkAttribute.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkAttribute;
		location = new System.Drawing.Point(779, 397);
		checkBox3.Location = location;
		this.chkAttribute.Name = "chkAttribute";
		System.Windows.Forms.CheckBox checkBox4 = this.chkAttribute;
		size = new System.Drawing.Size(111, 17);
		checkBox4.Size = size;
		this.chkAttribute.TabIndex = 11;
		this.chkAttribute.Text = "Attribute Grouping";
		this.chkAttribute.UseVisualStyleBackColor = true;
		this.Panel7.Controls.Add(this.optDisPrice);
		this.Panel7.Controls.Add(this.optRetailPrice);
		System.Windows.Forms.Panel panel10 = this.Panel7;
		location = new System.Drawing.Point(5, 427);
		panel10.Location = location;
		this.Panel7.Name = "Panel7";
		System.Windows.Forms.Panel panel11 = this.Panel7;
		size = new System.Drawing.Size(763, 48);
		panel11.Size = size;
		this.Panel7.TabIndex = 27;
		this.optDisPrice.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optDisPrice;
		location = new System.Drawing.Point(644, 15);
		radioButton.Location = location;
		this.optDisPrice.Name = "optDisPrice";
		System.Windows.Forms.RadioButton radioButton2 = this.optDisPrice;
		size = new System.Drawing.Size(106, 17);
		radioButton2.Size = size;
		this.optDisPrice.TabIndex = 25;
		this.optDisPrice.TabStop = true;
		this.optDisPrice.Text = "Discounted Price";
		this.optDisPrice.UseVisualStyleBackColor = true;
		this.optRetailPrice.AutoSize = true;
		this.optRetailPrice.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optRetailPrice;
		location = new System.Drawing.Point(524, 15);
		radioButton3.Location = location;
		this.optRetailPrice.Name = "optRetailPrice";
		System.Windows.Forms.RadioButton radioButton4 = this.optRetailPrice;
		size = new System.Drawing.Size(79, 17);
		radioButton4.Size = size;
		this.optRetailPrice.TabIndex = 24;
		this.optRetailPrice.TabStop = true;
		this.optRetailPrice.Text = "Retail Price";
		this.optRetailPrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(771, 427);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(232, 48);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 10;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.Panel2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		margin = new System.Windows.Forms.Padding(3);
		tabPgResult2.Padding = margin;
		System.Windows.Forms.TabPage tabPgResult3 = this.TabPgResult;
		size = new System.Drawing.Size(1010, 481);
		tabPgResult3.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.TabPage1.Controls.Add(this.grdAllRecordsNested);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1010, 481);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "Nested Product Report";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdAllRecordsNested.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecordsNested.BuiltInTextsData = "<LocalizableData ID=\"LocalizableStrings\" Collection=\"true\"><FilterRowInfoText>Type here for search.....</FilterRowInfoText></LocalizableData>";
		this.grdAllRecordsNested.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecordsNested.EmptyRows = true;
		this.grdAllRecordsNested.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecordsNested.GroupByBoxVisible = false;
		this.grdAllRecordsNested.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecordsNested;
		location = new System.Drawing.Point(6, 39);
		gridEX3.Location = location;
		this.grdAllRecordsNested.Name = "grdAllRecordsNested";
		this.grdAllRecordsNested.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecordsNested;
		size = new System.Drawing.Size(1000, 436);
		gridEX4.Size = size;
		this.grdAllRecordsNested.TabIndex = 6;
		this.grdAllRecordsNested.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecordsNested.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecordsNested;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(997, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel5);
		this.Controls.Add(this.Panel3);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "rptProductPriceWithProfitMargin";
		this.Text = "G-01 Product Price With Profit Margin";
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.Panel5.ResumeLayout(false);
		this.TabProductPriceWithprofitMargin.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel7.ResumeLayout(false);
		this.Panel7.PerformLayout();
		this.TabPgResult.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecordsNested).EndInit();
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
			ctrlProductSelection.ConfigureControl();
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
				if (!chkNestedProduct.Checked)
				{
					grdAllRecords.RootTable.Columns[8].Visible = false;
					grdAllRecords.RootTable.Columns[8].FormatString = string.Empty;
				}
				else
				{
					grdAllRecordsNested.RootTable.Columns[9].Visible = false;
					grdAllRecordsNested.RootTable.Columns[9].FormatString = string.Empty;
					grdAllRecordsNested.RootTable.Columns[10].Visible = false;
					grdAllRecordsNested.RootTable.Columns[10].FormatString = string.Empty;
					grdAllRecordsNested.RootTable.Columns[4].Visible = true;
					grdAllRecordsNested.RootTable.Columns[4].FormatString = string.Empty;
				}
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					if (!chkNestedProduct.Checked)
					{
						grdAllRecords.RootTable.Columns[2].Visible = false;
						grdAllRecords.RootTable.Columns[2].FormatString = string.Empty;
						grdAllRecords.RootTable.Columns[3].Visible = false;
						grdAllRecords.RootTable.Columns[3].FormatString = string.Empty;
					}
					else
					{
						grdAllRecordsNested.RootTable.Columns[2].Visible = false;
						grdAllRecordsNested.RootTable.Columns[2].FormatString = string.Empty;
						grdAllRecordsNested.RootTable.Columns[3].Visible = false;
						grdAllRecordsNested.RootTable.Columns[3].FormatString = string.Empty;
					}
				}
				else if (!chkNestedProduct.Checked)
				{
					grdAllRecords.RootTable.Columns[2].Visible = true;
					grdAllRecords.RootTable.Columns[2].FormatString = string.Empty;
					grdAllRecords.RootTable.Columns[3].Visible = true;
					grdAllRecords.RootTable.Columns[3].FormatString = string.Empty;
				}
				else
				{
					grdAllRecordsNested.RootTable.Columns[2].Visible = true;
					grdAllRecordsNested.RootTable.Columns[2].FormatString = string.Empty;
					grdAllRecordsNested.RootTable.Columns[3].Visible = true;
					grdAllRecordsNested.RootTable.Columns[3].FormatString = string.Empty;
				}
				if (!chkNestedProduct.Checked)
				{
					grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
				}
				else
				{
					grdAllRecordsNested.RootTable.Columns[6].Caption = "Nested Price";
					grdAllRecordsNested.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
					grdAllRecordsNested.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
					grdAllRecordsNested.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
					grdAllRecordsNested.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecordsNested.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
					grdAllRecordsNested.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				}
				if (ModUtlVariables.gObjUserInfo.IsCostUser)
				{
					if (!chkNestedProduct.Checked)
					{
						grdAllRecords.RootTable.Columns[4].Visible = true;
						grdAllRecords.RootTable.Columns[7].Visible = true;
					}
					else
					{
						grdAllRecordsNested.RootTable.Columns[5].Visible = true;
						grdAllRecordsNested.RootTable.Columns[8].Visible = true;
					}
				}
				else if (!chkNestedProduct.Checked)
				{
					grdAllRecords.RootTable.Columns[4].Visible = false;
					grdAllRecords.RootTable.Columns[7].Visible = false;
				}
				else
				{
					grdAllRecordsNested.RootTable.Columns[5].Visible = false;
					grdAllRecordsNested.RootTable.Columns[8].Visible = false;
				}
				if (!chkNestedProduct.Checked)
				{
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
				}
				else if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecordsNested.RootTable.Groups.Clear();
					string[] array2 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num5 = array2.Length - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecordsNested.RootTable.Columns[array2[num6].ToString()]);
							gridEXGroup2.GroupPrefix = string.Empty;
							grdAllRecordsNested.RootTable.Groups.Add(gridEXGroup2);
							grdAllRecordsNested.RootTable.Columns[array2[num6].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecordsNested.RootTable.Groups.Clear();
				}
				if (optDisPrice.Checked)
				{
					if (!chkNestedProduct.Checked)
					{
						grdAllRecords.RootTable.Columns[9].Position = 6;
						grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					}
					else
					{
						grdAllRecordsNested.RootTable.Columns[11].Position = 7;
						grdAllRecordsNested.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecordsNested.RootTable.Columns[11].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,##0", "###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					}
				}
				if (!chkNestedProduct.Checked)
				{
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				}
				else
				{
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecordsNested", grdAllRecordsNested);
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
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			if (ctrlProductSelection.lstLineItems.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
				ctrlProductSelection.lstLineItems.Focus();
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
			if (!IsValidate())
			{
				return;
			}
			if (chkAttribute.Checked)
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
			Application.DoEvents();
			Application.DoEvents();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				if (!chkNestedProduct.Checked)
				{
					stringBuilder.AppendLine(" SELECT     DISTINCT tblDefProducts.Product_number [Product Number], tblDefProducts.item_name [Item Name],tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, tblProductItem.Avg_Cost_Price [Cost Price], tblDefProductPrice.product_price [Retail Price],");
				}
				else
				{
					stringBuilder.AppendLine("SELECT tblDefProducts.Product_number as [Product Code],tblDefProducts.item_name [Product Name] ,tblDefSizes.field_name AS Size\t,tblDefCombinitions.field_name AS Color ,tblProductItem.Avg_Cost_Price * tbldefProductAlternateBarcode.Qty [Nested Cost Price] ,tbldefProductAlternateBarcode.Barcode AS [Nested Code]\t,tblDefproductAlternateBarcodePrice.Price [Retail Price],");
				}
			}
			else if (!chkNestedProduct.Checked)
			{
				stringBuilder.AppendLine(" SELECT  DISTINCT case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end as [Product Number],tblDefProducts.item_name [Item Name],tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color,tblProductItem.Avg_Cost_Price [Cost Price], tblDefProductPrice.product_price [Retail Price],");
			}
			else
			{
				stringBuilder.AppendLine("SELECT tblDefProducts.Product_number as [Product Code],tblDefProducts.item_name [Product Name] ,tblDefSizes.field_name AS Size\t,tblDefCombinitions.field_name AS Color ,tbldefProductAlternateBarcode.Barcode AS [Nested Code], tblProductItem.Avg_Cost_Price * tbldefProductAlternateBarcode.Qty [Nested Cost Price] , tblDefproductAlternateBarcodePrice.Price [Retail Price],");
			}
			if (!chkNestedProduct.Checked)
			{
				stringBuilder.AppendLine(" ROUND((ISNULL(tblDefProductPrice.product_price, 0) - ISNULL(tblProductItem.Avg_Cost_Price, 0)) ");
				stringBuilder.AppendLine(" * 100 / CASE WHEN ISNULL(tblDefProductPrice.product_price, 0) = 0 THEN 1 ELSE ISNULL(tblDefProductPrice.product_price, 0) END, 2) AS [Profit(%)], ");
				stringBuilder.AppendLine(" ISNULL(tblDefProductPrice.product_price, 0) - ISNULL(tblProductItem.Avg_Cost_Price, 0) AS [Difference],tblProductItem.Product_Item_ID as Product_Item_ID ");
				stringBuilder.AppendLine(" FROM      tblDefProducts INNER JOIN");
				stringBuilder.AppendLine(" tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN");
				stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
				stringBuilder.AppendLine(" inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ");
				stringBuilder.AppendLine(" Where " + ctrlProductSelection.WhereString);
			}
			else
			{
				stringBuilder.AppendLine(" (tblDefproductAlternateBarcodePrice.Price - (tblProductItem.Avg_Cost_Price * tbldefProductAlternateBarcode.Qty))/(tblDefproductAlternateBarcodePrice.Price)*100 AS [Profit(%)], ");
				stringBuilder.AppendLine(" tblDefproductAlternateBarcodePrice.Price - (tblProductItem.Avg_Cost_Price * tbldefProductAlternateBarcode.Qty) AS [Difference],tblProductItem.Product_Item_ID as Product_Item_ID, tbldefProductAlternateBarcode.Qty AS Qty ");
				stringBuilder.AppendLine(" FROM      tbldefProductAlternateBarcode INNER JOIN");
				stringBuilder.AppendLine(" tblProductItem ON tbldefProductAlternateBarcode.Product_item_id = tblProductItem.Product_item_ID INNER JOIN");
				stringBuilder.AppendLine(" tblDefproductAlternateBarcodePrice ON tblDefproductAlternateBarcode.AlternateBarcode_ID = tblDefproductAlternateBarcodePrice.AlternateBarcodePrice_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id inner join");
				stringBuilder.AppendLine("tblDefProducts on  tbldefproducts.product_id=tblProductItem.Product_id");
				stringBuilder.AppendLine(" Where " + ctrlProductSelection.WhereString.Replace("tblDefProductPrice", "tblDefproductAlternateBarcodePrice"));
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
			if (!chkNestedProduct.Checked)
			{
				grdAllRecords.DataSource = null;
			}
			else
			{
				grdAllRecordsNested.DataSource = null;
			}
			if (optDisPrice.Checked)
			{
				if (!dataTable.Columns.Contains("Discounted Price"))
				{
					dataTable.Columns.Add("Discounted Price", typeof(double));
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine("SELECT which_products,discount,charged_to,tblDefDiscounts.discount_type as DiscType");
				stringBuilder2.AppendLine("FROM tblDefDiscounts ");
				stringBuilder2.AppendLine("WHERE (discount_start_date <= '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "') AND (discount_end_date >= '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "')");
				stringBuilder2.AppendLine("And Charged_To = 1 ");
				Application.DoEvents();
				DataTable dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				if (dataTable2.Rows.Count != 0)
				{
					DataTable dataTable3 = default(DataTable);
					if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["which_products"], "All", TextCompare: false))
					{
						Application.DoEvents();
						stringBuilder2 = new StringBuilder();
						stringBuilder2.AppendLine("SELECT Product_Info.Product_Item_ID,");
						Application.DoEvents();
						if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["DiscType"], 1, TextCompare: false))
						{
							stringBuilder2.AppendLine(Conversions.ToString(Operators.ConcatenateObject(dataTable2.Rows[0]["Discount"], " as [Discounted Price]")));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["DiscType"], 2, TextCompare: false))
						{
							stringBuilder2.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Price-", dataTable2.Rows[0]["Discount"]), " as [Discounted Price]")));
						}
						else if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["DiscType"], 3, TextCompare: false))
						{
							stringBuilder2.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Product_Price-((Product_Price*", dataTable2.Rows[0]["Discount"]), ")/100) as [Discounted Price]")));
						}
						stringBuilder2.AppendLine(" FROM (SELECT tblProductItem.Product_Item_ID,tblDefProductPrice.product_price ");
						stringBuilder2.AppendLine(" FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ");
						stringBuilder2.AppendLine(" WHERE (tblDefProducts.Status =0 OR tblDefProducts.Status =1) and " + ctrlProductSelection.WhereString + " ) Product_Info");
						Application.DoEvents();
						Application.DoEvents();
						dataTable3 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
					}
					else if (Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["which_products"], "Selected", TextCompare: false))
					{
						Application.DoEvents();
						stringBuilder2 = new StringBuilder();
						Application.DoEvents();
						stringBuilder2.AppendLine("select Product_Info.Product_Item_ID,Product_Price as Price,ISNULL(Product_Discount_info.discount,0) [Discount],");
						stringBuilder2.AppendLine("Case Product_Discount_info.discount_type When 1 then ISNULL(Product_Discount_info.discount,0) when 2 then Product_Price-ISNULL(Product_Discount_info.discount,0) When 3 then Product_Price-((Product_Price*ISNULL(Product_Discount_info.discount,0))/100) End as  [Discounted Price]");
						stringBuilder2.AppendLine(" FROM (SELECT DP.discount,DP.discount_type,D .discount_start_date,d .discount_end_date,DP.Product_Item_ID");
						stringBuilder2.AppendLine(" FROM tblDefDiscounts D INNER JOIN tblDefDiscountProducts DP ON D .discount_id = DP.discount_id ");
						stringBuilder2.AppendLine(" WHERE (D .discount_start_date <= '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "') AND (D .discount_end_date >= '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "'))  Product_Discount_info RIGHT OUTER JOIN ");
						stringBuilder2.AppendLine(" (SELECT tblProductItem.product_item_id ");
						stringBuilder2.AppendLine(" ,tblDefProductPrice.Product_Price,tblDefProductPrice.start_date,tblDefProductPrice.end_date");
						stringBuilder2.AppendLine(" FROM tblDefProducts INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID ");
						Application.DoEvents();
						stringBuilder2.AppendLine(" INNER JOIN tblDefProductPrice ON tblProductItem.product_item_id = tblDefProductPrice.product_item_id ");
						stringBuilder2.AppendLine(" Where (tblDefProducts.Status = 0 OR tblDefProducts.Status = 1) And '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "' >= start_date And (('" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd") + "' <= end_date) OR (end_date IS NULL))");
						stringBuilder2.AppendLine(" And " + ctrlProductSelection.WhereString + " ) Product_Info ");
						stringBuilder2.AppendLine(" ON Product_Discount_info.Product_Item_ID = Product_Info.product_item_id ");
						dataTable3 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
					}
					if (dataTable3.Rows.Count == 0)
					{
						dataTable.Columns["Discounted Price"].Expression = "isnull([Retail Price],0)";
					}
					else if (chkNestedProduct.Checked)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							DataRow[] array = dataTable3.Select("Product_Item_ID =" + Conversions.ToString(Conversion.Val(row["Product_Item_ID"].ToString())));
							if (array == null)
							{
								row["Discounted Price"] = RuntimeHelpers.GetObjectValue(row["Retail Price"]);
							}
							else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Discounted Price"])))
							{
								row["Discounted Price"] = RuntimeHelpers.GetObjectValue(row["Retail Price"]);
							}
							else
							{
								row["Discounted Price"] = Operators.DivideObject(Operators.MultiplyObject(Operators.SubtractObject(100, array[0]["Discount"]), row["Retail Price"]), 100);
							}
						}
					}
					else
					{
						foreach (DataRow row2 in dataTable.Rows)
						{
							DataRow[] array = dataTable3.Select("Product_Item_ID =" + Conversions.ToString(Conversion.Val(row2["Product_Item_ID"].ToString())));
							if (array == null)
							{
								row2["Discounted Price"] = RuntimeHelpers.GetObjectValue(row2["Retail Price"]);
							}
							else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Discounted Price"])))
							{
								row2["Discounted Price"] = RuntimeHelpers.GetObjectValue(row2["Retail Price"]);
							}
							else
							{
								row2["Discounted Price"] = RuntimeHelpers.GetObjectValue(array[0]["Discounted Price"]);
							}
						}
					}
				}
				else
				{
					dataTable.Columns["Discounted Price"].Expression = "isnull([Retail Price],0)";
				}
				if (!chkNestedProduct.Checked)
				{
					dataTable.Columns["Profit(%)"].Expression = " iif( [Discounted Price]= 0 , 0 , ([Discounted Price] - [Cost Price]) * 100 / [Discounted Price])";
					dataTable.Columns["Difference"].Expression = "([Discounted Price] - [Cost Price])";
				}
				else
				{
					dataTable.Columns["Profit(%)"].Expression = " iif( [Discounted Price]= 0 , 0 , ([Discounted Price] - [Nested Cost Price]) * 100 / [Discounted Price])";
					dataTable.Columns["Difference"].Expression = "([Discounted Price] - [Nested Cost Price])";
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				Application.DoEvents();
				Application.DoEvents();
				dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			if (!chkNestedProduct.Checked)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
			}
			else
			{
				grdAllRecordsNested.DataSource = dataTable;
				grdAllRecordsNested.RetrieveStructure();
			}
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				ModUtlGlobalFunctions.EndProgressBar(this);
				return;
			}
			Application.DoEvents();
			ApplyGridSettings();
			if (!chkNestedProduct.Checked)
			{
				UiCtrlGridBar1.txtGridTitle.Text = "Product Price With Profit Margin Report";
				TabProductPriceWithprofitMargin.SelectedIndex = 1;
			}
			else
			{
				UiCtrlGridBar2.txtGridTitle.Text = "Product Price With Profit Margin Report for Nested Products";
				TabProductPriceWithprofitMargin.SelectedIndex = 2;
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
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
			UiCtrlGridBar1.lblGridTitle.Font = new Font(UiCtrlGridBar1.lblGridTitle.Font.FontFamily, 8f, FontStyle.Regular);
			UiCtrlGridBar2.lblGridTitle.Font = new Font(UiCtrlGridBar1.lblGridTitle.Font.FontFamily, 8f, FontStyle.Regular);
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
			grdAllRecords.FilterMode = FilterMode.Automatic;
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

	private void Panel5_Paint(object sender, PaintEventArgs e)
	{
	}
}
