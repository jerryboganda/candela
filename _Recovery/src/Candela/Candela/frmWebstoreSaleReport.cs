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
public class frmWebstoreSaleReport : Form, IGeneral
{
	private enum EnumWebstoreGrid
	{
		SaleId,
		ShopID,
		ShopName,
		OrderId,
		OrderDate,
		OrderTime,
		City,
		Country,
		State,
		Telephone,
		FirstName,
		LastName,
		CustomerEmail,
		Address,
		Status,
		POS,
		SaleDate,
		SaleTime,
		Day,
		Customer_name,
		Qty,
		Sales,
		Cost,
		GrossMargin,
		Discount,
		CustDiscount,
		MktDiscount,
		AdjDiscount,
		Cash,
		gftCardAmt,
		Card,
		Comments,
		CreditSale,
		GrossSale,
		Tax,
		MOP,
		showTagPrice,
		SecondaryCost,
		AdditionalComments,
		DiscountName,
		ReturnNo,
		ReturnReason,
		ReturnType,
		CourierCompany,
		CourierNumber,
		Weight,
		ActualWeight,
		Locality,
		NetSales
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabWebstoreSale")]
	private TabControl _TabWebstoreSale;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("grpSTRDetails")]
	private GroupBox _grpSTRDetails;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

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

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("CmbStatus")]
	private ComboBox _CmbStatus;

	[AccessedThroughProperty("grpTimeRange")]
	private GroupBox _grpTimeRange;

	[AccessedThroughProperty("chkTimeRange")]
	private CheckBox _chkTimeRange;

	[AccessedThroughProperty("dtpToTime")]
	private DateTimePicker _dtpToTime;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("dtpFromTime")]
	private DateTimePicker _dtpFromTime;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	private NameValueCollection mobjControlList;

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

	internal virtual TabControl TabWebstoreSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWebstoreSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabWebstoreSale = value;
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

	internal virtual GroupBox grpSTRDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSTRDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSTRDetails = value;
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

	internal virtual ComboBox CmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbStatus = value;
		}
	}

	internal virtual GroupBox grpTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTimeRange = value;
		}
	}

	internal virtual CheckBox chkTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkTimeRange = value;
		}
	}

	internal virtual DateTimePicker dtpToTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToTime = value;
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

	internal virtual DateTimePicker dtpFromTime
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromTime = value;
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

	[DebuggerNonUserCode]
	public frmWebstoreSaleReport()
	{
		base.KeyDown += frmWebstoreSaleReport_KeyDown;
		base.Load += frmWebstoreSaleReport_Load;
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabWebstoreSale = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.grpSTRDetails = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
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
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CmbStatus = new System.Windows.Forms.ComboBox();
		this.grpTimeRange = new System.Windows.Forms.GroupBox();
		this.dtpFromTime = new System.Windows.Forms.DateTimePicker();
		this.Label4 = new System.Windows.Forms.Label();
		this.dtpToTime = new System.Windows.Forms.DateTimePicker();
		this.chkTimeRange = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Panel2.SuspendLayout();
		this.TabWebstoreSale.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpTimeRange.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(2, 3);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(745, 35);
		panel2.Size = size;
		this.Panel2.TabIndex = 9;
		this.Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(6, 4);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(466, 26);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "C-68 E-Connect Sales Report";
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(510, 303);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(225, 42);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 33;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabWebstoreSale.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabWebstoreSale.Controls.Add(this.TabPgCriteria);
		this.TabWebstoreSale.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabWebstoreSale = this.TabWebstoreSale;
		location = new System.Drawing.Point(2, 41);
		tabWebstoreSale.Location = location;
		System.Windows.Forms.TabControl tabWebstoreSale2 = this.TabWebstoreSale;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabWebstoreSale2.Margin = margin;
		this.TabWebstoreSale.Name = "TabWebstoreSale";
		System.Windows.Forms.TabControl tabWebstoreSale3 = this.TabWebstoreSale;
		location = new System.Drawing.Point(0, 0);
		tabWebstoreSale3.Padding = location;
		this.TabWebstoreSale.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWebstoreSale4 = this.TabWebstoreSale;
		size = new System.Drawing.Size(746, 380);
		tabWebstoreSale4.Size = size;
		this.TabWebstoreSale.TabIndex = 38;
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(738, 354);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.TabPgResult.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(738, 354);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox10.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox10.Controls.Add(this.grpSTRDetails);
		this.GroupBox10.Controls.Add(this.grdAllRecords);
		this.GroupBox10.Controls.Add(this.UiCtrlGridBar);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox10;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox10;
		size = new System.Drawing.Size(730, 348);
		groupBox2.Size = size;
		this.GroupBox10.TabIndex = 0;
		this.GroupBox10.TabStop = false;
		System.Windows.Forms.GroupBox groupBox3 = this.grpSTRDetails;
		location = new System.Drawing.Point(16, 422);
		groupBox3.Location = location;
		this.grpSTRDetails.Name = "grpSTRDetails";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSTRDetails;
		size = new System.Drawing.Size(554, 57);
		groupBox4.Size = size;
		this.grpSTRDetails.TabIndex = 15;
		this.grpSTRDetails.TabStop = false;
		this.grpSTRDetails.Text = "STR Details";
		this.grpSTRDetails.Visible = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 48);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(715, 294);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.AllowDrop = true;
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 421);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(750, 55);
		panel5.Size = size;
		this.Panel1.TabIndex = 39;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(693, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button4.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button5 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button6 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button6.Location = location;
		System.Windows.Forms.Button button7 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button7.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button10.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button11 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button12.Location = location;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		margin = new System.Windows.Forms.Padding(2);
		button13.Margin = margin;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button15.Location = location;
		System.Windows.Forms.Button button16 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button16.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button17 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button18.Location = location;
		System.Windows.Forms.Button button19 = this.btnNext;
		margin = new System.Windows.Forms.Padding(2);
		button19.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button22.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button23 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button24 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnLast;
		margin = new System.Windows.Forms.Padding(2);
		button25.Margin = margin;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button28.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button29 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button29.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button30 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button30.Location = location;
		System.Windows.Forms.Button button31 = this.btnNew;
		margin = new System.Windows.Forms.Padding(2);
		button31.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.grpTimeRange);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(3, 3);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(486, 348);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 40;
		this.GroupBox3.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 11);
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
		size = new System.Drawing.Size(225, 277);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 39;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.UiCtrlGridBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar obj3 = this.UiCtrlGridBar;
		location = new System.Drawing.Point(6, 14);
		obj3.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj4 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(715, 28);
		obj4.Size = size;
		this.UiCtrlGridBar.TabIndex = 1;
		this.UiCtrlGridBar.TabStop = false;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.CmbStatus);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(294, 19);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(190, 45);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 37;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Status";
		this.CmbStatus.FormattingEnabled = true;
		this.CmbStatus.Items.AddRange(new object[3] { "---Select---", "Processing", "Processed" });
		System.Windows.Forms.ComboBox cmbStatus = this.CmbStatus;
		location = new System.Drawing.Point(38, 16);
		cmbStatus.Location = location;
		this.CmbStatus.Name = "CmbStatus";
		System.Windows.Forms.ComboBox cmbStatus2 = this.CmbStatus;
		size = new System.Drawing.Size(121, 21);
		cmbStatus2.Size = size;
		this.CmbStatus.TabIndex = 36;
		this.grpTimeRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpTimeRange.Controls.Add(this.chkTimeRange);
		this.grpTimeRange.Controls.Add(this.dtpToTime);
		this.grpTimeRange.Controls.Add(this.Label4);
		this.grpTimeRange.Controls.Add(this.dtpFromTime);
		System.Windows.Forms.GroupBox groupBox9 = this.grpTimeRange;
		location = new System.Drawing.Point(6, 80);
		groupBox9.Location = location;
		this.grpTimeRange.Name = "grpTimeRange";
		System.Windows.Forms.GroupBox groupBox10 = this.grpTimeRange;
		size = new System.Drawing.Size(262, 45);
		groupBox10.Size = size;
		this.grpTimeRange.TabIndex = 35;
		this.grpTimeRange.TabStop = false;
		this.grpTimeRange.Text = "Time Range";
		this.dtpFromTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFromTime;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker.Location = location;
		this.dtpFromTime.Name = "dtpFromTime";
		this.dtpFromTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFromTime;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpFromTime.TabIndex = 0;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(100, 16);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label4.TabIndex = 1;
		this.Label4.Text = "_";
		this.dtpToTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToTime;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker3.Location = location;
		this.dtpToTime.Name = "dtpToTime";
		this.dtpToTime.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpToTime;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpToTime.TabIndex = 2;
		System.Windows.Forms.CheckBox checkBox = this.chkTimeRange;
		location = new System.Drawing.Point(73, -2);
		checkBox.Location = location;
		this.chkTimeRange.Name = "chkTimeRange";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTimeRange;
		size = new System.Drawing.Size(19, 18);
		checkBox2.Size = size;
		this.chkTimeRange.TabIndex = 3;
		this.chkTimeRange.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		location = new System.Drawing.Point(6, 19);
		groupBox11.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(262, 45);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 34;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		location = new System.Drawing.Point(3, 17);
		dateTimePicker5.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker6.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(121, 16);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label6.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpToDate;
		location = new System.Drawing.Point(140, 17);
		dateTimePicker7.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpToDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker8.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox2;
		location = new System.Drawing.Point(495, 3);
		groupBox13.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox2;
		size = new System.Drawing.Size(237, 294);
		groupBox14.Size = size;
		this.GroupBox2.TabIndex = 38;
		this.GroupBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(750, 476);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabWebstoreSale);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmWebstoreSaleReport";
		this.Text = "C-68 E-Connect Sales Report";
		this.Panel2.ResumeLayout(false);
		this.TabWebstoreSale.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox10.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpTimeRange.ResumeLayout(false);
		this.grpTimeRange.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Caption = "Receipt No";
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[2].Caption = "Shop Name";
				grdAllRecords.RootTable.Columns[3].Caption = "Order Id";
				grdAllRecords.RootTable.Columns[3].FormatString = "";
				grdAllRecords.RootTable.Columns[9].FormatString = "";
				grdAllRecords.RootTable.Columns[4].Caption = "Order Date";
				grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
				grdAllRecords.RootTable.Columns[17].FormatString = "hh:mm:ss tt";
				grdAllRecords.RootTable.Columns[21].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[21].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[22].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[23].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[23].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[24].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[24].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[24].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[25].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[25].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[26].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[26].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[27].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[27].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[27].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[27].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[28].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[28].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Activate_Gift_Card").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[29].Visible = true;
					grdAllRecords.RootTable.Columns[29].TextAlignment = TextAlignment.Far;
					grdAllRecords.RootTable.Columns[29].AggregateFunction = AggregateFunction.Sum;
					grdAllRecords.RootTable.Columns[29].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
					grdAllRecords.RootTable.Columns[29].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				}
				else
				{
					grdAllRecords.RootTable.Columns[29].Visible = false;
				}
				grdAllRecords.RootTable.Columns[39].Visible = false;
				grdAllRecords.RootTable.Columns[30].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[30].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[20].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[32].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[32].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[32].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[33].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[33].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[33].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[34].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[34].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[34].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[37].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[37].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[37].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[40].Caption = "Return No.";
				grdAllRecords.RootTable.Columns[40].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[48].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[48].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[48].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[48].AggregateFunction = AggregateFunction.Sum;
				int num = grdAllRecords.RootTable.Columns[34].Position - 1;
				grdAllRecords.RootTable.Columns[48].Position = num;
				grdAllRecords.RootTable.Columns[33].Position = num + 2;
				grdAllRecords.RootTable.Columns[30].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[28].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[27].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[33].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[23].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[37].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[48].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[24].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[32].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[34].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[30].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[28].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[27].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[22].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[25].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[33].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[23].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[37].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[48].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[16].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[17].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[24].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[21].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[26].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[32].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[40].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[34].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[20].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[48].Caption = "Sales Amount";
				grdAllRecords.RootTable.Columns[33].Caption = "Sales + Tax";
				grdAllRecords.RootTable.Columns[27].Caption = "Shipping Cost";
				grdAllRecords.RootTable.Columns[44].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[45].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[46].HeaderAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[44].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[45].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[46].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[41].Caption = "Return Reason";
				grdAllRecords.RootTable.Columns[42].Caption = "Return Type";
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
				UiCtrlGridBar.btnExport.Enabled = false;
				UiCtrlGridBar.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar.btnPrint.Enabled = false;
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
			if (!IsValidate())
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (CmbStatus.SelectedIndex == 1)
			{
				stringBuilder.AppendLine(" Select  dISTINCT 0 as SaleId,ShopId,shop_name,OrderId,OrderDate,RIGHT(Convert(VARCHAR(20), OrderDate,0) ,8) OrderTime,tblWebstoreSale.City,tblWebstoreSale.Country,tblWebstoreSale.State,Telephone,FirstName,LastName,CustomerEmail,tblWebstoreSale.Address,  ");
				stringBuilder.AppendLine(" tblWebstoreSale.Status, 0 as POS,'' as [Date], '' as [Time],'' as Day,'' as [Customer Name],Sum(Qty) as Qty,0 as Sales,0 as Cost,0 as [Gross Margin],0 as Discount,0 as [Cust. Discount],0 as [Mkt Discount], 0 as [Adj Discount],0 as [Cash Amt],0 as 'Gift_Card_Amt',0 as [Credit Card Amt], 0 as Comments,0 as [Credit Sale], 0 as [Gross Sale],0 as Tax, 0 as MOP,0 as ShowTagPrice, 0 as [Secondary Cost],tblWebstoreSale.comments as Additional_Comments, 0 as DiscountName, 0 as [ReturnNo]");
				stringBuilder.AppendLine(",ReturnReason,ReturnType,CourierCompany,CourierNumber,cast(cast(isnull(Weight,0) as numeric(18,2)) as nvarchar) as Weight,ActualWeight,Locality");
				stringBuilder.AppendLine("  from tblWebstoreSale inner join tblDefShops ON tblDefShops.shop_id=tblWebstoreSale.ShopId inner join tblDefProductPrice ON tblWebstoreSale.Product_Item_ID = tblDefProductPrice.product_item_id");
				stringBuilder.AppendLine(" Where  1= 1 ");
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" AND tblDefShops.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
				}
				stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine("GROUP BY SaleId,shop_name,ShopId,OrderId,OrderDate,City,Country,State,Telephone,FirstName,LastName,CustomerEmail,tblWebstoreSale.Address,Status,tblWebstoreSale.comments ");
					stringBuilder.AppendLine(",ReturnReason,ReturnType,CourierCompany,CourierNumber,Weight,ActualWeight,Locality");
					stringBuilder.AppendLine(" Order By OrderId");
				}
				else
				{
					stringBuilder.AppendLine("And OrderDate Between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
					if (chkTimeRange.Checked)
					{
						stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,OrderDate),OrderDate) between '" + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToTime.Value.ToString("HH:mm:ss") + "' ");
					}
					stringBuilder.AppendLine(" And tblWebstoreSale.Status = '" + CmbStatus.Text + "' ");
					stringBuilder.AppendLine("GROUP BY SaleId,shop_name,ShopId,OrderId,OrderDate,City,Country,State,Telephone,FirstName,LastName,CustomerEmail,tblWebstoreSale.Address,Status,tblWebstoreSale.comments ");
					stringBuilder.AppendLine(",ReturnReason,ReturnType,CourierCompany,CourierNumber,Weight,ActualWeight,Locality");
					stringBuilder.AppendLine(" Order By OrderId");
				}
			}
			else
			{
				stringBuilder.AppendLine("  Select Distinct SaleId,ShopId,tbldefShops.shop_name,OrderId,OrderDate,RIGHT(Convert(VARCHAR(20), OrderDate,0) ,8) OrderTime,tblWebstoreSale.City,tblWebstoreSale.Country,tblWebstoreSale.State,Telephone,FirstName,LastName,CustomerEmail,tblWebstoreSale.Address,tblWebstoreSale.Status,  ");
				stringBuilder.AppendLine(" tblsales.pos_code AS POS, convert(datetime ,  left(tblsales.sale_date , 11)) as Date,tblsales.sale_date as Time,datename(dw,tblsales.sale_date) as [Day], tblsales.cust_name as [Customer Name], SUM(ISNULL(tblSalesLineItems.qty, 0))  As Qty,");
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.Unit_price * tblSalesLineItems.qty, 0)),0) AS Sales, ");
				stringBuilder.AppendLine(" SUM(ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblSalesLineItems.avg_Cost,0)) AS [Cost], ");
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
				{
					stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0) = 0 then ");
					stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * ISNULL(tblDefProducts.number_of_pieces,0)) Else ");
					stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * ISNULL(tblDefProducts.number_of_pieces,0)) End AS [Gross Margin], ");
				}
				else
				{
					stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0) = 0 then ");
					stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) Else ");
					stringBuilder.AppendLine(" SUM(tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - (SUM(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) - (SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0)   ");
					stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
					stringBuilder.AppendLine(" + SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)) - SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0))) - SUM(tblSalesLineItems.qty * tblSalesLineItems.avg_Cost) End AS [Gross Margin], ");
				}
				stringBuilder.AppendLine(" isnull(SUM(ISNULL(tblSalesLineItems.product_discount_amount, 0) * ISNULL(tblSalesLineItems.qty, 0)),0) AS Discount, isnull(SUM(case when(ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)),0 )");
				stringBuilder.AppendLine(" AS [Cust. Discount], isnull(SUM(ISNULL(tblSalesLineItems.product_mkt_Discount, 0)),0) AS [Mkt Discount], ");
				stringBuilder.AppendLine("  isnull(SUM(ISNULL(tblSalesLineItems.product_adj_Discount, 0)),0) AS [Adj Discount], isnull(tblSales.Cash_amt,0) AS [Cash Amt],isnull(tblSales.Gift_Card_Amt,0) as 'Gift_Card_Amt', isnull(tblSales.Card_amt,0) AS [Credit Card Amt] , adjustment_comments as Comments");
				stringBuilder.AppendLine(" , isnull(tblsales.CreditAmount,0) as [Credit Sale],  ");
				stringBuilder.AppendLine(" case when isnull(tblSales.showtagprice,0) = 0 then ");
				stringBuilder.AppendLine(" sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)) + (isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end ))) ");
				stringBuilder.AppendLine("else sum((tblSalesLineItems.qty * tblSalesLineItems.Unit_price) - ((ISNULL(tblSalesLineItems.product_discount_amount, 0)  ");
				stringBuilder.AppendLine(" * ISNULL(tblSalesLineItems.qty, 0)) + (case when (ISNULL(tblSalesLineItems.CustomerDiscount, 0)=0) then ISNULL(tblSalesLineItems.mem_discount_amount, 0) else ISNULL(tblSalesLineItems.CustomerDiscount, 0) end * ISNULL(tblSalesLineItems.qty, 0)) ");
				stringBuilder.AppendLine(" + ISNULL(tblSalesLineItems.product_mkt_Discount, 0) - ISNULL(tblSalesLineItems.product_adj_Discount, 0)))  End as [Gross Sale]");
				stringBuilder.AppendLine(",  sum(isnull(tblsaleslineItems.vatchargedperunit,0)  *  (tblSalesLineItems.qty / case isnull(tblSalesLineItems.pro_weight,0) when 0 then 1 else tblSalesLineItems.pro_weight end )) as Tax  ");
				stringBuilder.AppendLine(",(CASE When tblSales.isMixSale = 'True' then 'Cash and CC' WHEN isnull(tblSales.credit_card_id, 0) > 0 THEN 'Credit Card' ");
				stringBuilder.AppendLine("when isnull(tblsales.isCreditSale,0) > 0 then 'Credit Sales' else 'Cash Sales'  END) AS [MOP] ");
				stringBuilder.AppendLine(", isnull(tblSales.ShowTagPrice,0) as ShowTagPrice");
				if ((Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ShowSecondaryCost").ToUpper(), "TRUE", TextCompare: false) == 0) & ModUtlVariables.gObjUserInfo.ShowSecondaryCost)
				{
					stringBuilder.AppendLine(", SUM(ISNULL(tblSalesLineItems.qty,0) * ISNULL(tblDefProducts.number_of_pieces,0)) AS [Secondary Cost] ");
				}
				else
				{
					stringBuilder.AppendLine(", 0 AS [Secondary Cost] ");
				}
				stringBuilder.AppendLine(" ,tblSales.Additional_Comments ");
				stringBuilder.AppendLine(" ,'' AS DiscountName,  ISNULL( tblSales.SaleReturningNo ,'') AS [ReturnNo],tblWebstoreSale.ReturnReason,tblWebstoreSale.ReturnType,tblWebstoreSale.CourierCompany,tblWebstoreSale.CourierNumber,cast(cast(isnull(tblWebstoreSale.Weight,0) as numeric(18,2)) as nvarchar) as Weight,tblWebstoreSale.ActualWeight,tblWebstoreSale.Locality FROM         tblDefProducts INNER JOIN");
				stringBuilder.AppendLine(" tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblSales INNER JOIN");
				stringBuilder.AppendLine(" tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefShops ON tblSales.shop_id = tblDefShops.shop_id INNER JOIN");
				stringBuilder.AppendLine(" tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID ON");
				stringBuilder.AppendLine(" tblDefProducts.product_id = tblProductItem.Product_ID ");
				stringBuilder.AppendLine("LEFT OUTER JOIN tblDefDiscounts on tblSalesLineItems.discount_ID=tblDefDiscounts.discount_ID Inner Join tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
				stringBuilder.AppendLine(" left outer join tblmemberinfo on tblsales.member_id=tblmemberinfo.member_id and tblsales.membershopid=tblmemberinfo.shop_id ");
				stringBuilder.AppendLine(" left outer join (Select  dISTINCT SaleId,ShopId,OrderId,OrderDate,RIGHT(Convert(VARCHAR(20), OrderDate,0) ,8) OrderTime,tblWebstoreSale.City,tblWebstoreSale.Country,ReturnReason,ReturnType,CourierCompany,CourierNumber,Weight,ActualWeight,Locality,tblWebstoreSale.State,Telephone,FirstName,LastName,CustomerEmail,tblWebstoreSale.Address,tblWebstoreSale.Status from tblWebstoreSale) tblWebstoreSale ON tblWebstoreSale.SaleId = tblSales.sale_id  and tblWebstoreSale.ShopId = tblSales.shop_id ");
				stringBuilder.AppendLine(" Where  1= 1 ");
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version").ToString().Trim(), "f"), "1", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine(" AND tblsales.shop_id IN(" + lstShopInfo.SelectedIDs + ")");
				}
				stringBuilder.AppendLine(" AND tblDefProductPrice.End_date Is Null");
				if (stringBuilder.Length == 0)
				{
					stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date, tblsales.sale_id");
					stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name, tblSales.sale_date, tblSales.sale_id, tblsales.Cash_amt,tblSales.Card_amt, tblDefProducts.Product_Pic, tblsales.sale_date , adjustment_comments ");
					stringBuilder.AppendLine(" ,isnull(tblsales.CreditAmount,0), isnull(tblsales.vat,0), tblSales.showtagprice");
					stringBuilder.AppendLine(" ,tblSales.SaleReturningNo");
				}
				else
				{
					stringBuilder.AppendLine("And OrderDate Between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
					if (chkTimeRange.Checked)
					{
						stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,OrderDate),OrderDate) between '" + dtpFromTime.Value.ToString("HH:mm:ss") + "' AND '" + dtpToTime.Value.ToString("HH:mm:ss") + "' ");
					}
					if (CmbStatus.SelectedIndex == 0)
					{
						stringBuilder.AppendLine(" And (tblWebstoreSale.Status =  'Processed'   OR  tblWebstoreSale.Status = 'Processing' )");
					}
					else
					{
						stringBuilder.AppendLine(" And tblWebstoreSale.Status = '" + CmbStatus.Text + "' ");
					}
					stringBuilder.AppendLine("GROUP BY tblDefShops.shop_name,tblSales.sale_date,  tblsales.Cash_amt,tblSales.Card_amt,tblsales.gift_card_amt, tblsales.sale_date  , adjustment_comments ");
					stringBuilder.AppendLine(" ,tblSales.isMixSale,tblSales.credit_card_id,tblSales.isCreditSale,tblSales.Additional_Comments ");
					stringBuilder.AppendLine(" ,tblSales.OfflineTillSaleID ");
					stringBuilder.AppendLine(" ,tblSales.SaleReturningNo");
					stringBuilder.AppendLine(" ,tblsales.POS_CODE");
					stringBuilder.AppendLine(" ,isnull(tblsales.CreditAmount,0),tblsales.cust_name, tblSales.showtagprice");
					stringBuilder.AppendLine(" ,tblsales.shop_id ");
					stringBuilder.AppendLine(" ,tblWebstoreSale.SaleId,tblWebstoreSale.ShopId,tblWebstoreSale.OrderId,tblWebstoreSale.OrderDate,tblWebstoreSale.City,tblWebstoreSale.Country,tblWebstoreSale.ReturnReason,tblWebstoreSale.ReturnType,tblWebstoreSale.CourierCompany,tblWebstoreSale.CourierNumber,tblWebstoreSale.Weight,tblWebstoreSale.ActualWeight,tblWebstoreSale.Locality,tblWebstoreSale.State,tblWebstoreSale.Telephone,tblWebstoreSale.FirstName,tblWebstoreSale.LastName,tblWebstoreSale.CustomerEmail,tblWebstoreSale.Address,tblWebstoreSale.Status ");
					stringBuilder.AppendLine(" Order By tbldefshops.shop_name,tblsales.sale_Date");
				}
			}
			string text = stringBuilder.ToString();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found.");
				return;
			}
			dataTable.Columns.Add(new DataColumn("NetSales", typeof(double)));
			if (CmbStatus.SelectedIndex == 2)
			{
				dataTable.Columns["NetSales"].Expression = "iif(showtagprice= 'True', (isnull([Sales],0) - (isnull([Discount],0) + isnull([Cust. Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)) ) - isnull(Tax,0) ,isnull([Sales],0) - (isnull([Discount],0) + isnull([Cust. Discount],0) + isnull([MKT Discount],0) - isnull([Adj Discount],0)))";
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			TabWebstoreSale.SelectTab(TabPgResult);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				result = false;
				return result;
			}
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				result = false;
				return result;
			}
			if (chkTimeRange.Checked)
			{
				if (DateTime.Compare(dtpFromTime.Value, dtpToTime.Value) > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Please enter a valid 'From Time'.'From Time' must be less than 'To Time'");
					dtpFromTime.Focus();
					result = false;
					return result;
				}
			}
			else if (CmbStatus.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectCriteria"));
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

	private void frmWebstoreSaleReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			lstShopInfo.ConfigureControl();
			dtpFromTime.Value = CBOCollectionDAL.GetServerDateTime().AddHours(-1.0);
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			CmbStatus.SelectedIndex = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmWebstoreSaleReport_KeyDown(object sender, KeyEventArgs e)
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
