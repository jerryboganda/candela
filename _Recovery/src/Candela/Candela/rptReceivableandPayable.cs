using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class rptReceivableandPayable : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPayableandReceivable")]
	private TabControl _TabPayableandReceivable;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("GrpDate")]
	private GroupBox _GrpDate;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("chkToDate")]
	private CheckBox _chkToDate;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	[AccessedThroughProperty("lblMDIShopSelection")]
	private Label _lblMDIShopSelection;

	[AccessedThroughProperty("lstArea")]
	private uiListControl _lstArea;

	[AccessedThroughProperty("lstCity")]
	private uiListControl _lstCity;

	[AccessedThroughProperty("lstGroups")]
	private uiListControl _lstGroups;

	[AccessedThroughProperty("lstPercent")]
	private uiListControl _lstPercent;

	[AccessedThroughProperty("LabelForViewReport")]
	private Label _LabelForViewReport;

	[AccessedThroughProperty("ComboBoxForViewReport")]
	private ComboBox _ComboBoxForViewReport;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private double strReceivable;

	private double strPayable;

	public const string pbCustReceipt = "CustReceipt";

	public const string pbCustPayment = "CustPayment";

	public const string pbReturn = "Return";

	public const string pbReceipts = "Receipts";

	public const string pbPurchase = "Purchase";

	public const string pbCredit = "Credit";

	public const string pbPayment = "Payment";

	internal virtual TabControl TabPayableandReceivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPayableandReceivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPayableandReceivable = value;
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

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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

	internal virtual GroupBox GrpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpDate = value;
		}
	}

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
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

	internal virtual CheckBox chkToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkToDate_CheckedChanged;
			if (_chkToDate != null)
			{
				_chkToDate.CheckedChanged -= value2;
			}
			_chkToDate = value;
			if (_chkToDate != null)
			{
				_chkToDate.CheckedChanged += value2;
			}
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

	public virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlShop = value;
		}
	}

	internal virtual Label lblMDIShopSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMDIShopSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMDIShopSelection = value;
		}
	}

	internal virtual uiListControl lstArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstArea = value;
		}
	}

	internal virtual uiListControl lstCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstCity_SelectedIndexChaned;
			if (_lstCity != null)
			{
				_lstCity.SelectedIndexChaned -= obj;
			}
			_lstCity = value;
			if (_lstCity != null)
			{
				_lstCity.SelectedIndexChaned += obj;
			}
		}
	}

	internal virtual uiListControl lstGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstGroups = value;
		}
	}

	internal virtual uiListControl lstPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstPercent = value;
		}
	}

	internal virtual Label LabelForViewReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _LabelForViewReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LabelForViewReport = value;
		}
	}

	public virtual ComboBox ComboBoxForViewReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBoxForViewReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBoxForViewReport = value;
		}
	}

	public rptReceivableandPayable()
	{
		base.KeyDown += rptShopSalePosition_KeyDown;
		base.Load += rptShopSalePosition_Load;
		base.Resize += rptShopSalePosition_Resize;
		base.FormClosing += rptReceivableandPayable_FormClosing;
		base.InputLanguageChanging += rptShopSalePosition_InputLanguageChanging;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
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
		this.TabPayableandReceivable = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.LabelForViewReport = new System.Windows.Forms.Label();
		this.ComboBoxForViewReport = new System.Windows.Forms.ComboBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lstPercent = new Candela.uiListControl();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.lblMDIShopSelection = new System.Windows.Forms.Label();
		this.lstArea = new Candela.uiListControl();
		this.lstCity = new Candela.uiListControl();
		this.lstGroups = new Candela.uiListControl();
		this.chkToDate = new System.Windows.Forms.CheckBox();
		this.GrpDate = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.lblToDate = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.lblTitle = new System.Windows.Forms.Label();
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.TabPayableandReceivable.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GrpDate.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.TabPayableandReceivable.Controls.Add(this.TabPgCriteria);
		System.Windows.Forms.TabControl tabPayableandReceivable = this.TabPayableandReceivable;
		System.Drawing.Point location = new System.Drawing.Point(2, 28);
		tabPayableandReceivable.Location = location;
		System.Windows.Forms.TabControl tabPayableandReceivable2 = this.TabPayableandReceivable;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPayableandReceivable2.Margin = margin;
		this.TabPayableandReceivable.Name = "TabPayableandReceivable";
		System.Windows.Forms.TabControl tabPayableandReceivable3 = this.TabPayableandReceivable;
		location = new System.Drawing.Point(0, 0);
		tabPayableandReceivable3.Padding = location;
		this.TabPayableandReceivable.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPayableandReceivable4 = this.TabPayableandReceivable;
		System.Drawing.Size size = new System.Drawing.Size(1024, 525);
		tabPayableandReceivable4.Size = size;
		this.TabPayableandReceivable.TabIndex = 3;
		this.TabPgCriteria.Controls.Add(this.LabelForViewReport);
		this.TabPgCriteria.Controls.Add(this.ComboBoxForViewReport);
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		this.TabPgCriteria.Controls.Add(this.chkToDate);
		this.TabPgCriteria.Controls.Add(this.GrpDate);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1016, 499);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Print";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label labelForViewReport = this.LabelForViewReport;
		location = new System.Drawing.Point(246, 18);
		labelForViewReport.Location = location;
		this.LabelForViewReport.Name = "LabelForViewReport";
		System.Windows.Forms.Label labelForViewReport2 = this.LabelForViewReport;
		size = new System.Drawing.Size(100, 17);
		labelForViewReport2.Size = size;
		this.LabelForViewReport.TabIndex = 63;
		this.LabelForViewReport.Text = "View Report";
		this.ComboBoxForViewReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBoxForViewReport.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBoxForViewReport = this.ComboBoxForViewReport;
		location = new System.Drawing.Point(249, 38);
		comboBoxForViewReport.Location = location;
		this.ComboBoxForViewReport.Name = "ComboBoxForViewReport";
		System.Windows.Forms.ComboBox comboBoxForViewReport2 = this.ComboBoxForViewReport;
		size = new System.Drawing.Size(154, 21);
		comboBoxForViewReport2.Size = size;
		this.ComboBoxForViewReport.TabIndex = 62;
		this.GroupBox2.Controls.Add(this.lstPercent);
		this.GroupBox2.Controls.Add(this.ddlShop);
		this.GroupBox2.Controls.Add(this.lblMDIShopSelection);
		this.GroupBox2.Controls.Add(this.lstArea);
		this.GroupBox2.Controls.Add(this.lstCity);
		this.GroupBox2.Controls.Add(this.lstGroups);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 89);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 344);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 33;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Customer Filter Criteria";
		this.lstPercent.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstPercent.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstPercent.BackColor = System.Drawing.Color.Transparent;
		this.lstPercent.disableWhenChecked = false;
		this.lstPercent.FBREnabled = false;
		this.lstPercent.HeadingLabelName = null;
		this.lstPercent.HeadingText = "Member Types";
		Candela.uiListControl obj = this.lstPercent;
		location = new System.Drawing.Point(191, 35);
		obj.Location = location;
		this.lstPercent.Name = "lstPercent";
		this.lstPercent.OnlyActiveShops = false;
		this.lstPercent.OnlyReplicatedShops = false;
		this.lstPercent.ShopOwnerID = null;
		this.lstPercent.ShowAddNewButton = false;
		this.lstPercent.ShowFilterButton = true;
		this.lstPercent.ShowInverse = true;
		this.lstPercent.ShowMagnifierButton = false;
		this.lstPercent.ShowNoCheck = false;
		this.lstPercent.ShowResetAllButton = false;
		this.lstPercent.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstPercent;
		size = new System.Drawing.Size(159, 262);
		obj2.Size = size;
		this.lstPercent.TabIndex = 32;
		this.lstPercent.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.ddlShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlShop;
		location = new System.Drawing.Point(10, 51);
		comboBox.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShop;
		size = new System.Drawing.Size(154, 21);
		comboBox2.Size = size;
		this.ddlShop.TabIndex = 31;
		System.Windows.Forms.Label label = this.lblMDIShopSelection;
		location = new System.Drawing.Point(9, 33);
		label.Location = location;
		this.lblMDIShopSelection.Name = "lblMDIShopSelection";
		System.Windows.Forms.Label label2 = this.lblMDIShopSelection;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblMDIShopSelection.TabIndex = 30;
		this.lblMDIShopSelection.Text = "Select Shop";
		this.lstArea.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstArea.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstArea.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstArea.BackColor = System.Drawing.Color.Transparent;
		this.lstArea.disableWhenChecked = true;
		this.lstArea.FBREnabled = false;
		this.lstArea.HeadingLabelName = null;
		this.lstArea.HeadingText = "Area";
		Candela.uiListControl obj3 = this.lstArea;
		location = new System.Drawing.Point(706, 35);
		obj3.Location = location;
		this.lstArea.Name = "lstArea";
		this.lstArea.OnlyActiveShops = false;
		this.lstArea.OnlyReplicatedShops = false;
		this.lstArea.ShopOwnerID = null;
		this.lstArea.ShowAddNewButton = false;
		this.lstArea.ShowFilterButton = true;
		this.lstArea.ShowInverse = true;
		this.lstArea.ShowMagnifierButton = false;
		this.lstArea.ShowNoCheck = false;
		this.lstArea.ShowResetAllButton = false;
		this.lstArea.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstArea;
		size = new System.Drawing.Size(159, 262);
		obj4.Size = size;
		this.lstArea.TabIndex = 2;
		this.lstArea.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCity.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCity.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCity.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCity.BackColor = System.Drawing.Color.Transparent;
		this.lstCity.disableWhenChecked = true;
		this.lstCity.FBREnabled = false;
		this.lstCity.HeadingLabelName = null;
		this.lstCity.HeadingText = "City";
		Candela.uiListControl obj5 = this.lstCity;
		location = new System.Drawing.Point(534, 35);
		obj5.Location = location;
		this.lstCity.Name = "lstCity";
		this.lstCity.OnlyActiveShops = false;
		this.lstCity.OnlyReplicatedShops = false;
		this.lstCity.ShopOwnerID = null;
		this.lstCity.ShowAddNewButton = false;
		this.lstCity.ShowFilterButton = true;
		this.lstCity.ShowInverse = true;
		this.lstCity.ShowMagnifierButton = false;
		this.lstCity.ShowNoCheck = false;
		this.lstCity.ShowResetAllButton = false;
		this.lstCity.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCity;
		size = new System.Drawing.Size(159, 262);
		obj6.Size = size;
		this.lstCity.TabIndex = 1;
		this.lstCity.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstGroups.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstGroups.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGroups.BackColor = System.Drawing.Color.Transparent;
		this.lstGroups.disableWhenChecked = true;
		this.lstGroups.FBREnabled = false;
		this.lstGroups.HeadingLabelName = null;
		this.lstGroups.HeadingText = "Group";
		Candela.uiListControl obj7 = this.lstGroups;
		location = new System.Drawing.Point(362, 35);
		obj7.Location = location;
		this.lstGroups.Name = "lstGroups";
		this.lstGroups.OnlyActiveShops = false;
		this.lstGroups.OnlyReplicatedShops = false;
		this.lstGroups.ShopOwnerID = null;
		this.lstGroups.ShowAddNewButton = false;
		this.lstGroups.ShowFilterButton = true;
		this.lstGroups.ShowInverse = true;
		this.lstGroups.ShowMagnifierButton = false;
		this.lstGroups.ShowNoCheck = false;
		this.lstGroups.ShowResetAllButton = false;
		this.lstGroups.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstGroups;
		size = new System.Drawing.Size(159, 262);
		obj8.Size = size;
		this.lstGroups.TabIndex = 0;
		this.lstGroups.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.chkToDate.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkToDate;
		location = new System.Drawing.Point(20, 4);
		checkBox.Location = location;
		this.chkToDate.Name = "chkToDate";
		System.Windows.Forms.CheckBox checkBox2 = this.chkToDate;
		size = new System.Drawing.Size(15, 14);
		checkBox2.Size = size;
		this.chkToDate.TabIndex = 31;
		this.chkToDate.UseVisualStyleBackColor = true;
		this.GrpDate.Controls.Add(this.dtpToDate);
		this.GrpDate.Controls.Add(this.lblToDate);
		this.GrpDate.Enabled = false;
		System.Windows.Forms.GroupBox grpDate = this.GrpDate;
		location = new System.Drawing.Point(10, 4);
		grpDate.Location = location;
		this.GrpDate.Name = "GrpDate";
		System.Windows.Forms.GroupBox grpDate2 = this.GrpDate;
		size = new System.Drawing.Size(200, 69);
		grpDate2.Size = size;
		this.GrpDate.TabIndex = 32;
		this.GrpDate.TabStop = false;
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(10, 35);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(154, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 30;
		System.Windows.Forms.Label label3 = this.lblToDate;
		location = new System.Drawing.Point(5, 16);
		label3.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label4 = this.lblToDate;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblToDate.TabIndex = 29;
		this.lblToDate.Text = "Till Date";
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(763, 455);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 0;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.lblTitle;
		location = new System.Drawing.Point(5, 2);
		label5.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label6 = this.lblTitle;
		size = new System.Drawing.Size(525, 24);
		label6.Size = size;
		this.lblTitle.TabIndex = 2;
		this.lblTitle.Text = "A-05 Payable and Receivable";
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
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 18;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 0;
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
		this.btnFirst.TabIndex = 7;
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
		this.btnCancel.TabIndex = 15;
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
		this.btnPrevious.TabIndex = 8;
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
		this.btnDelete.TabIndex = 14;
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
		this.btnNext.TabIndex = 9;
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
		this.btnUpdate.TabIndex = 13;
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
		this.btnLast.TabIndex = 10;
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
		this.btnSave.TabIndex = 12;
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
		this.btnNew.TabIndex = 11;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.Controls.Add(this.TabPayableandReceivable);
		this.Panel2.Controls.Add(this.lblTitle);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(2, 2);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1024, 551);
		panel5.Size = size;
		this.Panel2.TabIndex = 19;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "rptReceivableandPayable";
		this.Text = "A-05 Payable and Receivable";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPayableandReceivable.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgCriteria.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GrpDate.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = dataSource;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				ddlShop.DisplayMember = "Shop";
				ddlShop.ValueMember = "Shop ID";
				ddlShop.DataSource = filterDataFromDataTable;
			}
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Filter", typeof(string));
			dataTable.Rows.Add("Both");
			dataTable.Rows.Add("Receivable only");
			dataTable.Rows.Add("Payable only");
			ComboBoxForViewReport.DisplayMember = "Filter";
			ComboBoxForViewReport.DataSource = dataTable;
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Operators.CompareString(left, "1", TextCompare: false) == 0)
			{
				if (ddlShop.Items.Count == 2)
				{
					ddlShop.SelectedIndex = 1;
				}
				else
				{
					ddlShop.SelectedIndex = 0;
				}
			}
			else
			{
				ddlShop.SelectedIndex = 0;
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
			if (Operators.ConditionalCompareObjectEqual(ddlShop.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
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
		try
		{
			btnGenerateReport.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		try
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("ReportPath", "\\Account Reports\\rptreceivablepayable.rpt");
			hashtable.Add("CName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("Cadd", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("StrCompanyName", global::Utility.Utility.GetSystemConfigurationValue("Invoice_Company_Name"));
			hashtable.Add("StrCompanyAddress", global::Utility.Utility.GetSystemConfigurationValue("Company_Address"));
			hashtable.Add("ReceivableORPayable", ComboBoxForViewReport.Text);
			double value = default(double);
			if ((strReceivable != 0.0) & (strPayable != 0.0))
			{
				value = strPayable - strReceivable;
			}
			string value2 = ((!(strReceivable > strPayable)) ? "Payable" : "Receivable");
			hashtable.Add("strReceivable", strReceivable);
			hashtable.Add("strPayable", strPayable);
			hashtable.Add("strvalue", value2);
			hashtable.Add("strTotal", Math.Abs(value));
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Header").ToString()))
			{
				hashtable.Add("ShowHeader", true);
			}
			else
			{
				hashtable.Add("ShowHeader", false);
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Show_Report_Address").ToString()))
			{
				hashtable.Add("ShowAddress", true);
			}
			else
			{
				hashtable.Add("ShowAddress", false);
			}
			if (mobjControlList["btnPrint"] == null)
			{
				hashtable.Add("PrintRights", "False");
			}
			else
			{
				hashtable.Add("PrintRights", "True");
			}
			if (mobjControlList["btnExport"] == null)
			{
				hashtable.Add("ExportRights", "False");
			}
			else
			{
				hashtable.Add("ExportRights", "True");
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void FillAllLists()
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetMemberShipGroupList.ToString()], "");
			DataTable dataTable4 = filterDataFromDataTable.Table.Copy();
			dataTable4.Rows.RemoveAt(0);
			lstGroups.ListItem.ValueMember = "Member Ship Group ID";
			lstGroups.ListItem.DisplayMember = "Member Ship Group Name";
			lstGroups.ListItem.DataSource = dataTable4;
			string strSql = "SELECT tblDefcities.field_name, tblDefcities.city_id FROM tblDefcities ORDER BY tblDefcities.sort_order, tblDefcities.field_code";
			dataTable2 = new DALReports().GetDataTable(strSql);
			lstCity.ListItem.ValueMember = dataTable2.Columns[1].ColumnName.ToString();
			lstCity.ListItem.DisplayMember = dataTable2.Columns[0].ColumnName.ToString();
			lstCity.ListItem.DataSource = dataTable2;
			strSql = "SELECT tblDefmembertypes.field_name as discount_percentage, tblDefmembertypes.member_type_id FROM tblDefmembertypes ORDER BY discount_percentage";
			dataTable3 = new DALReports().GetDataTable(strSql);
			lstPercent.ListItem.ValueMember = dataTable3.Columns[1].ColumnName.ToString();
			lstPercent.ListItem.DisplayMember = dataTable3.Columns[0].ColumnName.ToString();
			lstPercent.ListItem.DataSource = dataTable3;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstCity_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			uiListControl uiListControl2 = (uiListControl)sender;
			string name = uiListControl2.Name;
			if (Operators.CompareString(name, lstCity.Name, TextCompare: false) == 0)
			{
				if (uiListControl2.ListItem.SelectedItems.Count > 0)
				{
					string strSql = "SELECT tblDefCityAreas.field_name, tblDefCityAreas.City_Area_ID  FROM tblDefCityAreas INNER JOIN tblDefCities ON tblDefCityAreas.City_ID = tblDefCities.city_id Where (tblDefCityAreas.City_ID in (" + lstCity.SelectedIDs + "))";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstArea.ListItem.DataSource = null;
					lstArea.ListItem.ValueMember = dataTable.Columns[1].ColumnName.ToString();
					lstArea.ListItem.DisplayMember = dataTable.Columns[0].ColumnName.ToString();
					lstArea.ListItem.DataSource = dataTable;
				}
				else
				{
					lstArea.ListItem.DataSource = null;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				insertdata();
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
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

	private void rptReceivableandPayable_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void insertdata()
	{
		try
		{
			DALReports dALReports = new DALReports();
			string strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[tbReceivableandPayable]') and OBJECTPROPERTY(id, N'IsUserTable') = 1 ";
			DataTable dataTable = dALReports.GetDataTable(strSql);
			if (dataTable.Rows.Count < 1)
			{
				strSql = " CREATE TABLE [dbo].[tbReceivableandPayable] (";
				strSql += "   [Insert_Type] [nvarchar] (50) NULL , ";
				strSql += "   [Total_Sale] [nvarchar] (50)  NULL , ";
				strSql += "   [Total_Receipt] [money] NULL ,";
				strSql += "   [Total_Payment] [money] NULL ,";
				strSql += "   [Show_Balance] [money] NULL ,";
				strSql += "   [Show_id] [nvarchar] (50)  NULL , ";
				strSql += "   [Show_Closing_bal] [money] NULL ,";
				strSql += "   [Show_Name] [nvarchar] (250)  NULL , ";
				strSql += "   [City] [nvarchar] (500)  NULL , ";
				strSql += "   [Area] [nvarchar] (500)  NULL, ";
				strSql += "   [PhoneNo] [nvarchar] (50)  NULL ";
				strSql += " )  ON [PRIMARY]";
				dALReports.ExecuteQuery(strSql);
			}
			else
			{
				strSql = "";
				strSql += " IF Not EXISTS (SELECT * FROM SYS.COLUMNS WHERE name = 'PhoneNo' AND object_id = object_id('tbReceivableandPayable'))  Begin  ALTER TABLE tbReceivableandPayable  Add PhoneNo [nvarchar] (50)  NULL  End\t";
				dALReports.ExecuteQuery(strSql);
				strSql = "";
				strSql = " DELETE FROM tbReceivableandPayable ";
				dALReports.ExecuteQuery(strSql);
			}
			if (Operators.CompareString(ComboBoxForViewReport.Text, "Both", TextCompare: false) == 0)
			{
				GetLastClosing();
				getVendorLastClosing();
			}
			else if (Operators.CompareString(ComboBoxForViewReport.Text, "Receivable only", TextCompare: false) == 0)
			{
				GetLastClosing();
			}
			else if (Operators.CompareString(ComboBoxForViewReport.Text, "Payable only", TextCompare: false) == 0)
			{
				getVendorLastClosing();
			}
			if ((Operators.CompareString(ComboBoxForViewReport.Text, "Receivable only", TextCompare: false) == 0) | (Operators.CompareString(ComboBoxForViewReport.Text, "Both", TextCompare: false) == 0))
			{
				strSql = "SELECT     ISNULL(SUM(Show_Balance),0) AS Receivable ";
				strSql += "  From tbReceivableandPayable ";
				strSql += "  WHERE     (Insert_Type = 'Customer')";
				using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null);
				if (sqlDataReader.HasRows)
				{
					while (sqlDataReader.Read())
					{
						strReceivable = Convert.ToInt64(RuntimeHelpers.GetObjectValue(sqlDataReader["Receivable"]));
					}
				}
			}
			if (!((Operators.CompareString(ComboBoxForViewReport.Text, "Payable only", TextCompare: false) == 0) | (Operators.CompareString(ComboBoxForViewReport.Text, "Both", TextCompare: false) == 0)))
			{
				return;
			}
			strSql = "SELECT     ISNULL(SUM(Show_Balance),0) AS Payable ";
			strSql += " From tbReceivableandPayable ";
			strSql += " WHERE     (Insert_Type = 'Vendor')";
			using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSql, null);
			if (sqlDataReader2.HasRows)
			{
				while (sqlDataReader2.Read())
				{
					strPayable = Convert.ToInt64(RuntimeHelpers.GetObjectValue(sqlDataReader2["Payable"]));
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

	private void GetLastClosing()
	{
		try
		{
			DALReports dALReports = new DALReports();
			string text = " SELECT     closing_date, closing_balance, member_id";
			text += " FROM         tblMemberClosing CL";
			text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " WHERE   Shop_id = ", ddlShop.SelectedValue), " and     (closing_date ="));
			text += "    (SELECT     MAX(closing_date)";
			text += "    From tblmemberclosing";
			text = (chkToDate.Checked ? Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "    WHERE    Shop_id = ", ddlShop.SelectedValue), " and     CL.member_id = member_id and closing_date <= '"), dtpToDate.Value.ToString("yyyy-MM-dd")), " 23:59:59 '))  ")) : Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "    WHERE    Shop_id = ", ddlShop.SelectedValue), " and  CL.member_id = member_id ))  ")));
			text += " ORDER BY member_id";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (!sqlDataReader.HasRows)
			{
				return;
			}
			while (sqlDataReader.Read())
			{
				text = "SELECT  IsNull(closing_date,Getdate()) AS last_closing_date, ISNULL(closing_balance,0) as closing_balance, tblMemberInfo.member_name,tblMemberInfo.phone_Mobile ";
				text += "   ,tblDefCities.field_name AS City";
				text += ",tblDefCityAreas.field_name AS Area";
				text += "  ,tblGroups.groupName AS [Group]";
				text += ",tblDefMemberTypes.field_name as [Member_Type]";
				text += "   From tblMemberClosing INNER JOIN";
				text += "     tblMemberInfo ON tblMemberClosing.member_id = tblMemberInfo.member_id  AND tblMemberInfo.shop_id = tblMemberClosing.shop_id     ";
				text += "   left join  tblDefCities ON tblMemberInfo.city_ID = tblDefCities.city_id";
				text += " left join tblDefCityAreas ON tblMemberInfo.City_Area_ID = tblDefCityAreas.City_Area_ID AND tblDefCities.city_id = tblDefcityareas.city_id ";
				text += " left JOIN (Select ENGL_US As groupName,CboID As group_id from cboTableCollection where cboTableName = 'tblDefMamberShipGroups') tblGroups   ON tblMemberInfo.group_id = tblGroups.group_id";
				text += " left JOIN  tblDefMemberTypes ON tblMemberInfo.member_type_id = tblDefMemberTypes.member_type_id";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " WHERE (tblMemberInfo.shop_id = ", ddlShop.SelectedValue), ") AND (member_closing_id = (SELECT MAX(member_closing_id) AS last_closing_id From tblMemberClosing WHERE  (shop_id = "), ddlShop.SelectedValue), ") AND (member_id = '"), sqlDataReader["member_id"]), "')))   "));
				if (lstCity.ListItem.SelectedItems.Count > 0)
				{
					text = text + "    and tblDefCities.city_id in (" + lstCity.SelectedIDs + ")";
				}
				if (lstArea.ListItem.SelectedItems.Count > 0)
				{
					text = text + " and tblDefCityAreas.City_Area_ID in (" + lstArea.SelectedIDs + ")";
				}
				if (lstGroups.ListItem.SelectedItems.Count > 0)
				{
					text = text + " and  tblGroups.group_id in (" + lstGroups.SelectedIDs + ")";
				}
				if (lstPercent.ListItem.SelectedItems.Count > 0)
				{
					text = text + "and  tblDefMemberTypes.member_type_id in (" + lstPercent.SelectedIDs + ")";
				}
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (!sqlDataReader2.HasRows)
				{
					continue;
				}
				sqlDataReader2.Read();
				DateTime dateTime = Conversions.ToDate(sqlDataReader2["last_closing_date"]);
				double num = Conversions.ToDouble(sqlDataReader2["closing_balance"]);
				string text2 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader2["City"])) ? "" : Conversions.ToString(sqlDataReader2["City"]));
				string text3 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(sqlDataReader2["Area"])) ? "" : Conversions.ToString(sqlDataReader2["Area"]));
				DateTime dateTime2 = ((!chkToDate.Checked) ? Conversions.ToDate(Strings.Format(CBOCollectionDAL.GetServerDateTime().Date, "dd/MMM/yyyy")) : Conversions.ToDate(Strings.Format(dtpToDate.Value.Date, "dd/MMM/yyyy")));
				text = " SELECT ISNull(SUM(creditAmount),0) AS totalSales, ";
				text += " Isnull((SELECT     SUM(amount) AS total_receipts ";
				text += " From  tblMemberReceipts ";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(text + " WHERE (transaction_type = '", "CustReceipt"), "') AND (member_id = "), sqlDataReader["member_id"]), ") AND (MemberShop_id = "), ddlShop.SelectedValue), ")AND transaction_date BETWEEN '"), Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd")), " 00:00:00' AND   '"), Strings.Format(dateTime2, "yyyy-MM-dd")), " 23:59:59'),0) AS total_receipts,"));
				text += " Isnull((SELECT     SUM(amount) AS total_payments ";
				text += " From tblMemberReceipts ";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(text + " WHERE  (transaction_type = '", "CustPayment"), "') AND (member_id =  "), sqlDataReader["member_id"]), ") AND (MemberShop_id = "), ddlShop.SelectedValue), ") AND  transaction_date BETWEEN '"), Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd")), " 00:00:00 '  AND '"), Strings.Format(dateTime2, "yyyy-MM-dd")), " 23:59:59'),0) AS total_payments"));
				text += " From tblSales ";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(text + " WHERE     tblSales.sale_date BETWEEN '", Strings.Format(dateTime.AddDays(1.0), "yyyy-MM-dd")), " 00:00:00' AND  '"), Strings.Format(dateTime2, "yyyy-MM-dd")), " 23:59:59' AND (member_id = "), sqlDataReader["member_id"]), ") AND (isCreditSale = 1) AND (membershopid = "), ddlShop.SelectedValue), ")"));
				using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (sqlDataReader3.HasRows)
				{
					sqlDataReader3.Read();
					double num2 = Conversions.ToDouble(sqlDataReader3["totalSales"]);
					double num3 = Conversions.ToDouble(sqlDataReader3["total_receipts"]);
					double num4 = Conversions.ToDouble(sqlDataReader3["total_payments"]);
					text = "  INSERT INTO tbReceivableandPayable";
					text += "    (Insert_Type, Show_Balance, Show_Name,City,Area,PhoneNo)";
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + "    VALUES     ('Customer',", Conversions.ToString(Math.Round(Conversion.Val(num + num2 + num4 - num3), global::Utility.Utility.gintAmountRound))), ",'"), Strings.Replace(Conversions.ToString(sqlDataReader2["member_name"]), "'", "")), "','"), text2.ToString().Replace("'", "''")), "','"), text3.ToString().Replace("'", "''")), "' ,'"), sqlDataReader2["phone_Mobile"]), "')"));
					dALReports.ExecuteQuery(text);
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

	private void getVendorLastClosing()
	{
		try
		{
			DALReports dALReports = new DALReports();
			string text = "     SELECT     CL.closing_date, CL.closing_balance, CL.supplier_id, tblDefSuppliers.field_name";
			text += " FROM         tblSupplierClosingBalance CL INNER JOIN";
			text += "                    tblDefSuppliers ON CL.supplier_id = tblDefSuppliers.supplier_id";
			text += " WHERE     (CL.closing_date =";
			text += "                         (SELECT     MAX(closing_date)";
			text += "                          From tblSupplierClosingBalance";
			text = (chkToDate.Checked ? (text + "                          WHERE      CL.Supplier_id = Supplier_id and CL.closing_date  <= '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59' ))") : (text + "                          WHERE      CL.Supplier_id = Supplier_id ))"));
			text += " ORDER BY CL.supplier_id";
			using SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
			if (!sqlDataReader.HasRows)
			{
				return;
			}
			while (sqlDataReader.Read())
			{
				text = "SELECT  IsNull(closing_date,getdate()) as last_closing_date,ISNull(closing_balance,0) as closing_balance From tblSupplierClosingBalance";
				text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " WHERE (closing_id = (SELECT     MAX(closing_id) AS last_closing_id From tblSupplierClosingBalance WHERE (supplier_id = '", sqlDataReader["Supplier_id"]), "')))"));
				int num = Conversions.ToInteger(sqlDataReader["Supplier_id"]);
				using SqlDataReader sqlDataReader2 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (!sqlDataReader2.HasRows)
				{
					continue;
				}
				sqlDataReader2.Read();
				DateTime dateTime = Conversions.ToDate(sqlDataReader2["last_closing_date"]);
				double num2 = Conversions.ToDouble(sqlDataReader2["closing_balance"]);
				DateTime dateTime2 = ((!chkToDate.Checked) ? CBOCollectionDAL.GetServerDateTime().Date : dtpToDate.Value.Date);
				dateTime = dateTime.AddDays(1.0);
				text = "SELECT Isnull(SUM(amount),0) AS payment_amount, ISNULL((SELECT SUM(amount) AS return_amount From tblSupplierAccounts";
				text = text + " WHERE (supplier_id = '" + Conversions.ToString(num) + "') AND (transaction_type = 'Return') AND tranaction_date  between '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 23:59:59'),0) AS return_amount,";
				text = text + " ISNull((SELECT SUM(amount) AS return_amount From tblSupplierAccounts WHERE (supplier_id = '" + Conversions.ToString(num) + "') AND (transaction_type = 'Receipts') AND tranaction_date  between '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 23:59:59'),0) AS receipts_amount,";
				text += " (SELECT SUM(purchase_amount) AS purchase_amount";
				text += " FROM  (SELECT isnull(SUM(tblSupplierAccounts.amount), 0) AS purchase_amount";
				text += " FROM  tblSupplierAccounts INNER JOIN";
				text += " tblSupplierInvoice ON tblSupplierAccounts.transaction_id = tblSupplierInvoice.invoice_id AND";
				text += " tblSupplierAccounts.shop_id = tblSupplierInvoice.shop_id";
				text = text + " WHERE (tblSupplierAccounts.transaction_type = 'Purchase') AND (tblSupplierInvoice.supplier_id = '" + Conversions.ToString(num) + "')  AND (payment_mode = 'Credit') AND";
				text = text + " (tblSupplierAccounts.tranaction_date  BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 23:59:59')";
				text += " Union";
				text += " SELECT  SUM(invoice_amount+ isnull(adjustment_amount , 0) + isnull(LoadingExp,0) + isnull(FreightExp,0) + isnull(OtherExp,0) + IsNull(sales_tax,0))";
				text += " From tblSupplierInvoice";
				text = text + " WHERE (Invoice_No <> 'ClosingInv') AND (supplier_id = '" + Conversions.ToString(num) + "') AND invoice_date  BETWEEN '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 23:59:59' AND (payment_mode = 'Credit')) DERIVEDTBL) AS purchase_amount";
				text += " From tblSupplierAccounts";
				text = text + " WHERE (supplier_id = '" + Conversions.ToString(num) + "') AND (transaction_type = 'Payment') AND tranaction_date between '" + Strings.Format(dateTime, "yyyy-MM-dd") + " 00:00:00' and '" + Strings.Format(dateTime2, "yyyy-MM-dd") + " 23:59:59'";
				using SqlDataReader sqlDataReader3 = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, text, null);
				if (sqlDataReader3.HasRows)
				{
					sqlDataReader3.Read();
					double num3 = Conversions.ToDouble(sqlDataReader3["purchase_amount"]);
					double num4 = Conversions.ToDouble(sqlDataReader3["payment_amount"]);
					double num5 = Conversions.ToDouble(sqlDataReader3["return_amount"]);
					double num6 = Conversions.ToDouble(sqlDataReader3["receipts_amount"]);
					text = "";
					text = "  INSERT INTO tbReceivableandPayable";
					text += " (Insert_Type, Show_Balance, Show_Name)";
					text = text + "  VALUES ('Vendor'," + Conversions.ToString(Conversion.Val(num3) - num4 - (0.0 - num5) + (0.0 - num6) + num2) + ",'" + Strings.Replace(Conversions.ToString(sqlDataReader["field_name"]), "'", "") + "')";
					dALReports.ExecuteQuery(text);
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

	private void rptShopSalePosition_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "A-05 Receivable and Payable Report");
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			ReSetControls();
			lstGroups.uichkNot.Checked = false;
			lstCity.uichkNot.Checked = false;
			lstArea.uichkNot.Checked = false;
			lstPercent.uichkNot.Checked = false;
			FillAllLists();
			lstPercent.uichkNot.Checked = true;
			lstPercent.DeSelect();
			lstGroups.DeSelect();
			lstCity.DeSelect();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rptShopSalePosition_Resize(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void chkToDate_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!chkToDate.Checked)
			{
				GrpDate.Enabled = false;
			}
			else
			{
				GrpDate.Enabled = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
