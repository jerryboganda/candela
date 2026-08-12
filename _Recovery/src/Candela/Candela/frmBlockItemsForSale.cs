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
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBlockItemsForSale : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopName,
		ShopID,
		ProductItemID,
		ProductID,
		LineItem,
		ProductNumber,
		ProductName,
		Size,
		Combinations,
		BlockedTime,
		BlockedProducts
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lblReportName")]
	private Label _lblReportName;

	[AccessedThroughProperty("TabPgBlockedRecords")]
	private TabPage _TabPgBlockedRecords;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("ChkSelectAll")]
	private CheckBox _ChkSelectAll;

	[AccessedThroughProperty("grdBlockedProducts")]
	private GridEX _grdBlockedProducts;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("CtrlReportCriteria")]
	private uiCtrlReportCriteria _CtrlReportCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("Tab")]
	private TabControl _Tab;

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

	[AccessedThroughProperty("chkBlockProducts")]
	private CheckBox _chkBlockProducts;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	private BlockProductsforPODAL objDAL;

	private NameValueCollection mobjControlList;

	private DataTable dtTemp;

	private int dtGridCount;

	private BlockProductsforPO objModel;

	private ListOfProducts objListofProducts;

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

	internal virtual Label lblReportName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReportName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReportName = value;
		}
	}

	internal virtual TabPage TabPgBlockedRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBlockedRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBlockedRecords = value;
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

	internal virtual CheckBox ChkSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ChkSelectAll_CheckedChanged;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged -= value2;
			}
			_ChkSelectAll = value;
			if (_ChkSelectAll != null)
			{
				_ChkSelectAll.CheckedChanged += value2;
			}
		}
	}

	internal virtual GridEX grdBlockedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdBlockedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdBlockedProducts = value;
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

	internal virtual TabPage TabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgRecords = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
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

	internal virtual uiCtrlReportCriteria CtrlReportCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _CtrlReportCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CtrlReportCriteria = value;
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

	internal virtual TabControl Tab
	{
		[DebuggerNonUserCode]
		get
		{
			return _Tab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Tab_SelectedIndexChanged;
			if (_Tab != null)
			{
				_Tab.SelectedIndexChanged -= value2;
			}
			_Tab = value;
			if (_Tab != null)
			{
				_Tab.SelectedIndexChanged += value2;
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
			EventHandler value2 = btnUpdate_Click;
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

	internal virtual CheckBox chkBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkBlockProducts = value;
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

	[DebuggerNonUserCode]
	public frmBlockItemsForSale()
	{
		base.KeyDown += frmBlockItemsForSale_KeyDown;
		base.Load += frmBlockItemsForSale_Load;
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
		this.lblReportName = new System.Windows.Forms.Label();
		this.TabPgBlockedRecords = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ChkSelectAll = new System.Windows.Forms.CheckBox();
		this.grdBlockedProducts = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.chkBlockProducts = new System.Windows.Forms.CheckBox();
		this.CtrlReportCriteria = new Candela.uiCtrlReportCriteria();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.Tab = new System.Windows.Forms.TabControl();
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
		this.Panel2.SuspendLayout();
		this.TabPgBlockedRecords.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdBlockedProducts).BeginInit();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Tab.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.Controls.Add(this.lblReportName);
		System.Windows.Forms.Panel panel = this.Panel2;
		System.Drawing.Point location = new System.Drawing.Point(1, 4);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		System.Drawing.Size size = new System.Drawing.Size(1024, 32);
		panel2.Size = size;
		this.Panel2.TabIndex = 22;
		this.lblReportName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lblReportName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblReportName.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblReportName;
		location = new System.Drawing.Point(3, 4);
		label.Location = location;
		this.lblReportName.Name = "lblReportName";
		System.Windows.Forms.Label label2 = this.lblReportName;
		size = new System.Drawing.Size(501, 24);
		label2.Size = size;
		this.lblReportName.TabIndex = 16;
		this.lblReportName.Text = "Block Products for Sale";
		this.TabPgBlockedRecords.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgBlockedRecords = this.TabPgBlockedRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgBlockedRecords.Location = location;
		this.TabPgBlockedRecords.Name = "TabPgBlockedRecords";
		System.Windows.Forms.TabPage tabPgBlockedRecords2 = this.TabPgBlockedRecords;
		size = new System.Drawing.Size(1020, 492);
		tabPgBlockedRecords2.Size = size;
		this.TabPgBlockedRecords.TabIndex = 2;
		this.TabPgBlockedRecords.Text = "UnBlock Products";
		this.TabPgBlockedRecords.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.ChkSelectAll);
		this.GroupBox2.Controls.Add(this.grdBlockedProducts);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(5, 3);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 489);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 14;
		this.GroupBox2.TabStop = false;
		this.ChkSelectAll.AutoSize = true;
		System.Windows.Forms.CheckBox chkSelectAll = this.ChkSelectAll;
		location = new System.Drawing.Point(935, 17);
		chkSelectAll.Location = location;
		this.ChkSelectAll.Name = "ChkSelectAll";
		System.Windows.Forms.CheckBox chkSelectAll2 = this.ChkSelectAll;
		size = new System.Drawing.Size(70, 17);
		chkSelectAll2.Size = size;
		this.ChkSelectAll.TabIndex = 7;
		this.ChkSelectAll.Text = "Select All";
		this.ChkSelectAll.UseVisualStyleBackColor = true;
		this.grdBlockedProducts.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdBlockedProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdBlockedProducts.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdBlockedProducts.EmptyRows = true;
		this.grdBlockedProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdBlockedProducts.GroupByBoxVisible = false;
		this.grdBlockedProducts.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdBlockedProducts;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdBlockedProducts.Name = "grdBlockedProducts";
		this.grdBlockedProducts.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdBlockedProducts;
		size = new System.Drawing.Size(999, 443);
		gridEX2.Size = size;
		this.grdBlockedProducts.TabIndex = 4;
		this.grdBlockedProducts.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdBlockedProducts.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 9);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdBlockedProducts;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(923, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = padding;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		size = new System.Drawing.Size(1020, 492);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Block Products";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox7;
		location = new System.Drawing.Point(3, 6);
		groupBox3.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox7;
		size = new System.Drawing.Size(1011, 480);
		groupBox4.Size = size;
		this.GroupBox7.TabIndex = 13;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 434);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 10);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		padding = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = padding;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 492);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.Controls.Add(this.chkBlockProducts);
		this.GroupBox1.Controls.Add(this.CtrlReportCriteria);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1007, 486);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(776, 50);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 386);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 23;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.chkBlockProducts.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkBlockProducts;
		location = new System.Drawing.Point(464, 21);
		checkBox.Location = location;
		this.chkBlockProducts.Name = "chkBlockProducts";
		System.Windows.Forms.CheckBox checkBox2 = this.chkBlockProducts;
		size = new System.Drawing.Size(112, 17);
		checkBox2.Size = size;
		this.chkBlockProducts.TabIndex = 22;
		this.chkBlockProducts.Text = "UnBlock Products";
		this.chkBlockProducts.UseVisualStyleBackColor = true;
		this.CtrlReportCriteria.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.CtrlReportCriteria.BackColor = System.Drawing.Color.Transparent;
		this.CtrlReportCriteria.EnableSizeAndColor = true;
		this.CtrlReportCriteria.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria ctrlReportCriteria = this.CtrlReportCriteria;
		location = new System.Drawing.Point(6, 14);
		ctrlReportCriteria.Location = location;
		this.CtrlReportCriteria.Name = "CtrlReportCriteria";
		this.CtrlReportCriteria.SelectedProduct = "";
		Candela.uiCtrlReportCriteria ctrlReportCriteria2 = this.CtrlReportCriteria;
		size = new System.Drawing.Size(762, 422);
		ctrlReportCriteria2.Size = size;
		this.CtrlReportCriteria.TabIndex = 21;
		this.CtrlReportCriteria.WhereString = "";
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnGenerateReport.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(783, 452);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(219, 33);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 13;
		this.btnGenerateReport.Text = "Generate Report >>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.Tab.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Tab.Controls.Add(this.TabPgCriteria);
		this.Tab.Controls.Add(this.TabpgRecords);
		this.Tab.Controls.Add(this.TabPgBlockedRecords);
		System.Windows.Forms.TabControl tab = this.Tab;
		location = new System.Drawing.Point(1, 36);
		tab.Location = location;
		System.Windows.Forms.TabControl tab2 = this.Tab;
		padding = new System.Windows.Forms.Padding(0);
		tab2.Margin = padding;
		this.Tab.Name = "Tab";
		System.Windows.Forms.TabControl tab3 = this.Tab;
		location = new System.Drawing.Point(0, 0);
		tab3.Padding = location;
		this.Tab.SelectedIndex = 0;
		System.Windows.Forms.TabControl tab4 = this.Tab;
		size = new System.Drawing.Size(1028, 518);
		tab4.Size = size;
		this.Tab.TabIndex = 23;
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
		location = new System.Drawing.Point(0, 559);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel4.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 24;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(982, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Tab);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmBlockItemsForSale";
		this.Text = "Block Items For Sale";
		this.Panel2.ResumeLayout(false);
		this.TabPgBlockedRecords.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdBlockedProducts).EndInit();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Tab.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "GetALL", TextCompare: false) == 0)
			{
				grdBlockedProducts.RootTable.Columns[2].Visible = false;
				grdBlockedProducts.RootTable.Columns[3].Visible = false;
				grdBlockedProducts.RootTable.Columns[6].Width = 200;
				grdBlockedProducts.FilterMode = FilterMode.Automatic;
				grdBlockedProducts.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdBlockedProducts.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				grdBlockedProducts.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
				grdBlockedProducts.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				grdBlockedProducts.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
				grdBlockedProducts.RootTable.Columns[10].FilterEditType = FilterEditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdBlockedProducts", grdBlockedProducts);
				grdBlockedProducts.AllowEdit = InheritableBoolean.True;
				grdBlockedProducts.RootTable.Columns[10].EditType = EditType.CheckBox;
				grdBlockedProducts.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[7].EditType = EditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[9].EditType = EditType.NoEdit;
				grdBlockedProducts.RootTable.Columns[10].Caption = "UnBlock Product";
				grdBlockedProducts.RootTable.Columns[1].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[6].Width = 200;
				grdAllRecords.FilterMode = FilterMode.Automatic;
				grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[7].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[8].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[10].FilterEditType = FilterEditType.NoEdit;
				grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
				grdAllRecords.AllowEdit = InheritableBoolean.True;
				grdAllRecords.RootTable.Columns[10].EditType = EditType.CheckBox;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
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
		try
		{
			BlockProductsforPODAL blockProductsforPODAL = new BlockProductsforPODAL();
			DataTable dataTable;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Save", TextCompare: false) == 0)
			{
				grdAllRecords.UpdateData();
				dataTable = (DataTable)grdAllRecords.DataSource;
				dtGridCount = dataTable.Rows.Count;
			}
			else
			{
				dataTable = (DataTable)grdBlockedProducts.DataSource;
			}
			if (dataTable == null)
			{
				return;
			}
			objModel = new BlockProductsforPO();
			BlockProductsforPO blockProductsforPO = objModel;
			if (dataTable == null)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[10].ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					objListofProducts = new ListOfProducts();
					ListOfProducts listOfProducts = objListofProducts;
					listOfProducts.ProductItemID = Conversions.ToInteger(row[2]);
					listOfProducts.BlockedTime = DateTime.Now;
					listOfProducts.BlockedState = row[10].ToString();
					listOfProducts.UserID = ModUtlVariables.gObjUserInfo.UserID;
					listOfProducts = null;
					blockProductsforPO.ListOfProducts.Add(objListofProducts);
				}
			}
			blockProductsforPO = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Save", TextCompare: false) == 0)
			{
				grdAllRecords.UpdateData();
				if (grdAllRecords.RowCount < 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtLeastOneRecord"));
					result = false;
					return result;
				}
				FillModel("Save");
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
			{
				grdBlockedProducts.UpdateData();
				if (grdBlockedProducts.RowCount < 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtLeastOneRecord"));
					result = false;
					return result;
				}
				FillModel("Delete");
			}
			else if (CtrlReportCriteria.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemReqValidation"));
				CtrlReportCriteria.lstLineItems.ListItem.Focus();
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate())
			{
				return;
			}
			GetProductList();
			if (!chkBlockProducts.Checked)
			{
				if (grdAllRecords.RowCount > 0)
				{
					Tab.SelectTab(TabpgRecords);
				}
				if (grdAllRecords.RowCount < 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
			else if (grdBlockedProducts.RowCount > 0)
			{
				Tab.SelectTab(TabPgBlockedRecords);
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				ChkSelectAll.Checked = false;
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

	private void GetProductList()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			ModUtlGlobalFunctions.ShowProgressBar("Getting Product List", this);
			objDAL = new BlockProductsforPODAL();
			string strWhere = ((!CtrlReportCriteria.WhereString.Contains("tblDefProducts.Product_number >=")) ? CtrlReportCriteria.WhereString : (" tblDefProducts.Product_number >= '" + CtrlReportCriteria.txtProductFrom.txtProductCode.Text + "' AND tblDefProducts.Product_number <= '" + CtrlReportCriteria.txtProductTo.txtProductCode.Text + "'  AND tblDefProductPrice.end_date Is Null"));
			if (!chkBlockProducts.Checked)
			{
				DataTable productListForSale = objDAL.GetProductListForSale(strWhere);
				grdAllRecords.DataSource = productListForSale;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				if (grdAllRecords.RowCount > 0)
				{
					Tab.SelectTab(TabpgRecords);
				}
				if (grdAllRecords.RowCount < 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
			else
			{
				DataTable allBlockProductsForSale = objDAL.GetAllBlockProductsForSale(strWhere, lstShopInfo.SelectedIDs);
				grdBlockedProducts.DataSource = null;
				grdBlockedProducts.DataSource = allBlockProductsForSale;
				grdBlockedProducts.RetrieveStructure();
				ApplyGridSettings("GetALL");
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
			Cursor = Cursors.Default;
		}
	}

	private void frmBlockItemsForSale_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.Control & (e.KeyCode == Keys.U)) && btnUpdate.Enabled)
			{
				btnUpdate_Click(null, null);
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

	private void frmBlockItemsForSale_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			CtrlReportCriteria.ConfigureControl();
			CtrlReportCriteria.lstLineItems.ListItem.SelectedIndex = 0;
			lstShopInfo.ConfigureControl();
			GetAllRecords();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			lblReportName.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold, GraphicsUnit.Point);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Tab_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Tab.SelectedTab.Name, TabPgCriteria.Name, TextCompare: false) == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			BlockProductsforPODAL blockProductsforPODAL = new BlockProductsforPODAL();
			Cursor = Cursors.WaitCursor;
			DialogResult dialogResult = DialogResult.Yes;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Tab.SelectedTab.Name, TabpgRecords.Name, TextCompare: false) == 0)
			{
				if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "Save"))
				{
					return;
				}
			}
			else if (!IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "Delete"))
			{
				return;
			}
			if (objModel.ListOfProducts.Count < 1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectAtLeastOneRecord"));
				return;
			}
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			objDAL = new BlockProductsforPODAL();
			ModUtlGlobalFunctions.ShowProgressBar("Updating....", this);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Tab.SelectedTab.Name, TabpgRecords.Name, TextCompare: false) == 0)
			{
				if (objDAL.AddBlockedPrdctsForSale(ref objModel, "Save", lstShopInfo.SelectedIDs))
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					GetProductList();
					if (objModel.IsBlocked)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgIsBlocked"));
					}
				}
			}
			else
			{
				DataTable changes = ((DataTable)grdBlockedProducts.DataSource).GetChanges(DataRowState.Modified);
				if (objDAL.UnBlockPrdctsForSale(changes))
				{
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					GetProductList();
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
			Cursor = Cursors.Default;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ChkSelectAll_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Tab.SelectedTab.Name, TabpgRecords.Name, TextCompare: false) == 0)
			{
				if (ChkSelectAll.Checked)
				{
					GridEXRow[] rows = grdAllRecords.GetRows();
					foreach (GridEXRow gridEXRow in rows)
					{
						gridEXRow.BeginEdit();
						gridEXRow.Cells[10].Value = true;
						gridEXRow.EndEdit();
					}
				}
				else
				{
					GridEXRow[] rows2 = grdAllRecords.GetRows();
					foreach (GridEXRow gridEXRow2 in rows2)
					{
						gridEXRow2.BeginEdit();
						gridEXRow2.Cells[10].Value = false;
						gridEXRow2.EndEdit();
					}
				}
				return;
			}
			if (ChkSelectAll.Checked)
			{
				DataTable dataTable = (DataTable)grdBlockedProducts.DataSource;
				GridEXRow[] rows3 = grdBlockedProducts.GetRows();
				foreach (GridEXRow gridEXRow3 in rows3)
				{
					if (gridEXRow3.RowType != RowType.GroupHeader)
					{
						gridEXRow3.BeginEdit();
						gridEXRow3.Cells[10].Value = true;
						gridEXRow3.EndEdit();
					}
				}
				return;
			}
			GridEXRow[] rows4 = grdBlockedProducts.GetRows();
			foreach (GridEXRow gridEXRow4 in rows4)
			{
				if (gridEXRow4.RowType != RowType.GroupHeader)
				{
					gridEXRow4.BeginEdit();
					gridEXRow4.Cells[10].Value = false;
					gridEXRow4.EndEdit();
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

	private void lstShopInfoForUnblock_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			GetAllRecords();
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
