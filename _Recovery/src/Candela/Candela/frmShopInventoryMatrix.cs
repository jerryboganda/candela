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
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShopInventoryMatrix : Form, IGeneral
{
	private enum EnumGridDetail
	{
		Product_Code,
		Product_Name,
		Size,
		Colour,
		Quantity,
		Retail_Price,
		Retail_Value,
		Cost_Price,
		Cost_Value,
		Difference,
		Closing_Inv
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox12")]
	private GroupBox _GroupBox12;

	[AccessedThroughProperty("cmbView")]
	private ComboBox _cmbView;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkProductDetail")]
	private CheckBox _chkProductDetail;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("chkShowPrice")]
	private CheckBox _chkShowPrice;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("chkHideZero")]
	private CheckBox _chkHideZero;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private int intColCount;

	private DataTable dtReport;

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

	internal virtual GroupBox GroupBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox12 = value;
		}
	}

	internal virtual ComboBox cmbView
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbView = value;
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

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optCost_CheckedChanged;
			if (_optCost != null)
			{
				_optCost.CheckedChanged -= value2;
			}
			_optCost = value;
			if (_optCost != null)
			{
				_optCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optRetail_CheckedChanged;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged -= value2;
			}
			_optRetail = value;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkShowPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowPrice_CheckedChanged;
			if (_chkShowPrice != null)
			{
				_chkShowPrice.CheckedChanged -= value2;
			}
			_chkShowPrice = value;
			if (_chkShowPrice != null)
			{
				_chkShowPrice.CheckedChanged += value2;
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

	internal virtual CheckBox chkHideZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideZero_CheckedChanged;
			if (_chkHideZero != null)
			{
				_chkHideZero.CheckedChanged -= value2;
			}
			_chkHideZero = value;
			if (_chkHideZero != null)
			{
				_chkHideZero.CheckedChanged += value2;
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

	public frmShopInventoryMatrix()
	{
		base.Resize += frmShopInventoryMatrix_Resize;
		base.Activated += frmShopInventoryMatrix_Activated;
		base.Load += frmShopInventoryMatrix_Load;
		base.KeyDown += frmShopInventoryMatrix_Keydown;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShopInventoryMatrix));
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox12 = new System.Windows.Forms.GroupBox();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.cmbView = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.chkHideZero = new System.Windows.Forms.CheckBox();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.chkShowPrice = new System.Windows.Forms.CheckBox();
		this.chkProductDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.Label2 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox12.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 38);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 520);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 12;
		this.TabPgCriteria.Controls.Add(this.GroupBox12);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 494);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox12.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox12.Controls.Add(this.chkProductGroup);
		this.GroupBox12.Controls.Add(this.btnGenerateReport);
		this.GroupBox12.Controls.Add(this.cmbView);
		this.GroupBox12.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox12;
		location = new System.Drawing.Point(5, 424);
		groupBox.Location = location;
		this.GroupBox12.Name = "GroupBox12";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox12;
		size = new System.Drawing.Size(1003, 48);
		groupBox2.Size = size;
		this.GroupBox12.TabIndex = 3;
		this.GroupBox12.TabStop = false;
		this.GroupBox12.Text = "Data Filtering";
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(618, 18);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 15;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(761, 6);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.cmbView.AccessibleDescription = "Text";
		this.cmbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbView.FormattingEnabled = true;
		this.cmbView.Items.AddRange(new object[5] { "Complete Data", "Delete Empty Rows", "Show Empty Rows", "Show -ve Qty", "Show +ve Qty" });
		System.Windows.Forms.ComboBox comboBox = this.cmbView;
		location = new System.Drawing.Point(396, 16);
		comboBox.Location = location;
		this.cmbView.Name = "cmbView";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbView;
		size = new System.Drawing.Size(184, 21);
		comboBox2.Size = size;
		this.cmbView.TabIndex = 1;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(360, 19);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "View";
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1004, 420);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(780, 69);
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
		size = new System.Drawing.Size(214, 342);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 1;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj3 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj3.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj4 = this.ctrlProductSelection;
		size = new System.Drawing.Size(768, 398);
		obj4.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 494);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.chkHideZero);
		this.GroupBox2.Controls.Add(this.optCost);
		this.GroupBox2.Controls.Add(this.optRetail);
		this.GroupBox2.Controls.Add(this.chkShowPrice);
		this.GroupBox2.Controls.Add(this.chkProductDetail);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHideZero;
		location = new System.Drawing.Point(635, 19);
		checkBox3.Location = location;
		this.chkHideZero.Name = "chkHideZero";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHideZero;
		size = new System.Drawing.Size(107, 17);
		checkBox4.Size = size;
		this.chkHideZero.TabIndex = 8;
		this.chkHideZero.Text = "Hide Zero";
		this.chkHideZero.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optCost;
		location = new System.Drawing.Point(364, 19);
		radioButton.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton2 = this.optCost;
		size = new System.Drawing.Size(73, 17);
		radioButton2.Size = size;
		this.optCost.TabIndex = 7;
		this.optCost.TabStop = true;
		this.optCost.Text = "Cost Price";
		this.optCost.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optRetail;
		location = new System.Drawing.Point(246, 19);
		radioButton3.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton4 = this.optRetail;
		size = new System.Drawing.Size(79, 17);
		radioButton4.Size = size;
		this.optRetail.TabIndex = 6;
		this.optRetail.TabStop = true;
		this.optRetail.Text = "Retail Price";
		this.optRetail.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkShowPrice;
		location = new System.Drawing.Point(450, 19);
		checkBox5.Location = location;
		this.chkShowPrice.Name = "chkShowPrice";
		System.Windows.Forms.CheckBox checkBox6 = this.chkShowPrice;
		size = new System.Drawing.Size(170, 17);
		checkBox6.Size = size;
		this.chkShowPrice.TabIndex = 5;
		this.chkShowPrice.Text = "Show Price and Value";
		this.chkShowPrice.UseVisualStyleBackColor = true;
		this.chkProductDetail.Checked = true;
		this.chkProductDetail.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox7 = this.chkProductDetail;
		location = new System.Drawing.Point(14, 19);
		checkBox7.Location = location;
		this.chkProductDetail.Name = "chkProductDetail";
		System.Windows.Forms.CheckBox checkBox8 = this.chkProductDetail;
		size = new System.Drawing.Size(170, 17);
		checkBox8.Size = size;
		this.chkProductDetail.TabIndex = 4;
		this.chkProductDetail.Text = "Product Detail";
		this.chkProductDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 76);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 388);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 3;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(14, 42);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(772, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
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
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(5, 4);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(349, 24);
		label4.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "D-08 Shop Inventory Matrix";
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
		location = new System.Drawing.Point(791, 39);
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
		size = new System.Drawing.Size(229, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = null;
		this.UiCtrlReportTemplate1.TabIndex = 2;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1028, 33);
		panel5.Size = size;
		this.Panel2.TabIndex = 18;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 641);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmShopInventoryMatrix";
		this.Text = "D-08 Shop Inventory Matrix";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox12.ResumeLayout(false);
		this.GroupBox12.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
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
			lstShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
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
				grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[10].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[9].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				string[] array = default(string[]);
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					array = ModUtlVariables.gstrSelectedAttribute.Split(',');
				}
				int num;
				if (array == null)
				{
					num = 0;
				}
				else
				{
					array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					num = array.Length;
				}
				int length = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num2 = intColCount - (1 + num);
				int num3 = length;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
					grdAllRecords.RootTable.Columns[num3].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[num3].TextAlignment = TextAlignment.Far;
					if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num3].Caption = "R. Price";
					}
					if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num3].Caption = "R. Val";
					}
					if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num3].Caption = "Cst. Price";
					}
					if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num3].Caption = "Cst. Value";
					}
					if (chkShowPrice.Checked)
					{
						if (optRetail.Checked)
						{
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Price", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Value", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Price", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = true;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Value", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = true;
							}
						}
						else if (optCost.Checked)
						{
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Price", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = true;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Value", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = true;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Price", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Value", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
						}
						else
						{
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Price", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 10), "Cost-Value", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Price", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
							if (Operators.CompareString(Strings.Right(grdAllRecords.RootTable.Columns[num3].Caption, 7), "R-Value", TextCompare: false) == 0)
							{
								grdAllRecords.RootTable.Columns[num3].Visible = false;
							}
						}
					}
					else
					{
						if (Operators.CompareString(grdAllRecords.RootTable.Columns[num3].Caption, "Cst. Price", TextCompare: false) == 0)
						{
							grdAllRecords.RootTable.Columns[num3].Visible = false;
						}
						if (Operators.CompareString(grdAllRecords.RootTable.Columns[num3].Caption, "Cst. Value", TextCompare: false) == 0)
						{
							grdAllRecords.RootTable.Columns[num3].Visible = false;
						}
						if (Operators.CompareString(grdAllRecords.RootTable.Columns[num3].Caption, "R. Price", TextCompare: false) == 0)
						{
							grdAllRecords.RootTable.Columns[num3].Visible = false;
						}
						if (Operators.CompareString(grdAllRecords.RootTable.Columns[num3].Caption, "R. Val", TextCompare: false) == 0)
						{
							grdAllRecords.RootTable.Columns[num3].Visible = false;
						}
					}
					num3++;
				}
				int num6 = Enum.GetValues(typeof(EnumGridDetail)).Length + 1;
				int num7 = intColCount - (1 + num);
				int num8 = num6;
				while (true)
				{
					int num9 = num8;
					int num5 = num7;
					if (num9 > num5)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[num8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[num8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[num8].AggregateFunction = AggregateFunction.None;
					try
					{
						grdAllRecords.RootTable.Columns[num8 + 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[num8 + 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[num8 + 2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[num8 + 2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[num8 + 2].AggregateFunction = AggregateFunction.None;
						grdAllRecords.RootTable.Columns[num8 + 3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
						grdAllRecords.RootTable.Columns[num8 + 3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					num8 += 5;
				}
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				string text = string.Empty;
				string text2 = string.Empty;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				int length2 = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num10 = dataTable.Columns.Count - (3 + num);
				int num11 = length2;
				while (true)
				{
					int num12 = num11;
					int num5 = num10;
					if (num12 > num5)
					{
						break;
					}
					text = ((text.Length != 0) ? (text + " + isnull([" + dataTable.Columns[num11].ColumnName + "],0)") : ("isnull([" + dataTable.Columns[num11].ColumnName + "],0)"));
					num11 += 5;
				}
				dataTable.Columns["Total Qty"].Expression = text;
				grdAllRecords.RootTable.Columns["Total Qty"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns["Total Qty"].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns["Total Qty"].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns["Total Qty"].TextAlignment = TextAlignment.Far;
				int length3 = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num13 = dataTable.Columns.Count - (3 + num);
				int num14 = length3;
				while (true)
				{
					int num15 = num14;
					int num5 = num13;
					if (num15 > num5)
					{
						break;
					}
					if (optRetail.Checked)
					{
						text2 = ((text2.Length != 0) ? (text2 + " + isnull([" + dataTable.Columns[num14 + 2].ColumnName + "],0)") : ("isnull([" + dataTable.Columns[num14 + 2].ColumnName + "],0)"));
					}
					else if (optCost.Checked)
					{
						text2 = ((text2.Length != 0) ? (text2 + " + isnull([" + dataTable.Columns[num14 + 4].ColumnName + "],0)") : ("isnull([" + dataTable.Columns[num14 + 4].ColumnName + "],0)"));
					}
					num14 += 5;
				}
				dataTable.Columns[dataTable.Columns.Count - 1 - num].Expression = text2;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1 - num].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1 - num].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1 - num].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1 - num].TextAlignment = TextAlignment.Far;
				if (optCost.Checked)
				{
					grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Cost Value";
				}
				else
				{
					grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Retail Value";
				}
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 1].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[grdAllRecords.RootTable.Columns.Count - 2].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[1].Visible = chkProductDetail.Checked;
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array2 = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num16 = array2.Length - 1;
					int num17 = 0;
					while (true)
					{
						int num18 = num17;
						int num5 = num16;
						if (num18 <= num5)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array2[num17].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array2[num17].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num17++;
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
				if (optCost.Checked)
				{
					grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Cost Value";
				}
				else
				{
					grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Retail Value";
				}
				int num19 = grdAllRecords.RootTable.Columns.Count - 1;
				int num20 = 0;
				while (true)
				{
					int num21 = num20;
					int num5 = num19;
					if (num21 <= num5)
					{
						if (grdAllRecords.RootTable.Columns[num20].Visible)
						{
						}
						num20++;
						continue;
					}
					break;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkProductDetail.Checked = false;
			}
			else
			{
				chkProductDetail.Checked = true;
			}
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				optCost.Visible = false;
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
		chkHideZero.Checked = false;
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
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				string text = "";
				DALReports dALReports = new DALReports();
				if (!IsValidate())
				{
					return;
				}
				Cursor = Cursors.WaitCursor;
				DataTable dataTable = new DataTable();
				DataTable dataTable2 = new DataTable();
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
				chkHideZero.Checked = false;
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				text = " SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS [Product Code], dbo.tblDefProducts.item_name AS [Product Name],   dbo.tblDefSizes.field_code AS [Size], tblDefCombinitions.field_Name + '  [ ' +tblDefCombinitions.field_code + ' ]'  AS Colour, SUM(dbo.tblShopProductInventory.quantity) AS Quantity, dbo.tblDefProductPrice.product_price AS Price,  SUM(ROUND(dbo.tblShopProductInventory.quantity * dbo.tblDefProductPrice.product_price, 2)) AS [Value], ISNULL(dbo.tblProductItem.Avg_Cost_Price,   0) AS [Cost Price], SUM(ROUND(dbo.tblShopProductInventory.quantity * ISNULL(dbo.tblProductItem.Avg_Cost_Price, 0), 2)) AS [Cost Value],   SUM(ROUND(dbo.tblShopProductInventory.quantity * dbo.tblDefProductPrice.product_price, 2)  - ROUND(dbo.tblShopProductInventory.quantity * dbo.tblDefProducts.Average_cost, 2)) AS Difference, SUM(dbo.tblShopProductInventory.closing_inv)   AS ClosingInv   , tblProductItem.Product_Item_ID FROM         dbo.tblDefProducts INNER JOIN  dbo.tblDefLineItems ON dbo.tblDefProducts.line_item_id = dbo.tblDefLineItems.line_item_id INNER JOIN   dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN  dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id INNER JOIN   dbo.tblShopProductInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblShopProductInventory.Product_Item_ID INNER JOIN  dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id INNER JOIN  dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id";
				text += $" AND {ctrlProductSelection.WhereString} ";
				text = text + " And (tblShopProductInventory.shop_id in (" + lstShopInfo.SelectedIDs + ")) ";
				Application.DoEvents();
				Application.DoEvents();
				switch (cmbView.SelectedIndex)
				{
				case 1:
					text += " And (tblShopProductInventory.quantity <> 0)";
					break;
				case 2:
					text += " And(tblShopProductInventory.quantity =0)";
					break;
				case 3:
					text += " And (tblShopProductInventory.quantity  <0)";
					break;
				case 4:
					text += " And (tblShopProductInventory.quantity > 0)";
					break;
				}
				text += " group by  dbo.tblDefProducts.Product_number, dbo.tblDefProducts.item_name, dbo.tblDefSizes.field_code, dbo.tblDefProductPrice.product_price,  ISNULL(dbo.tblProductItem.Avg_Cost_Price, 0), tblDefCombinitions.field_Name,tblDefCombinitions.field_code , tblProductItem.Product_Item_ID";
				text += " ORDER BY dbo.tblDefProducts.Product_number DESC, dbo.tblDefCombinitions.field_code DESC";
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Rows.Clear();
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				dataTable = dALReports.GetDataTable(text);
				if (dataTable == null)
				{
					return;
				}
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					dataTable = AddSizes(dataTable);
					intColCount = dataTable.Columns.Count;
					if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
					{
						dataTable = ModUtlGlobalFunctions.MergeProductAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
						Application.DoEvents();
					}
					dataTable.Columns.Remove("Product_Item_ID");
					intColCount--;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					TabCategoryWiseSalesReport.SelectTab(TabPgResult);
					Cursor = Cursors.Default;
					chkShowPrice.Checked = false;
					optRetail.Checked = true;
					optCost.Checked = false;
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings();
					UiCtrlGridBar1.txtGridTitle.Text = "Shop Inventory Matrix Report";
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
	}

	private DataTable AddValue_InDatatable(DataTable dtMain)
	{
		DataTable result = default(DataTable);
		return result;
	}

	private DataTable AddSizes(DataTable dtMain)
	{
		DataTable dataTable = dtMain.Clone();
		string strSql = "SELECT  tblDefSizes.size_id, field_code as size  From tblDefSizes   Where (line_item_id in (" + ctrlProductSelection.lstLineItems.SelectedIDs + "))  ORDER BY tblDefSizes.sort_order, tblDefSizes.field_code";
		DataTable dataTable2 = new DALReports().GetDataTable(strSql);
		UniqueConstraint constraint = new UniqueConstraint("Size", dataTable2.Columns[1], isPrimaryKey: true);
		dataTable2.Constraints.Add(constraint);
		checked
		{
			if (dataTable2 != null)
			{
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
					DataColumn column = new DataColumn(Conversions.ToString(dataTable2.Rows[num2]["Size"]), typeof(int));
					DataColumn column2 = new DataColumn(Conversions.ToString(Operators.ConcatenateObject(dataTable2.Rows[num2]["Size"], "R-Price")), typeof(double));
					DataColumn column3 = new DataColumn(Conversions.ToString(Operators.ConcatenateObject(dataTable2.Rows[num2]["Size"], "R-Value")), typeof(double));
					DataColumn column4 = new DataColumn(Conversions.ToString(Operators.ConcatenateObject(dataTable2.Rows[num2]["Size"], "Cost-Price")), typeof(double));
					DataColumn column5 = new DataColumn(Conversions.ToString(Operators.ConcatenateObject(dataTable2.Rows[num2]["Size"], "Cost-Value")), typeof(double));
					dataTable.Columns.Add(column);
					dataTable.Columns.Add(column2);
					dataTable.Columns.Add(column3);
					dataTable.Columns.Add(column4);
					dataTable.Columns.Add(column5);
					num2++;
				}
				DataColumn column6 = new DataColumn("Total Qty", typeof(double));
				dataTable.Columns.Add(column6);
				DataColumn column7 = new DataColumn("Total Value", typeof(double));
				dataTable.Columns.Add(column7);
				int num5 = dtMain.Rows.Count - 1;
				int num6 = 0;
				string left = default(string);
				string left2 = default(string);
				DataRow dataRow = default(DataRow);
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					if (Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(left, dtMain.Rows[num6]["Product Code"], TextCompare: false), Operators.CompareObjectEqual(left2, dtMain.Rows[num6]["Colour"], TextCompare: false))))
					{
						dataRow["Product Code"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Product Code"]);
						dataRow["Colour"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Colour"]);
						dataRow["Product Name"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Product Name"]);
						dataRow["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Product_Item_ID"]);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Size"]),
							Conversion.Val(dtMain.Rows[num6]["Quantity"].ToString() + "")
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "R-Price"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Price"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "R-Value"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Value"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "Cost-Price"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Cost Price"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "Cost-Value"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Cost Value"])
						}, null, null);
					}
					else
					{
						dataRow = dataTable.NewRow();
						dataRow["Product Code"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Product Code"]);
						dataRow["Product Name"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Product Name"]);
						dataRow["Colour"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Colour"]);
						dataRow["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Product_Item_ID"]);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Size"]),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Quantity"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "R-Price"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Price"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "R-Value"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Value"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "Cost-Price"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Cost Price"])
						}, null, null);
						NewLateBinding.LateSet(dataRow, null, "Item", new object[2]
						{
							Operators.ConcatenateObject(dtMain.Rows[num6]["Size"], "Cost-Value"),
							RuntimeHelpers.GetObjectValue(dtMain.Rows[num6]["Cost Value"])
						}, null, null);
						dataTable.Rows.Add(dataRow);
					}
					left = Conversions.ToString(dtMain.Rows[num6]["Product Code"]);
					left2 = Conversions.ToString(dtMain.Rows[num6]["Colour"]);
					num6++;
				}
				return dataTable;
			}
			DataTable result = default(DataTable);
			return result;
		}
	}

	private void frmShopInventoryMatrix_Activated(object sender, EventArgs e)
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

	private void frmShopInventoryMatrix_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			ctrlProductSelection.lstLineItems.btnSelectAll.Visible = false;
			ctrlProductSelection.lstLineItems.btnInverse.Visible = false;
			ctrlProductSelection.lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			cmbView.SelectedIndex = 0;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.ConfigureControl();
			ReSetControls();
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

	private void frmShopInventoryMatrix_Keydown(object sender, KeyEventArgs e)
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

	private void frmShopInventoryMatrix_Resize(object sender, EventArgs e)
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

	private void chkProductDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount > 0)
		{
			grdAllRecords.RootTable.Columns[1].Visible = chkProductDetail.Checked;
		}
	}

	private void optRetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			return;
		}
		checked
		{
			if (chkShowPrice.Checked)
			{
				int length = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num = grdAllRecords.RootTable.Columns.Count - 3;
				int num2 = length;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = true;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Val", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = true;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					num2++;
				}
			}
			if (optCost.Checked)
			{
				grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Cost Value";
			}
			else
			{
				grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Retail Value";
			}
			ApplyGridSettings();
		}
	}

	private void optCost_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			return;
		}
		checked
		{
			if (chkShowPrice.Checked)
			{
				int length = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num = grdAllRecords.RootTable.Columns.Count - 3;
				int num2 = length;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Val", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = true;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = true;
					}
					num2++;
				}
			}
			if (optCost.Checked)
			{
				grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Cost Value";
			}
			else
			{
				grdAllRecords.RootTable.Columns["Total Value"].Caption = "Total Retail Value";
			}
			ApplyGridSettings();
		}
	}

	private void chkShowPrice_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			return;
		}
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			optCost.Checked = false;
			optRetail.Checked = true;
		}
		int length = Enum.GetValues(typeof(EnumGridDetail)).Length;
		checked
		{
			int num = grdAllRecords.RootTable.Columns.Count - 3;
			int num2 = length;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (optRetail.Checked)
				{
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = chkShowPrice.Checked;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Val", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = chkShowPrice.Checked;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
				}
				else if (optCost.Checked)
				{
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Val", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = chkShowPrice.Checked;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = chkShowPrice.Checked;
					}
				}
				else
				{
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "R. Val", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Price", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
					if (Operators.CompareString(grdAllRecords.RootTable.Columns[num2].Caption, "Cst. Value", TextCompare: false) == 0)
					{
						grdAllRecords.RootTable.Columns[num2].Visible = false;
					}
				}
				num2++;
			}
			ApplyGridSettings();
		}
	}

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				chkProductDetail.Checked = Conversions.ToBoolean(Interaction.IIf(Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail")), true, false));
				chkShowPrice.Checked = false;
				optRetail.Checked = true;
				optCost.Checked = false;
				chkHideZero.Checked = false;
				cmbView.SelectedIndex = 0;
			}
			else
			{
				chkProductDetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkProductDetail.Name)["Key_Values"]);
				chkShowPrice.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkShowPrice.Name)["Key_Values"]);
				optRetail.Checked = Conversions.ToBoolean(tbl.Rows.Find(optRetail.Name)["Key_Values"]);
				optCost.Checked = Conversions.ToBoolean(tbl.Rows.Find(optCost.Name)["Key_Values"]);
				chkHideZero.Checked = Conversions.ToBoolean(tbl.Rows.Find(chkHideZero.Name)["Key_Values"]);
				cmbView.Text = Conversions.ToString(tbl.Rows.Find(cmbView.Name)["Key_Values"]);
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

	private void chkHideZero_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			return;
		}
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		string[] array = default(string[]);
		if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
		{
			array = ModUtlVariables.gstrSelectedAttribute.Split(',');
		}
		int num;
		if (array == null)
		{
			num = 0;
		}
		else
		{
			array = ModUtlVariables.gstrSelectedAttribute.Split(',');
			num = array.Length;
		}
		checked
		{
			if (chkHideZero.Checked)
			{
				DataTable dataTable2 = dataTable.Clone();
				string text = "";
				int length = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num2 = grdAllRecords.RootTable.Columns.Count - (3 + num);
				int num3 = length;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 <= num5)
					{
						if (!((Operators.CompareString(grdAllRecords.RootTable.Columns[num3].Type.ToString(), "System.String", TextCompare: false) == 0) | (Operators.CompareString(grdAllRecords.RootTable.Columns[num3].Type.ToString(), "System.DateTime", TextCompare: false) == 0)) && Operators.ConditionalCompareObjectEqual(grdAllRecords.GetTotalRow().Cells[num3].Value, 0, TextCompare: false))
						{
							grdAllRecords.RootTable.Columns[num3].Visible = false;
							grdAllRecords.RootTable.Columns[num3].Tag = "H";
						}
						num3++;
						continue;
					}
					break;
				}
			}
			else
			{
				int length2 = Enum.GetValues(typeof(EnumGridDetail)).Length;
				int num6 = grdAllRecords.RootTable.Columns.Count - (3 + num);
				int num7 = length2;
				while (true)
				{
					int num8 = num7;
					int num5 = num6;
					if (num8 > num5)
					{
						break;
					}
					if (!((Operators.CompareString(grdAllRecords.RootTable.Columns[num7].Type.ToString(), "System.String", TextCompare: false) == 0) | (Operators.CompareString(grdAllRecords.RootTable.Columns[num7].Type.ToString(), "System.DateTime", TextCompare: false) == 0)) && Operators.ConditionalCompareObjectEqual(grdAllRecords.RootTable.Columns[num7].Tag, "H", TextCompare: false))
					{
						grdAllRecords.RootTable.Columns[num7].Visible = true;
					}
					num7++;
				}
			}
			ApplyGridSettings();
		}
	}
}
