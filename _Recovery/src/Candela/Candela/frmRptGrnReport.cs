using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRptGrnReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		ProductCode,
		ProductName,
		Size,
		Colour,
		PoRef,
		Rate,
		Quantity,
		Amount
	}

	private enum EnumGridDetailColor
	{
		Colour,
		PoRef,
		Rate,
		Quantity,
		Amount
	}

	private enum EnumGridDetailSize
	{
		Size,
		PoRef,
		Rate,
		Quantity,
		Amount
	}

	private enum EnumGridDetailProductNo
	{
		ProductCode,
		PoRef,
		Rate,
		Quantity,
		Amount
	}

	private enum EnumSummaryOption
	{
		No,
		Color,
		Size,
		ProductNo
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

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

	[AccessedThroughProperty("cmbVendor")]
	private ComboBox _cmbVendor;

	[AccessedThroughProperty("OptItemWise")]
	private RadioButton _OptItemWise;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbLineItems")]
	private ComboBox _cmbLineItems;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtBarcode")]
	private uiCtrlProductCode _txtBarcode;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string strSummaryOption;

	private bool blnDataLoaded;

	private DataTable ObjDtRpt;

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

	internal virtual ComboBox cmbVendor
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbVendor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbVendor = value;
		}
	}

	internal virtual RadioButton OptItemWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _OptItemWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OptItemWise = value;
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

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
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
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged -= value2;
			}
			_CheckBox1 = value;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged += value2;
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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual ComboBox cmbLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLineItems_SelectedIndexChanged;
			if (_cmbLineItems != null)
			{
				_cmbLineItems.SelectedIndexChanged -= value2;
			}
			_cmbLineItems = value;
			if (_cmbLineItems != null)
			{
				_cmbLineItems.SelectedIndexChanged += value2;
			}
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

	internal virtual RadioButton optSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSummary = value;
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

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual uiCtrlProductCode txtBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBarcode = value;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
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

	public frmRptGrnReport()
	{
		base.Load += frmSalePersonWiseSalesReport_Load;
		base.KeyDown += frmDefCity_KeyDown;
		base.Activated += frmSalePersonWiseSalesReport_Activated;
		base.Resize += frmSalePersonWiseSalesReport_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		blnDataLoaded = false;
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
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtBarcode = new Candela.uiCtrlProductCode();
		this.cmbLineItems = new System.Windows.Forms.ComboBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.optSummary = new System.Windows.Forms.RadioButton();
		this.OptItemWise = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbVendor = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.DateTimePicker2 = new System.Windows.Forms.DateTimePicker();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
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
		this.Label6 = new System.Windows.Forms.Label();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		System.Drawing.Point location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		System.Drawing.Size size = new System.Drawing.Size(1020, 494);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.GroupBox6);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1009, 488);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shops";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(328, 19);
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
		size = new System.Drawing.Size(252, 309);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 17;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox6.Controls.Add(this.txtBarcode);
		this.GroupBox6.Controls.Add(this.Label5);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox6;
		location = new System.Drawing.Point(6, 208);
		groupBox3.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox6;
		size = new System.Drawing.Size(316, 57);
		groupBox4.Size = size;
		this.GroupBox6.TabIndex = 16;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Product";
		this.txtBarcode.AllowHold = false;
		this.txtBarcode.AllowiWeightBarCodeScanning = false;
		this.txtBarcode.ApplyLineItemFilter = true;
		this.txtBarcode.BarcodeType = "";
		this.txtBarcode.batchNo = "";
		this.txtBarcode.ClearAfterSelection = true;
		this.txtBarcode.CombinitionCode = "";
		this.txtBarcode.CombinitionID = 0;
		this.txtBarcode.CombinitionName = "";
		this.txtBarcode.CompleteLengthWhenEmpty = true;
		this.txtBarcode.ConFactor = 1.0;
		this.txtBarcode.CostPrice = 0.0;
		this.txtBarcode.CustomerBarCodeEnabled = false;
		this.txtBarcode.EditMask = "";
		this.txtBarcode.EnableProductCodeSecurity = false;
		this.txtBarcode.FilterByLineItemCombo = this.cmbLineItems;
		this.txtBarcode.IsLoyaltyClubItem = false;
		this.txtBarcode.IsNestedBarcode = false;
		this.txtBarcode.IsNewRecord = true;
		this.txtBarcode.IsOneLoadLineItem = false;
		this.txtBarcode.IsWeightedBarcode = false;
		this.txtBarcode.KeepFocus = true;
		this.txtBarcode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtBarcode.LastSelectedLineItem = null;
		this.txtBarcode.LineItemID = 0;
		this.txtBarcode.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtBarcode;
		location = new System.Drawing.Point(71, 19);
		obj3.Location = location;
		this.txtBarcode.Name = "txtBarcode";
		this.txtBarcode.NestedBarcodeID = 0L;
		this.txtBarcode.NestedBarcodePackQty = 0.0;
		this.txtBarcode.NewMode = true;
		this.txtBarcode.Price = 0.0;
		this.txtBarcode.ProdControl = null;
		this.txtBarcode.ProductCode = "";
		this.txtBarcode.ProductCombinitionID = 0;
		this.txtBarcode.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtBarcode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtBarcode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtBarcode.ProductID = 0;
		this.txtBarcode.ProductItemID = 0;
		this.txtBarcode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtBarcode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtBarcode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtBarcode;
		size = new System.Drawing.Size(229, 20);
		obj4.Size = size;
		this.txtBarcode.SizeCode = "";
		this.txtBarcode.SizeID = 0;
		this.txtBarcode.SizeName = "";
		this.txtBarcode.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtBarcode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtBarcode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtBarcode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtBarcode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtBarcode.Stock = 0.0;
		this.txtBarcode.SupplierID = "";
		this.txtBarcode.TabIndex = 14;
		this.txtBarcode.Tag = "";
		this.txtBarcode.UsingForSessions = false;
		this.txtBarcode.VAT = 0.0;
		this.txtBarcode.VatType = "";
		this.txtBarcode.VatValue = 0.0;
		this.txtBarcode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.cmbLineItems.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLineItems.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItems;
		location = new System.Drawing.Point(71, 21);
		comboBox.Location = location;
		this.cmbLineItems.Name = "cmbLineItems";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItems;
		size = new System.Drawing.Size(229, 21);
		comboBox2.Size = size;
		this.cmbLineItems.TabIndex = 6;
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label = this.Label5;
		location = new System.Drawing.Point(6, 22);
		label.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label2 = this.Label5;
		size = new System.Drawing.Size(44, 13);
		label2.Size = size;
		this.Label5.TabIndex = 13;
		this.Label5.Text = "Product";
		this.GroupBox5.Controls.Add(this.optSummary);
		this.GroupBox5.Controls.Add(this.OptItemWise);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(6, 271);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(316, 57);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 15;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Group By";
		this.optSummary.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optSummary;
		location = new System.Drawing.Point(130, 24);
		radioButton.Location = location;
		this.optSummary.Name = "optSummary";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummary;
		size = new System.Drawing.Size(68, 17);
		radioButton2.Size = size;
		this.optSummary.TabIndex = 11;
		this.optSummary.Text = "&Summary";
		this.optSummary.UseVisualStyleBackColor = true;
		this.OptItemWise.AutoSize = true;
		this.OptItemWise.Checked = true;
		System.Windows.Forms.RadioButton optItemWise = this.OptItemWise;
		location = new System.Drawing.Point(42, 24);
		optItemWise.Location = location;
		this.OptItemWise.Name = "OptItemWise";
		System.Windows.Forms.RadioButton optItemWise2 = this.OptItemWise;
		size = new System.Drawing.Size(72, 17);
		optItemWise2.Size = size;
		this.OptItemWise.TabIndex = 10;
		this.OptItemWise.TabStop = true;
		this.OptItemWise.Text = "&Item Wise";
		this.OptItemWise.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.Label4);
		this.GroupBox4.Controls.Add(this.cmbLineItems);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(6, 145);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(316, 57);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 14;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Line Item Selection ";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(6, 24);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(55, 13);
		label4.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "Line Items";
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.cmbVendor);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox3;
		location = new System.Drawing.Point(6, 82);
		groupBox9.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox3;
		size = new System.Drawing.Size(316, 57);
		groupBox10.Size = size;
		this.GroupBox3.TabIndex = 13;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Vendor Selection";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(6, 24);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(41, 13);
		label6.Size = size;
		this.Label3.TabIndex = 12;
		this.Label3.Text = "Vendor";
		this.cmbVendor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbVendor.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbVendor;
		location = new System.Drawing.Point(71, 21);
		comboBox3.Location = location;
		this.cmbVendor.Name = "cmbVendor";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbVendor;
		size = new System.Drawing.Size(229, 21);
		comboBox4.Size = size;
		this.cmbVendor.TabIndex = 6;
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.DateTimePicker2);
		this.GroupBox2.Controls.Add(this.DateTimePicker1);
		this.GroupBox2.Controls.Add(this.CheckBox1);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox2;
		location = new System.Drawing.Point(6, 19);
		groupBox11.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox2;
		size = new System.Drawing.Size(316, 57);
		groupBox12.Size = size;
		this.GroupBox2.TabIndex = 7;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Date Range";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(171, 26);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(10, 13);
		label8.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "-";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label1;
		location = new System.Drawing.Point(6, 25);
		label9.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label10 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label10.Size = size;
		this.Label1.TabIndex = 11;
		this.Label1.Text = "Date";
		this.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.DateTimePicker2;
		location = new System.Drawing.Point(187, 22);
		dateTimePicker.Location = location;
		this.DateTimePicker2.Name = "DateTimePicker2";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.DateTimePicker2;
		size = new System.Drawing.Size(113, 20);
		dateTimePicker2.Size = size;
		this.DateTimePicker2.TabIndex = 10;
		this.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.DateTimePicker1;
		location = new System.Drawing.Point(71, 22);
		dateTimePicker3.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.DateTimePicker1;
		size = new System.Drawing.Size(97, 20);
		dateTimePicker4.Size = size;
		this.DateTimePicker1.TabIndex = 8;
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(42, 25);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 9;
		this.CheckBox1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(770, 449);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 29);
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
		size = new System.Drawing.Size(1028, 520);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 11;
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
		location = new System.Drawing.Point(2, 551);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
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
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label11 = this.Label6;
		location = new System.Drawing.Point(4, 2);
		label11.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label12 = this.Label6;
		size = new System.Drawing.Size(445, 24);
		label12.Size = size;
		this.Label6.TabIndex = 15;
		this.Label6.Text = "F-03 GRN Item Wise Report";
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.DateTimePicker2;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(785, 30);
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
		size = new System.Drawing.Size(237, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.DateTimePicker1;
		this.UiCtrlReportTemplate1.TabIndex = 17;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Panel2.Controls.Add(this.Label6);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1026, 27);
		panel5.Size = size;
		this.Panel2.TabIndex = 18;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmRptGrnReport";
		this.Text = "F-03 GRN Item Wise Report";
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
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
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy();
			cmbLineItems.DisplayMember = dataTable.Columns["Line Item Name"].ColumnName;
			cmbLineItems.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			cmbLineItems.DataSource = dataTable;
			cmbVendor.DisplayMember = dataTable2.Columns[1].ColumnName;
			cmbVendor.ValueMember = dataTable2.Columns[0].ColumnName;
			cmbVendor.DataSource = dataTable2;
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
			if ((CheckBox1.Checked && DateTime.Compare(DateTimePicker1.Value.Date, DateTimePicker2.Value.Date) > 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				DateTimePicker1.Focus();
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

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
		Hashtable hashtable = new Hashtable();
		if (OptItemWise.Checked)
		{
			if (Operators.CompareString(Label6.Text, "F-03 GRN Item Wise Report", TextCompare: false) == 0)
			{
				hashtable.Add("ReportPath", "\\Purchase\\rptgrnreport.rpt");
			}
			else
			{
				hashtable.Add("ReportPath", "\\Purchase\\rptgrnItemWiseReport.rpt");
			}
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
			hashtable.Add("ShowHeader", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue, "", TextCompare: false) == 0, true, systemConfigurationValue)));
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (CheckBox1.Checked)
			{
				hashtable.Add("FromDate", DateTimePicker1.Value.Date);
				hashtable.Add("ToDate", DateTimePicker2.Value.Date);
			}
			else
			{
				hashtable.Add("FromDate", "---------");
				hashtable.Add("ToDate", "----------");
			}
		}
		else
		{
			if (Operators.CompareString(Label6.Text, "F-03 GRN Item Wise Report", TextCompare: false) == 0)
			{
				hashtable.Add("ReportPath", "\\Purchase\\rptgrnsummaryReport.rpt");
			}
			else
			{
				hashtable.Add("ReportPath", "\\Purchase\\rptgrnSummary.rpt");
			}
			string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header");
			hashtable.Add("ShowHeader", RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(systemConfigurationValue2, "", TextCompare: false) == 0, true, systemConfigurationValue2)));
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (CheckBox1.Checked)
			{
				hashtable.Add("FromDate", DateTimePicker1.Value.Date);
				hashtable.Add("ToDate", DateTimePicker2.Value.Date);
			}
			else
			{
				hashtable.Add("FromDate", "---------");
				hashtable.Add("ToDate", "----------");
			}
		}
		hashtable.Add("IsCostUser", RuntimeHelpers.GetObjectValue(Interaction.IIf(ModUtlVariables.gObjUserInfo.IsCostUser, true, false)));
		hashtable.Add("blnEnablePointInQty", global::Utility.Utility.gintQtyRound);
		hashtable.Add("blnEnablePointInValue", global::Utility.Utility.gintAmountRound);
		if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList))
		{
			global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
		}
		global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void ShowResult()
	{
		try
		{
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			string text = " WHERE 1=1 and   (invoice_no <> 'ClosingInv')  ";
			if (lstShopInfo.SelectedIDs.Length > 0)
			{
				text = text + " and tblProductionInventory.Shop_id in(" + lstShopInfo.SelectedIDs + ") ";
			}
			string text2 = default(string);
			if (OptItemWise.Checked)
			{
				text2 = "            SELECT     TOP 100 PERCENT dbo.tblSupplierInvoice.invoice_no, dbo.tblProductionInventory.transaction_date,";
				text2 = ((!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"))) ? (text2 + " case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else dbo.tblDefProducts.Product_number end AS Product,") : (text2 + "                   dbo.tblDefProducts.Product_number AS Product,"));
				if (!flag)
				{
					text2 += "                  dbo.tblDefProducts.item_name AS product_name, dbo.tblDefSizes.field_code AS size_code, dbo.tblDefCombinitions.field_name AS comb_name,";
					text2 += "                    dbo.tblProductionInventory.transfer_quantity,";
					text2 += "                   dbo.tblProductionInventory.Product_Unit_Price ";
					text2 += "                   AS Product_Unit_Price, convert ( varchar , dbo.tblPurchaseOrders.po_no ) + '(' + ISNULL(dbo.tblPurchaseOrders.po_ref_no , 0 ) + ')'  AS po_ref_no,";
					text2 += "                   ISNULL(dbo.tblPurchaseOrders.po_no, 0) AS po_no, dbo.tblPurchaseOrders.po_date, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name,";
					text2 += "                   dbo.tblDefSuppliers.field_name AS Supplier_Name, dbo.tblSupplierInvoice.batch_no";
					text2 += "          FROM   dbo.tblDefSizes INNER JOIN";
					text2 += "                    dbo.tblDefProducts INNER JOIN";
					text2 += "                    dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN";
					text2 += "                    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id ON";
					text2 += "                    dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN";
					text2 += "                    dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID LEFT OUTER JOIN";
					text2 += "                    dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN";
					text2 += "                    dbo.tblDefSuppliers INNER JOIN";
					text2 += "                    dbo.tblPurchaseOrders RIGHT OUTER JOIN";
					text2 += "                   dbo.tblSupplierInvoice ON dbo.tblPurchaseOrders.po_id = dbo.tblSupplierInvoice.po_id ON";
					text2 += "                  dbo.tblDefSuppliers.supplier_id = dbo.tblSupplierInvoice.supplier_id ON";
					text2 += "                 tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.batch_no = dbo.tblSupplierInvoice.batch_no inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id And (tblProductionInventory.batch_type = 'Purchase')";
				}
				else
				{
					text2 += "                  dbo.tblDefProducts.item_name AS product_name, dbo.tblDefSizes.field_code AS size_code, dbo.tblDefCombinitions.field_name AS comb_name,";
					text2 += "                    dbo.tblProductionInventory.transfer_quantity,";
					text2 += "                   dbo.tblProductionInventory.Product_Unit_Price ";
					text2 += "                   AS Product_Unit_Price, convert ( varchar , dbo.tblPurchaseOrders.po_no ) + '(' + ISNULL(dbo.tblPurchaseOrders.po_ref_no, 0 )+ ')'  AS po_ref_no ,";
					text2 += "                   ISNULL(dbo.tblPurchaseOrders.po_no, 0) AS po_no, dbo.tblPurchaseOrders.po_date, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name,";
					text2 += "                   dbo.tblDefSuppliers.field_name AS Supplier_Name, dbo.tblSupplierInvoice.batch_no";
					text2 += "          FROM   dbo.tblDefSizes INNER JOIN";
					text2 += "                    dbo.tblDefProducts INNER JOIN";
					text2 += "                    dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN";
					text2 += "                    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id ON";
					text2 += "                    dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN";
					text2 += "                    dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID LEFT OUTER JOIN";
					text2 += "                    dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN";
					text2 += "                    dbo.tblDefSuppliers INNER JOIN";
					text2 += "                    dbo.tblPurchaseOrders RIGHT OUTER JOIN";
					text2 += "                   dbo.tblSupplierInvoice ON dbo.tblPurchaseOrders.po_id = dbo.tblSupplierInvoice.po_id  and dbo.tblPurchaseOrders.Shop_id = dbo.tblSupplierInvoice.Shop_id and dbo.tblPurchaseOrders.UserType = dbo.tblSupplierInvoice.UserType ON";
					text2 += "                  dbo.tblDefSuppliers.supplier_id = dbo.tblSupplierInvoice.supplier_id ON";
					text2 += "                 tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.batch_no = dbo.tblSupplierInvoice.batch_no inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id And (tblProductionInventory.batch_type = 'Purchase')";
				}
			}
			else if (!flag)
			{
				text2 += " SELECT     TOP 100 PERCENT Product, product_name, SUM(Qty) AS Qty, field_name, Supplier_Name, SUM(Amount) AS Amount, AVG(Product_Unit_Price)";
				text2 += "                  AS Product_Unit_Price";
				text2 += " FROM         (";
				text2 += "    SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS Product, dbo.tblDefProducts.item_name AS product_name,";
				text2 += "                       SUM(dbo.tblProductionInventory.transfer_quantity) AS Qty, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name, dbo.tblDefSuppliers.field_name AS Supplier_Name,";
				text2 += "                       SUM(dbo.tblProductionInventory.Product_Unit_Price * dbo.tblProductionInventory.transfer_quantity) AS Amount,";
				text2 += "                        AVG(dbo.tblProductionInventory.Product_Unit_Price) AS Product_Unit_Price";
				text2 += "          FROM   dbo.tblDefSizes INNER JOIN";
				text2 += "                    dbo.tblDefProducts INNER JOIN";
				text2 += "                    dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN";
				text2 += "                    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id ON";
				text2 += "                    dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN";
				text2 += "                    dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefSuppliers INNER JOIN";
				text2 += "                    dbo.tblPurchaseOrders RIGHT OUTER JOIN";
				text2 += "                   dbo.tblSupplierInvoice ON dbo.tblPurchaseOrders.po_id = dbo.tblSupplierInvoice.po_id ON";
				text2 += "                  dbo.tblDefSuppliers.supplier_id = dbo.tblSupplierInvoice.supplier_id ON";
				text2 += "                  tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.batch_no = dbo.tblSupplierInvoice.batch_no And (tblProductionInventory.batch_type = 'Purchase')";
			}
			else
			{
				text2 += " SELECT     TOP 100 PERCENT Product, product_name, SUM(Qty) AS Qty, field_name, Supplier_Name, SUM(Amount) AS Amount, AVG(Product_Unit_Price)";
				text2 += "                  AS Product_Unit_Price";
				text2 += " FROM         (";
				text2 += "    SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS Product, dbo.tblDefProducts.item_name AS product_name,";
				text2 += "                       SUM(dbo.tblProductionInventory.transfer_quantity) AS Qty, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name, dbo.tblDefSuppliers.field_name AS Supplier_Name,";
				text2 += "                       SUM(dbo.tblProductionInventory.Product_Unit_Price * dbo.tblProductionInventory.transfer_quantity) AS Amount,";
				text2 += "                        AVG(dbo.tblProductionInventory.Product_Unit_Price) AS Product_Unit_Price";
				text2 += "          FROM   dbo.tblDefSizes INNER JOIN";
				text2 += "                    dbo.tblDefProducts INNER JOIN";
				text2 += "                    dbo.tblProductItem ON dbo.tblDefProducts.product_id = dbo.tblProductItem.Product_ID INNER JOIN";
				text2 += "                    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_ID = dbo.tblDefCombinitions.Combinition_id ON";
				text2 += "                    dbo.tblDefSizes.size_id = dbo.tblProductItem.Size_ID INNER JOIN";
				text2 += "                    dbo.tblProductionInventory ON dbo.tblProductItem.Product_Item_ID = dbo.tblProductionInventory.Product_Item_ID LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefProductGroups ON dbo.tblDefProducts.Product_group_id = dbo.tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                    dbo.tblDefSuppliers INNER JOIN";
				text2 += "                    dbo.tblPurchaseOrders RIGHT OUTER JOIN";
				text2 += "                   dbo.tblSupplierInvoice ON dbo.tblPurchaseOrders.po_id = dbo.tblSupplierInvoice.po_id  and dbo.tblPurchaseOrders.Shop_id = dbo.tblSupplierInvoice.Shop_id and dbo.tblPurchaseOrders.UserType = dbo.tblSupplierInvoice.UserType ON";
				text2 += "                  dbo.tblDefSuppliers.supplier_id = dbo.tblSupplierInvoice.supplier_id ON";
				text2 += "                  tblProductionInventory.shop_id = tblSupplierInvoice.shop_id AND dbo.tblProductionInventory.batch_no = dbo.tblSupplierInvoice.batch_no And (tblProductionInventory.batch_type = 'Purchase')";
			}
			if (cmbVendor.SelectedIndex > 0)
			{
				text = text + " AND dbo.tblDefSuppliers.field_name = '" + Strings.Replace(cmbVendor.Text, "'", "''") + "'  ";
			}
			if (Operators.CompareString(txtBarcode.txtProductCode.Text, "", TextCompare: false) != 0)
			{
				text = text + " AND dbo.tblDefProducts.Product_code  =  '" + Strings.Trim(txtBarcode.txtProductCode.Text) + "'";
			}
			if (cmbLineItems.SelectedIndex > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " AND (dbo.tblDefProducts.line_item_id  = '", cmbLineItems.SelectedValue), "')  "));
			}
			if (CheckBox1.Checked)
			{
				text = text + " AND dbo.tblProductionInventory.transaction_date BETWEEN  '" + Strings.Format(DateTimePicker1.Value.Date, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(DateTimePicker2.Value.Date, "yyyy-MM-dd") + " 23:59:59' ";
			}
			text += " AND (dbo.tblProductionInventory.transfer_quantity <> 0)";
			if (OptItemWise.Checked)
			{
				if (!flag)
				{
					text2 += text;
					text2 += "  UNION ALL ";
					text2 += "   SELECT     TOP 100 PERCENT tblSuppPurchaseReturn.return_no AS invoice_no, tblProductionInventory.transaction_date,";
					text2 = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0) ? (text2 + " case when tbldefproducts.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end AS Product,") : (text2 + "                   tblDefProducts.Product_number AS Product,"));
					text2 += "                  tblDefProducts.item_name AS product_name, tblDefSizes.field_code AS size_code, tblDefCombinitions.field_name AS comb_name,";
					text2 += "                  tblProductionInventory.transfer_quantity , tblProductionInventory.Product_Unit_Price ";
					text2 += "                  AS Product_Unit_Price, convert ( varchar , dbo.tblPurchaseOrders.po_no ) + '(' + ISNULL(dbo.tblPurchaseOrders.po_ref_no, 0 )+ ')'  AS po_ref_no ,";
					text2 += "                  ISNULL(tblPurchaseOrders.po_no, 0) AS po_no, tblPurchaseOrders.po_date, ISNULL(tblDefProductGroups.field_name, 'None') AS field_name,";
					text2 += "                  tblDefSuppliers.field_name AS Supplier_Name, tblSupplierInvoice.batch_no";
					text2 += "  FROM         tblDefSizes INNER JOIN";
					text2 += "                      tblProductItem INNER JOIN";
					text2 += "                      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
					text2 += "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID ON";
					text2 += "                      tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
					text2 += "                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id  LEFT OUTER JOIN";
					text2 += "                    tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN";
					text2 += "                   tblSupplierInvoice RIGHT OUTER JOIN";
					text2 += "                   tblSuppPurchaseReturn INNER JOIN";
					text2 += "                tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ON";
					text2 += "             tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id LEFT OUTER JOIN";
					text2 += "            tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND";
					text2 += "          tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ";
					text += " AND (tblProductionInventory.batch_type = 'Return')";
					text2 += Strings.Replace(text, "and   (invoice_no <> 'ClosingInv')", "");
				}
				else
				{
					text2 += text;
					text2 += "  UNION ALL ";
					text2 += "   SELECT     TOP 100 PERCENT tblSuppPurchaseReturn.return_no AS invoice_no, tblProductionInventory.transaction_date,";
					text2 = ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_code_only").ToUpper(), "TRUE", TextCompare: false) != 0) ? (text2 + "                   case when tbldeflineitems.isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tblDefProducts.Product_number end  AS Product,") : (text2 + "                   tblDefProducts.Product_number AS Product,"));
					text2 += "                  tblDefProducts.item_name AS product_name, tblDefSizes.field_code AS size_code, tblDefCombinitions.field_name AS comb_name,";
					text2 += "                  tblProductionInventory.transfer_quantity , (tblProductionInventory.Product_Unit_Price / (case when (tblProductionInventory.Purchase_Factor is null or tblProductionInventory.Purchase_Factor = 0) then 1 Else tblProductionInventory.Purchase_Factor End)) ";
					text2 += "                  AS Product_Unit_Price, Convert (varchar , dbo.tblPurchaseOrders.po_no ) + '(' + ISNULL(dbo.tblPurchaseOrders.po_ref_no, 0 )+ ')'  AS po_ref_no,";
					text2 += "                  ISNULL(tblPurchaseOrders.po_no, 0) AS po_no, tblPurchaseOrders.po_date, ISNULL(tblDefProductGroups.field_name, 'None') AS field_name,";
					text2 += "                  tblDefSuppliers.field_name AS Supplier_Name, tblSupplierInvoice.batch_no";
					text2 += "  FROM         tblDefSizes INNER JOIN";
					text2 += "                      tblProductItem INNER JOIN";
					text2 += "                      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
					text2 += "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID ON";
					text2 += "                      tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
					text2 += "                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id  LEFT OUTER JOIN";
					text2 += "                    tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN";
					text2 += "                   tblSupplierInvoice RIGHT OUTER JOIN";
					text2 += "                   tblSuppPurchaseReturn INNER JOIN";
					text2 += "                tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ON";
					text2 += "             tblSupplierInvoice.batch_no = tblSuppPurchaseReturn.invoice_id and tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id LEFT OUTER JOIN";
					text2 += "            tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id  and dbo.tblPurchaseOrders.Shop_id = dbo.tblSupplierInvoice.Shop_id and dbo.tblPurchaseOrders.UserType = dbo.tblSupplierInvoice.UserType ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND";
					text2 += "          tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ";
					text += " AND (tblProductionInventory.batch_type = 'Return')";
					text2 += Strings.Replace(text, "and   (invoice_no <> 'ClosingInv')", "");
				}
			}
			else if (!flag)
			{
				text2 += text;
				text2 += "   GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblDefProductGroups.field_name, tblDefSuppliers.field_name";
				text2 += " UNION ALL ";
				text2 += " SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS Product, dbo.tblDefProducts.item_name AS product_name,";
				text2 += "                       SUM(dbo.tblProductionInventory.transfer_quantity) AS Qty, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name, dbo.tblDefSuppliers.field_name AS Supplier_Name,";
				text2 += "                       SUM(dbo.tblProductionInventory.Product_Unit_Price * dbo.tblProductionInventory.transfer_quantity) AS Amount,";
				text2 += "                        AVG(dbo.tblProductionInventory.Product_Unit_Price) AS Product_Unit_Price";
				text2 += "  FROM         tblDefSizes INNER JOIN";
				text2 += "                      tblProductItem INNER JOIN";
				text2 += "                      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text2 += "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID ON";
				text2 += "                      tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
				text2 += "                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id  LEFT OUTER JOIN";
				text2 += "                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                  tblSupplierInvoice RIGHT OUTER JOIN";
				text2 += "                   tblSuppPurchaseReturn INNER JOIN";
				text2 += "                tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ON";
				text2 += "            tblSupplierInvoice.invoice_id = tblSuppPurchaseReturn.invoice_id LEFT OUTER JOIN";
				text2 += "            tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND";
				text2 += "          tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno";
				text += " AND (tblProductionInventory.batch_type = 'Return')";
				text2 += Strings.Replace(text, "and   (invoice_no <> 'ClosingInv')", "");
			}
			else
			{
				text2 += text;
				text2 += "   GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblDefProductGroups.field_name, tblDefSuppliers.field_name";
				text2 += " UNION ALL ";
				text2 += " SELECT     TOP 100 PERCENT dbo.tblDefProducts.Product_number AS Product, dbo.tblDefProducts.item_name AS product_name,";
				text2 += "                       SUM(dbo.tblProductionInventory.transfer_quantity) AS Qty, Isnull(dbo.tblDefProductGroups.field_name,'None') as field_name, dbo.tblDefSuppliers.field_name AS Supplier_Name,";
				text2 += "                       SUM((dbo.tblProductionInventory.Product_Unit_Price / (case when (tblProductionInventory.Purchase_Factor is null or tblProductionInventory.Purchase_Factor = 0) then 1 Else tblProductionInventory.Purchase_Factor End)) * dbo.tblProductionInventory.transfer_quantity) AS Amount,";
				text2 += "                        AVG(dbo.tblProductionInventory.Product_Unit_Price / (case when (tblProductionInventory.Purchase_Factor is null or tblProductionInventory.Purchase_Factor = 0) then 1 Else tblProductionInventory.Purchase_Factor End)) AS Product_Unit_Price";
				text2 += "  FROM         tblDefSizes INNER JOIN";
				text2 += "                      tblProductItem INNER JOIN";
				text2 += "                      tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN";
				text2 += "                      tblProductionInventory ON tblProductItem.Product_Item_ID = tblProductionInventory.Product_Item_ID ON";
				text2 += "                      tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN";
				text2 += "                    tblDefCombinitions ON tblProductItem.Combinition_ID = tblDefCombinitions.Combinition_id  LEFT OUTER JOIN";
				text2 += "                   tblDefProductGroups ON tblDefProducts.Product_group_id = tblDefProductGroups.product_group_id LEFT OUTER JOIN";
				text2 += "                  tblSupplierInvoice RIGHT OUTER JOIN";
				text2 += "                   tblSuppPurchaseReturn INNER JOIN";
				text2 += "                tblDefSuppliers ON tblSuppPurchaseReturn.supplier_id = tblDefSuppliers.supplier_id ON";
				text2 += "            tblSupplierInvoice.batch_no = tblSuppPurchaseReturn.invoice_id and tblSupplierInvoice.shop_id = tblSuppPurchaseReturn.shop_id LEFT OUTER JOIN";
				text2 += "            tblPurchaseOrders ON tblSupplierInvoice.po_id = tblPurchaseOrders.po_id  and dbo.tblPurchaseOrders.Shop_id = dbo.tblSupplierInvoice.Shop_id and dbo.tblPurchaseOrders.UserType = dbo.tblSupplierInvoice.UserType ON tblProductionInventory.shop_id = tblSuppPurchaseReturn.shop_id AND";
				text2 += "          tblProductionInventory.Batch_No = tblSuppPurchaseReturn.return_batchno";
				text += " AND (tblProductionInventory.batch_type = 'Return')";
				text2 += Strings.Replace(text, "and   (invoice_no <> 'ClosingInv')", "");
			}
			if (!OptItemWise.Checked)
			{
				text2 += "   GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblDefProductGroups.field_name, tblDefSuppliers.field_name";
				text2 += "                      ORDER BY tblDefProducts.Product_number) A ";
				text2 += " GROUP BY Product, product_name, field_name, Supplier_Name";
				text2 += " Having SUM(Qty) <> 0";
			}
			DALReports dALReports = new DALReports();
			if (OptItemWise.Checked)
			{
				string strSql = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwGrnReport]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwGrnReport]";
				dALReports.ExecuteQuery(strSql);
				string strSql2 = "CREATE VIEW vwGrnReport AS " + text2;
				dALReports.ExecuteQuery(strSql2);
			}
			else
			{
				string strSql = "if exists (select * from dbo.sysobjects where id = object_id(N'[dbo].[vwGrnmergReport]') and OBJECTPROPERTY(id, N'IsView') = 1)  drop view [dbo].[vwGrnmergReport]";
				dALReports.ExecuteQuery(strSql);
				string strSql2 = "CREATE VIEW vwGrnmergReport AS " + text2;
				dALReports.ExecuteQuery(strSql2);
			}
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Label6.Text;
			rptViewer2.Show();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void frmSalePersonWiseSalesReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			txtBarcode.ProductHelpKey = Keys.F1;
			txtBarcode.ClearAfterSelection = false;
			strSummaryOption = Conversions.ToString(0);
			FillCombos();
			SetConfigurationBaseSetting();
			lstShopInfo.ConfigureControl();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(DateTimePicker1, 7))
			{
				DateTimePicker1.Value = DateTimePicker1.Value.AddDays(-7.0);
			}
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstShopInfo;
			UiCtrlReportTemplate1.StartDateTimePicker = DateTimePicker1;
			UiCtrlReportTemplate1.EndDateTimePicker = DateTimePicker2;
			UiCtrlReportTemplate1.ConfigureControl();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			CheckBox1_CheckedChanged(null, null);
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				cmbLineItems.SelectedIndex = 0;
				cmbVendor.SelectedIndex = 0;
				txtBarcode.txtProductCode.Text = string.Empty;
				CheckBox1.Checked = false;
				OptItemWise.Checked = true;
				DateTimePicker1.Value = CBOCollectionDAL.GetServerDateTime();
				DateTimePicker2.Value = CBOCollectionDAL.GetServerDateTime();
			}
			else
			{
				cmbLineItems.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(cmbLineItems.Name)["Key_Values"]);
				cmbVendor.SelectedValue = RuntimeHelpers.GetObjectValue(tbl.Rows.Find(cmbVendor.Name)["Key_Values"]);
				OptItemWise.Checked = Conversions.ToBoolean(tbl.Rows.Find(OptItemWise.Name)["Key_Values"]);
				optSummary.Checked = Conversions.ToBoolean(tbl.Rows.Find(optSummary.Name)["Key_Values"]);
				CheckBox1.Checked = Conversions.ToBoolean(tbl.Rows.Find(CheckBox1.Name)["Key_Values"]);
				txtBarcode.txtProductCode.Text = Conversions.ToString(tbl.Rows.Find(txtBarcode.Name)["Key_Values"]);
				CheckBox1.Checked = true;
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

	private void cmbLineItems_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbLineItems.SelectedIndex == 0)
		{
			txtBarcode.ApplyLineItemFilter = false;
			txtBarcode.Text = string.Empty;
			txtBarcode.Enabled = false;
		}
		else
		{
			txtBarcode.Enabled = true;
			txtBarcode.ApplyLineItemFilter = true;
		}
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (CheckBox1.Checked)
		{
			DateTimePicker1.Enabled = true;
			DateTimePicker2.Enabled = true;
		}
		else if (!CheckBox1.Checked)
		{
			DateTimePicker1.Enabled = false;
			DateTimePicker2.Enabled = false;
		}
	}
}
