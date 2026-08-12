using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSTRSeasonEnd : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabBlockProducts")]
	private TabControl _TabBlockProducts;

	[AccessedThroughProperty("TabPgBlockProducts")]
	private TabPage _TabPgBlockProducts;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lstCodes")]
	private uiListControl _lstCodes;

	[AccessedThroughProperty("lstSourceShops")]
	private uiListControl _lstSourceShops;

	[AccessedThroughProperty("lstCombinitions")]
	private uiListControl _lstCombinitions;

	[AccessedThroughProperty("grpProductCode")]
	private GroupBox _grpProductCode;

	[AccessedThroughProperty("UiCtrlProductCode")]
	private uiCtrlProductCode _UiCtrlProductCode;

	[AccessedThroughProperty("lstSizes")]
	private uiListControl _lstSizes;

	[AccessedThroughProperty("cboDestinationShop")]
	private ComboBox _cboDestinationShop;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("btnStep")]
	private Button _btnStep;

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

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboSourceShopInvLevel")]
	private ComboBox _cboSourceShopInvLevel;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnLoader")]
	private Button _btnLoader;

	[AccessedThroughProperty("grdShop")]
	private GridEX _grdShop;

	[AccessedThroughProperty("grdLoader")]
	private GridEX _grdLoader;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private DataTable dtShop;

	private DataTable dtProductHelp;

	private STROneToOne objModel;

	private DataTable dtSourceShop;

	private NameValueCollection mobjControlList;

	internal virtual TabControl TabBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBlockProducts = value;
		}
	}

	internal virtual TabPage TabPgBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBlockProducts = value;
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

	internal virtual uiListControl lstCodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstCodes_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstCodes_Magnifire;
			if (_lstCodes != null)
			{
				_lstCodes.OnRefresh -= obj;
				_lstCodes.Magnifire -= obj2;
			}
			_lstCodes = value;
			if (_lstCodes != null)
			{
				_lstCodes.OnRefresh += obj;
				_lstCodes.Magnifire += obj2;
			}
		}
	}

	internal virtual uiListControl lstSourceShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSourceShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSourceShops = value;
		}
	}

	internal virtual uiListControl lstCombinitions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCombinitions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCombinitions = value;
		}
	}

	internal virtual GroupBox grpProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductCode = value;
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode_GetProduct;
			if (_UiCtrlProductCode != null)
			{
				_UiCtrlProductCode.GetProduct -= obj;
			}
			_UiCtrlProductCode = value;
			if (_UiCtrlProductCode != null)
			{
				_UiCtrlProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual uiListControl lstSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSizes = value;
		}
	}

	internal virtual ComboBox cboDestinationShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboDestinationShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = cboDestinationShop_KeyUp;
			EventHandler value3 = cboDestinationShop_DropDownClosed;
			if (_cboDestinationShop != null)
			{
				_cboDestinationShop.KeyUp -= value2;
				_cboDestinationShop.DropDownClosed -= value3;
			}
			_cboDestinationShop = value;
			if (_cboDestinationShop != null)
			{
				_cboDestinationShop.KeyUp += value2;
				_cboDestinationShop.DropDownClosed += value3;
			}
		}
	}

	internal virtual Label lblPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPayment = value;
		}
	}

	internal virtual Button btnStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStep_Click;
			if (_btnStep != null)
			{
				_btnStep.Click -= value2;
			}
			_btnStep = value;
			if (_btnStep != null)
			{
				_btnStep.Click += value2;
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

	internal virtual uiListControl lstLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned -= obj;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned += obj;
			}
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

	internal virtual ComboBox cboSourceShopInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSourceShopInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSourceShopInvLevel = value;
		}
	}

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual Button btnLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoader_Click;
			if (_btnLoader != null)
			{
				_btnLoader.Click -= value2;
			}
			_btnLoader = value;
			if (_btnLoader != null)
			{
				_btnLoader.Click += value2;
			}
		}
	}

	internal virtual GridEX grdShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShop = value;
		}
	}

	internal virtual GridEX grdLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdLoader = value;
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	public frmSTRSeasonEnd()
	{
		base.Activated += frmSTRSeasonEnd_Activated;
		base.FormClosing += frmSTRSeasonEnd_FormClosing;
		base.KeyDown += frmSTRSeasonEnd_KeyDown;
		base.Load += frmSTRSeasonEnd_Load;
		base.Resize += frmSTRSeasonEnd_Resize;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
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
		this.TabBlockProducts = new System.Windows.Forms.TabControl();
		this.TabPgBlockProducts = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdLoader = new Janus.Windows.GridEX.GridEX();
		this.grdShop = new Janus.Windows.GridEX.GridEX();
		this.btnHelp = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.btnLoader = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboSourceShopInvLevel = new System.Windows.Forms.ComboBox();
		this.UiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.lstLineItems = new Candela.uiListControl();
		this.btnStep = new System.Windows.Forms.Button();
		this.cboDestinationShop = new System.Windows.Forms.ComboBox();
		this.lblPayment = new System.Windows.Forms.Label();
		this.lstCodes = new Candela.uiListControl();
		this.lstSourceShops = new Candela.uiListControl();
		this.lstCombinitions = new Candela.uiListControl();
		this.grpProductCode = new System.Windows.Forms.GroupBox();
		this.lstSizes = new Candela.uiListControl();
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabBlockProducts.SuspendLayout();
		this.TabPgBlockProducts.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLoader).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdShop).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabBlockProducts.Controls.Add(this.TabPgBlockProducts);
		System.Windows.Forms.TabControl tabBlockProducts = this.TabBlockProducts;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabBlockProducts.Location = location;
		System.Windows.Forms.TabControl tabBlockProducts2 = this.TabBlockProducts;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabBlockProducts2.Margin = margin;
		this.TabBlockProducts.Name = "TabBlockProducts";
		System.Windows.Forms.TabControl tabBlockProducts3 = this.TabBlockProducts;
		location = new System.Drawing.Point(0, 0);
		tabBlockProducts3.Padding = location;
		this.TabBlockProducts.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBlockProducts4 = this.TabBlockProducts;
		System.Drawing.Size size = new System.Drawing.Size(1028, 553);
		tabBlockProducts4.Size = size;
		this.TabBlockProducts.TabIndex = 1;
		this.TabPgBlockProducts.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgBlockProducts = this.TabPgBlockProducts;
		location = new System.Drawing.Point(4, 22);
		tabPgBlockProducts.Location = location;
		this.TabPgBlockProducts.Name = "TabPgBlockProducts";
		System.Windows.Forms.TabPage tabPgBlockProducts2 = this.TabPgBlockProducts;
		margin = new System.Windows.Forms.Padding(3);
		tabPgBlockProducts2.Padding = margin;
		System.Windows.Forms.TabPage tabPgBlockProducts3 = this.TabPgBlockProducts;
		size = new System.Drawing.Size(1020, 527);
		tabPgBlockProducts3.Size = size;
		this.TabPgBlockProducts.TabIndex = 0;
		this.TabPgBlockProducts.Text = "Season End Stock Out";
		this.TabPgBlockProducts.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(997, 519);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdLoader);
		this.Panel2.Controls.Add(this.grdShop);
		this.Panel2.Controls.Add(this.btnHelp);
		this.Panel2.Controls.Add(this.Button1);
		this.Panel2.Controls.Add(this.btnLoader);
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.cboSourceShopInvLevel);
		this.Panel2.Controls.Add(this.UiCtrlProductCode);
		this.Panel2.Controls.Add(this.lstLineItems);
		this.Panel2.Controls.Add(this.btnStep);
		this.Panel2.Controls.Add(this.cboDestinationShop);
		this.Panel2.Controls.Add(this.lblPayment);
		this.Panel2.Controls.Add(this.lstCodes);
		this.Panel2.Controls.Add(this.lstSourceShops);
		this.Panel2.Controls.Add(this.lstCombinitions);
		this.Panel2.Controls.Add(this.grpProductCode);
		this.Panel2.Controls.Add(this.lstSizes);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 10);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(985, 507);
		panel2.Size = size;
		this.Panel2.TabIndex = 0;
		this.grdLoader.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdLoader.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdLoader.EmptyRows = true;
		this.grdLoader.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdLoader.GroupByBoxVisible = false;
		this.grdLoader.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdLoader;
		location = new System.Drawing.Point(690, 234);
		gridEX.Location = location;
		this.grdLoader.Name = "grdLoader";
		this.grdLoader.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdLoader;
		size = new System.Drawing.Size(286, 126);
		gridEX2.Size = size;
		this.grdLoader.TabIndex = 54;
		this.grdLoader.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdLoader.Tag = "NotSearchScreen";
		this.grdLoader.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdLoader.Visible = false;
		this.grdShop.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdShop.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShop.EmptyRows = true;
		this.grdShop.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShop.GroupByBoxVisible = false;
		this.grdShop.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdShop;
		location = new System.Drawing.Point(430, 312);
		gridEX3.Location = location;
		this.grdShop.Name = "grdShop";
		this.grdShop.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdShop;
		size = new System.Drawing.Size(535, 144);
		gridEX4.Size = size;
		this.grdShop.TabIndex = 53;
		this.grdShop.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdShop.Tag = "NotSearchScreen";
		this.grdShop.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdShop.Visible = false;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(544, 250);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button2.Size = size;
		this.btnHelp.TabIndex = 52;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button1;
		location = new System.Drawing.Point(577, 250);
		button3.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button4 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button4.Size = size;
		this.Button1.TabIndex = 51;
		this.Button1.Text = "Refresh";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLoader;
		location = new System.Drawing.Point(438, 250);
		button5.Location = location;
		this.btnLoader.Name = "btnLoader";
		System.Windows.Forms.Button button6 = this.btnLoader;
		size = new System.Drawing.Size(111, 23);
		button6.Size = size;
		this.btnLoader.TabIndex = 50;
		this.btnLoader.Tag = "";
		this.btnLoader.Text = "Load File >>>>";
		this.btnLoader.UseVisualStyleBackColor = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(3, 457);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(155, 15);
		label2.Size = size;
		this.Label1.TabIndex = 44;
		this.Label1.Text = "Source Shop Inv. Level";
		this.cboSourceShopInvLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSourceShopInvLevel.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSourceShopInvLevel;
		location = new System.Drawing.Point(3, 475);
		comboBox.Location = location;
		this.cboSourceShopInvLevel.Name = "cboSourceShopInvLevel";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSourceShopInvLevel;
		size = new System.Drawing.Size(182, 21);
		comboBox2.Size = size;
		this.cboSourceShopInvLevel.TabIndex = 6;
		this.cboSourceShopInvLevel.Tag = "IsRequired";
		this.UiCtrlProductCode.AllowHold = false;
		this.UiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode.ApplyLineItemFilter = false;
		this.UiCtrlProductCode.BarcodeType = "";
		this.UiCtrlProductCode.batchNo = "";
		this.UiCtrlProductCode.ClearAfterSelection = true;
		this.UiCtrlProductCode.CombinitionCode = "";
		this.UiCtrlProductCode.CombinitionID = 0;
		this.UiCtrlProductCode.CombinitionName = "";
		this.UiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode.ConFactor = 1.0;
		this.UiCtrlProductCode.CostPrice = 0.0;
		this.UiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode.EditMask = "";
		this.UiCtrlProductCode.EnableMissedSale = false;
		this.UiCtrlProductCode.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode.FilterByLineItemCombo = null;
		this.UiCtrlProductCode.HSCode = "";
		this.UiCtrlProductCode.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode.IsNestedBarcode = false;
		this.UiCtrlProductCode.IsNewRecord = false;
		this.UiCtrlProductCode.IsOneLoadLineItem = false;
		this.UiCtrlProductCode.IsWeightedBarcode = false;
		this.UiCtrlProductCode.KeepFocus = true;
		this.UiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.LastSelectedLineItem = null;
		this.UiCtrlProductCode.LineItemID = 0;
		this.UiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.UiCtrlProductCode;
		location = new System.Drawing.Point(462, 21);
		obj.Location = location;
		this.UiCtrlProductCode.Name = "UiCtrlProductCode";
		this.UiCtrlProductCode.NestedBarcodeID = 0L;
		this.UiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode.NewMode = false;
		this.UiCtrlProductCode.Price = 0.0;
		this.UiCtrlProductCode.ProdControl = null;
		this.UiCtrlProductCode.ProductCode = "";
		this.UiCtrlProductCode.ProductCombinitionID = 0;
		this.UiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.ProductID = 0;
		this.UiCtrlProductCode.ProductItemID = 0;
		this.UiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.Remarks = "";
		this.UiCtrlProductCode.RFIDProduct = false;
		this.UiCtrlProductCode.RFIDScanned = true;
		this.UiCtrlProductCode.RFIDWhere = false;
		this.UiCtrlProductCode.RRP = 0.0;
		this.UiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.UiCtrlProductCode;
		size = new System.Drawing.Size(201, 20);
		obj2.Size = size;
		this.UiCtrlProductCode.SizeCode = "";
		this.UiCtrlProductCode.SizeID = 0;
		this.UiCtrlProductCode.SizeName = "";
		this.UiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode.Stock = 0.0;
		this.UiCtrlProductCode.SupplierID = "";
		this.UiCtrlProductCode.TabIndex = 2;
		this.UiCtrlProductCode.Tag = "";
		this.UiCtrlProductCode.Unit = "";
		this.UiCtrlProductCode.UsingForSessions = false;
		this.UiCtrlProductCode.VAT = 0.0;
		this.UiCtrlProductCode.VatType = "";
		this.UiCtrlProductCode.VatValue = 0.0;
		this.UiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = "lblCodes";
		this.lstLineItems.HeadingText = "Line Item";
		Candela.uiListControl obj3 = this.lstLineItems;
		location = new System.Drawing.Point(3, 8);
		obj3.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.OnlyActiveShops = false;
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = true;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstLineItems;
		size = new System.Drawing.Size(182, 220);
		obj4.Size = size;
		this.lstLineItems.TabIndex = 0;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.btnStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnStep;
		location = new System.Drawing.Point(829, 472);
		button7.Location = location;
		this.btnStep.Name = "btnStep";
		System.Windows.Forms.Button button8 = this.btnStep;
		size = new System.Drawing.Size(110, 23);
		button8.Size = size;
		this.btnStep.TabIndex = 8;
		this.btnStep.Text = "Move to Step 2";
		this.btnStep.UseVisualStyleBackColor = true;
		this.cboDestinationShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboDestinationShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboDestinationShop;
		location = new System.Drawing.Point(6, 252);
		comboBox3.Location = location;
		this.cboDestinationShop.Name = "cboDestinationShop";
		System.Windows.Forms.ComboBox comboBox4 = this.cboDestinationShop;
		size = new System.Drawing.Size(214, 21);
		comboBox4.Size = size;
		this.cboDestinationShop.TabIndex = 5;
		this.cboDestinationShop.Tag = "IsRequired";
		this.lblPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblPayment;
		location = new System.Drawing.Point(4, 234);
		label3.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label4 = this.lblPayment;
		size = new System.Drawing.Size(132, 15);
		label4.Size = size;
		this.lblPayment.TabIndex = 21;
		this.lblPayment.Text = "Destination Shop";
		this.lstCodes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCodes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCodes.BackColor = System.Drawing.Color.Transparent;
		this.lstCodes.disableWhenChecked = false;
		this.lstCodes.HeadingLabelName = "lblCodes";
		this.lstCodes.HeadingText = "Codes";
		Candela.uiListControl obj5 = this.lstCodes;
		location = new System.Drawing.Point(242, 3);
		obj5.Location = location;
		this.lstCodes.Name = "lstCodes";
		this.lstCodes.OnlyActiveShops = false;
		this.lstCodes.ShopOwnerID = null;
		this.lstCodes.ShowAddNewButton = false;
		this.lstCodes.ShowFilterButton = true;
		this.lstCodes.ShowInverse = true;
		this.lstCodes.ShowMagnifierButton = true;
		this.lstCodes.ShowNoCheck = false;
		this.lstCodes.ShowResetAllButton = true;
		this.lstCodes.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstCodes;
		size = new System.Drawing.Size(182, 225);
		obj6.Size = size;
		this.lstCodes.TabIndex = 1;
		this.lstCodes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSourceShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSourceShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSourceShops.BackColor = System.Drawing.Color.Transparent;
		this.lstSourceShops.disableWhenChecked = false;
		this.lstSourceShops.HeadingLabelName = "lblShops";
		this.lstSourceShops.HeadingText = "Source Shops";
		Candela.uiListControl obj7 = this.lstSourceShops;
		location = new System.Drawing.Point(242, 234);
		obj7.Location = location;
		this.lstSourceShops.Name = "lstSourceShops";
		this.lstSourceShops.OnlyActiveShops = true;
		this.lstSourceShops.ShopOwnerID = null;
		this.lstSourceShops.ShowAddNewButton = false;
		this.lstSourceShops.ShowFilterButton = true;
		this.lstSourceShops.ShowInverse = true;
		this.lstSourceShops.ShowMagnifierButton = false;
		this.lstSourceShops.ShowNoCheck = false;
		this.lstSourceShops.ShowResetAllButton = false;
		this.lstSourceShops.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstSourceShops;
		size = new System.Drawing.Size(182, 210);
		obj8.Size = size;
		this.lstSourceShops.TabIndex = 7;
		this.lstSourceShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCombinitions.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombinitions.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombinitions.BackColor = System.Drawing.Color.Transparent;
		this.lstCombinitions.disableWhenChecked = false;
		this.lstCombinitions.HeadingLabelName = "lblCombinations";
		this.lstCombinitions.HeadingText = "Combinations";
		Candela.uiListControl obj9 = this.lstCombinitions;
		location = new System.Drawing.Point(690, 8);
		obj9.Location = location;
		this.lstCombinitions.Name = "lstCombinitions";
		this.lstCombinitions.OnlyActiveShops = false;
		this.lstCombinitions.ShopOwnerID = null;
		this.lstCombinitions.ShowAddNewButton = false;
		this.lstCombinitions.ShowFilterButton = true;
		this.lstCombinitions.ShowInverse = true;
		this.lstCombinitions.ShowMagnifierButton = false;
		this.lstCombinitions.ShowNoCheck = false;
		this.lstCombinitions.ShowResetAllButton = false;
		this.lstCombinitions.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstCombinitions;
		size = new System.Drawing.Size(193, 220);
		obj10.Size = size;
		this.lstCombinitions.TabIndex = 4;
		this.lstCombinitions.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.grpProductCode.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpProductCode;
		location = new System.Drawing.Point(462, 8);
		groupBox3.Location = location;
		this.grpProductCode.Name = "grpProductCode";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProductCode;
		size = new System.Drawing.Size(214, 39);
		groupBox4.Size = size;
		this.grpProductCode.TabIndex = 3;
		this.grpProductCode.TabStop = false;
		this.grpProductCode.Text = "Select Product";
		this.lstSizes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSizes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSizes.BackColor = System.Drawing.Color.Transparent;
		this.lstSizes.disableWhenChecked = false;
		this.lstSizes.HeadingLabelName = "lblSizes";
		this.lstSizes.HeadingText = "Sizes";
		Candela.uiListControl obj11 = this.lstSizes;
		location = new System.Drawing.Point(462, 47);
		obj11.Location = location;
		this.lstSizes.Name = "lstSizes";
		this.lstSizes.OnlyActiveShops = false;
		this.lstSizes.ShopOwnerID = null;
		this.lstSizes.ShowAddNewButton = false;
		this.lstSizes.ShowFilterButton = true;
		this.lstSizes.ShowInverse = true;
		this.lstSizes.ShowMagnifierButton = false;
		this.lstSizes.ShowNoCheck = false;
		this.lstSizes.ShowResetAllButton = false;
		this.lstSizes.ShowSelectall = true;
		Candela.uiListControl obj12 = this.lstSizes;
		size = new System.Drawing.Size(205, 181);
		obj12.Size = size;
		this.lstSizes.TabIndex = 3;
		this.lstSizes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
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
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 3;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 3;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 4;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabBlockProducts);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Name = "frmSTRSeasonEnd";
		this.Text = "Season End Stock Out";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabBlockProducts.ResumeLayout(false);
		this.TabPgBlockProducts.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdLoader).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdShop).EndInit();
		this.Panel1.ResumeLayout(false);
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
			string text = "";
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable.Rows.RemoveAt(0);
			}
			DataView defaultView = dataTable.DefaultView;
			defaultView.Sort = "[Sort Order], Name";
			lstLineItems.ListItem.DisplayMember = dataTable.Columns["Name"].ColumnName;
			lstLineItems.ListItem.ValueMember = dataTable.Columns["Line Item ID"].ColumnName;
			lstLineItems.ListItem.DataSource = defaultView;
			if (lstLineItems.ListItem.Items.Count > 0)
			{
				lstLineItems.ListItem.SelectedIndex = 0;
			}
			else
			{
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgNoLineItemDefined"));
				Close();
			}
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "closing_date is null ");
				cboDestinationShop.DataSource = filterDataFromDataTable;
				cboDestinationShop.DisplayMember = "Shop";
				cboDestinationShop.ValueMember = "Shop ID";
				lstSourceShops.ListItem.DataSource = null;
				lstSourceShops.ListItem.DisplayMember = "Shop";
				lstSourceShops.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "closing_date is null ");
				lstSourceShops.ListItem.DataSource = filterDataFromDataTable2;
				lstSourceShops.ListItem.SelectedIndex = -1;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				cboDestinationShop.DataSource = filterDataFromDataTable3;
				cboDestinationShop.DisplayMember = "Shop";
				cboDestinationShop.ValueMember = "Shop ID";
				lstSourceShops.ListItem.DataSource = null;
				lstSourceShops.ListItem.DisplayMember = "Shop";
				lstSourceShops.ListItem.ValueMember = "Shop ID";
				dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				DataView filterDataFromDataTable4 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "closing_date is null ");
				lstSourceShops.ListItem.DataSource = filterDataFromDataTable4;
				lstSourceShops.ListItem.SelectedIndex = -1;
			}
			cboSourceShopInvLevel.Items.Add("Send All");
			cboSourceShopInvLevel.Items.Add("Keep Min");
			cboSourceShopInvLevel.Items.Add("Keep Opt");
			cboSourceShopInvLevel.Items.Add("Keep Max");
			cboSourceShopInvLevel.SelectedIndex = 0;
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
		objModel = new STROneToOne();
		objModel.FromShopID = Conversions.ToInteger(cboDestinationShop.SelectedValue);
		objModel.Product_Item_ID = UiCtrlProductCode.ProductItemID;
		objModel.Inc_SourceQty = false;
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
		if (cboDestinationShop.SelectedIndex <= 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
			cboDestinationShop.Focus();
			return false;
		}
		if (lstSourceShops.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
			lstSourceShops.Focus();
			return false;
		}
		if (lstCodes.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCodeValidation"));
			lstCodes.Focus();
			return false;
		}
		if (lstSizes.ListItem.SelectedIndex == -1)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductSizeValidation"));
			lstSizes.Focus();
			return false;
		}
		if ((lstCodes.ListItem.SelectedIndex > 0) & (lstCombinitions.ListItem.SelectedIndex == -1))
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgProductCombValidation"));
			lstCombinitions.Focus();
			return false;
		}
		return true;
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
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
		btnCancel.Enabled = false;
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

	private void ShowHideSizeColor()
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
		{
			lstSizes.SelectAll();
			lstCombinitions.SelectAll();
			lstSizes.Visible = false;
			lstCombinitions.Visible = false;
		}
		else
		{
			lstSizes.Visible = true;
			lstCombinitions.Visible = true;
		}
	}

	private DataTable Validate_SelectionCriteria()
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT '' as [Sr No], tblDefProducts.Product_Pic, case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID " : "SELECT '' as [Sr No], tblDefProducts.Product_Pic, tblDefProducts.Product_number PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID ");
		text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id ", " WHERE tblProductItem.Product_ID IN ( "), lstCodes.SelectedIDs), " ) "), " And (tblDefProducts.Status <> 0) And (tblDefProductPrice.end_date Is Null) AND tblProductItem.Size_ID IN ("), lstSizes.SelectedIDs), ") "), " "), Interaction.IIf(Strings.Len(lstCombinitions.SelectedIDs) > 0, " AND tblProductItem.Combinition_ID IN (" + lstCombinitions.SelectedIDs + ")", " And 1=1")), "  "), " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name"));
		DataTable dataTable = new DALReports().GetDataTable(text);
		checked
		{
			if (dataTable.Rows.Count > 0)
			{
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataTable.Rows[num2][0] = num2 + 1;
					num2++;
				}
			}
			return dataTable;
		}
	}

	private DataTable CreateSourceShop()
	{
		DataTable dataTable = new DataTable();
		if (dataTable.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("ShopID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("ShopCode", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("ShopName", typeof(string));
			dataTable.Columns.Add(column3);
		}
		UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		foreach (object selectedItem in lstSourceShops.ListItem.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			DataRow dataRow = dataTable.NewRow();
			DataRowView dataRowView = (DataRowView)objectValue;
			dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
			dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
			dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView[0]);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private DataTable Merge_STRQty()
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		if (!dtProductHelp.Columns.Contains("Source Qty"))
		{
			dataColumn.ColumnName = "Source Qty";
			dtProductHelp.Columns.Add(dataColumn);
		}
		dtSourceShop = CreateSourceShop();
		checked
		{
			int num = dtSourceShop.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(int);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(double);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString()))
				{
					dataColumn3.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString();
					dtProductHelp.Columns.Add(dataColumn3);
				}
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
				{
					dataColumn4.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
					dtProductHelp.Columns.Add(dataColumn4);
				}
				num2++;
			}
			DataColumn dataColumn5 = new DataColumn();
			DataColumn dataColumn6 = new DataColumn();
			dataColumn5.DataType = typeof(double);
			dataColumn6.DataType = typeof(double);
			dataColumn5.ColumnName = "Total Order Qty";
			dataColumn6.ColumnName = "Src.Bal Qty";
			if (!dtProductHelp.Columns.Contains("Total Order Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn5);
			}
			if (!dtProductHelp.Columns.Contains("Src.Bal Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn6);
			}
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dtProductHelp.Rows.Count, "Moving to step 2");
			Application.DoEvents();
			Application.DoEvents();
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			int num5 = dtProductHelp.Rows.Count - 1;
			int num6 = 0;
			double shopInvLevelQty = default(double);
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value = num6;
				Application.DoEvents();
				STROneToOne sTROneToOne = new STROneToOne();
				sTROneToOne.ToShopID = Conversions.ToInteger(cboDestinationShop.SelectedValue);
				sTROneToOne.Product_Item_ID = Conversions.ToInteger(dtProductHelp.Rows[num6]["PrdItemID"]);
				dtProductHelp.Rows[num6]["Source Qty"] = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
				double num8 = Conversions.ToDouble(dtProductHelp.Rows[num6]["Source Qty"]);
				int num9 = dtProductHelp.Columns.Count - 3;
				int num10 = 12;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					DataRow dataRow = dtSourceShop.Rows.Find(dtProductHelp.Columns[num10].Caption);
					if (dataRow != null)
					{
						int toShopID = Conversions.ToInteger(dataRow["ShopID"]);
						sTROneToOne.ToShopID = toShopID;
						if (cboSourceShopInvLevel.SelectedIndex == 1)
						{
							sTROneToOne.InvLevel_ColName = "min_level";
						}
						else if (cboSourceShopInvLevel.SelectedIndex == 2)
						{
							sTROneToOne.InvLevel_ColName = "opt_level";
						}
						else if (cboSourceShopInvLevel.SelectedIndex == 3)
						{
							sTROneToOne.InvLevel_ColName = "max_level";
						}
						if (cboSourceShopInvLevel.SelectedIndex > 0)
						{
							shopInvLevelQty = sTROneToOneDAL.GetShopInvLevelQty(sTROneToOne);
						}
						double num12 = sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne, "D");
						if ((cboSourceShopInvLevel.SelectedIndex >= 1) & (shopInvLevelQty == 0.0))
						{
							dtProductHelp.Rows[num6][num10] = 0;
						}
						else if (num12 >= shopInvLevelQty)
						{
							dtProductHelp.Rows[num6][num10] = num12 - shopInvLevelQty;
						}
						else
						{
							if ((((num12 < 0.0) ? 1u : 0u) | unchecked((uint)((num12 < shopInvLevelQty && cboSourceShopInvLevel.SelectedIndex >= 1) ? 1 : 0))) != 0)
							{
								num12 = 0.0;
							}
							dtProductHelp.Rows[num6][num10] = num12;
						}
						dtProductHelp.Rows[num6][num10 + 1] = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
					}
					num10 += 2;
				}
				num6++;
			}
			frmProgressBar_Dynamic2.Dispose();
			return dtProductHelp;
		}
	}

	private void frmSTRSeasonEnd_Activated(object sender, EventArgs e)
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

	private void frmSTRSeasonEnd_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmSTRSeasonEnd_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "STR Multiple Shops to Single Destination");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRSeasonEnd_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			UiCtrlProductCode.EditMask = ModUtlGlobalFunctions.GetProductCodeMask();
			FillCombos();
			ShowHideSizeColor();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefProducts.status <> 0 and tblDefLineItems.line_item_id in (", Interaction.IIf(Strings.Len(lstLineItems.SelectedIDs) > 0, lstLineItems.SelectedIDs, 0)), "))"), " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name"));
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			lstCodes.ListItem.DisplayMember = "Product_number";
			lstCodes.ListItem.ValueMember = "product_id";
			lstCodes.ListItem.DataSource = dataTable;
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefSizes.field_code + ')   ' + tblDefSizes.field_name AS Sizes, tblDefSizes.size_id FROM         tblDefSizes INNER JOIN                       tblDefLineItems ON tblDefSizes.line_item_id = tblDefLineItems.line_item_id WHERE     (tblDefLineItems.line_item_id IN (", Interaction.IIf(Strings.Len(lstLineItems.SelectedIDs) > 0, lstLineItems.SelectedIDs, 0)), ")) ORDER BY tblDefLineItems.sort_order, tblDefLineItems.field_name, tblDefSizes.sort_order, tblDefSizes.field_name"));
			dataTable = new DALReports().GetDataTable(strSql);
			lstSizes.ListItem.DisplayMember = "Sizes";
			lstSizes.ListItem.ValueMember = "size_id";
			lstSizes.ListItem.DataSource = dataTable;
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select '(' + tblDefLineItems.product_code + ')   ' + '(' + tblDefCombinitions.field_code + ')   ' + tblDefCombinitions.field_name AS field_name, tblDefCombinitions.combinition_id FROM         tblDefCombinitions INNER JOIN tblDefLineItems ON tblDefCombinitions.line_item_id = tblDefLineItems.line_item_id where (tblDefCombinitions.line_item_id in (", Interaction.IIf(Strings.Len(lstLineItems.SelectedIDs) > 0, lstLineItems.SelectedIDs, 0)), ")) ORDER BY tblDefLineItems.sort_order, tblDefCombinitions.sort_order, tblDefCombinitions.field_name"));
			dataTable = new DALReports().GetDataTable(strSql);
			lstCombinitions.ListItem.DataSource = null;
			lstCombinitions.ListItem.DisplayMember = "field_name";
			lstCombinitions.ListItem.ValueMember = "combinition_id";
			lstCombinitions.ListItem.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSTRSeasonEnd_Resize(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		finally
		{
		}
	}

	private void cboDestinationShop_DropDownClosed(object sender, EventArgs e)
	{
		dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
		{
			dtShop.Rows.RemoveAt(0);
		}
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboDestinationShop.SelectedValue), ")")));
		lstSourceShops.ListItem.DataSource = filterDataFromDataTable;
		lstSourceShops.ListItem.DisplayMember = "Shop";
		lstSourceShops.ListItem.ValueMember = "Shop ID";
		lstSourceShops.ListItem.SelectedIndex = -1;
	}

	private void lstCodes_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count > 0)
			{
				frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(lstLineItems.SelectedIDs);
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
				if (frmAttributeSelectionHelp2.ShowDialog() == DialogResult.OK)
				{
					string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id " + frmAttributeSelectionHelp2.WhereClause + " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstCodes.ListItem.DisplayMember = "Product_number";
					lstCodes.ListItem.ValueMember = "product_id";
					lstCodes.ListItem.DataSource = dataTable;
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

	private void lstCodes_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as [Product_number], tblDefProducts.product_id FROM tblDefProducts INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id  WHERE (tblDefProducts.status <> 0 and tblDefLineItems.line_item_id in (" + lstLineItems.SelectedIDs + ")) ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			lstCodes.ListItem.DisplayMember = "Product_number";
			lstCodes.ListItem.ValueMember = "product_id";
			lstCodes.ListItem.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			lstCodes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCodes.ListItem.SelectedValue = sender.ProductID;
			lstCodes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSizes.ListItem.SelectedValue = sender.SizeID;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			lstCombinitions.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCombinitions.ListItem.SelectedValue = sender.CombinitionID;
			lstCombinitions.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnStep_Click(object sender, EventArgs e)
	{
		if (grdShop.RowCount > 0)
		{
			if (!IsValidate())
			{
				return;
			}
			dtProductHelp = (DataTable)grdLoader.DataSource;
			FillModel();
			DataTable dataTable = CreateSourceShop();
			DataTable dataTable2 = Merge_STRQty_FromLoader(dataTable);
			Shop shop = new Shop();
			DataRowView dataRowView = (DataRowView)cboDestinationShop.SelectedItem;
			if (grdLoader.RowCount != grdShop.RowCount)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Complete file is not loaded. Maybe some products are not defined. Please verify your file manually");
			}
			shop.ShopID = Conversions.ToInteger(dataRowView["Shop ID"].ToString());
			shop.ShopName = dataRowView["Shop"].ToString();
			shop.ShopCode = dataRowView["Shop Code"].ToString();
			shop.IncludeSourceQty = false;
			shop.STRMode = "ManyToOne";
			MDIParent1 mdiParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent = (MDIParent1)openForm;
				}
			}
			foreach (Form openForm2 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
				{
					openForm2.BringToFront();
					return;
				}
			}
			frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dtProductHelp, dataTable, shop);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration2, "frmSTRBeforeGeneration");
			frmSTRBeforeGeneration2.ControlBox = true;
			frmSTRBeforeGeneration2.FormBorderStyle = FormBorderStyle.Sizable;
			frmSTRBeforeGeneration2.MaximizeBox = true;
			frmSTRBeforeGeneration2.WindowState = FormWindowState.Maximized;
			frmSTRBeforeGeneration2.MdiParent = mdiParent;
			frmSTRBeforeGeneration2.Load -= frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration2.Show();
			Application.DoEvents();
			frmSTRBeforeGeneration2.Load += frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load(null, null);
		}
		else
		{
			if (!IsValidate())
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				lstSizes.SelectAll();
				lstCombinitions.SelectAll();
			}
			dtProductHelp = Validate_SelectionCriteria();
			if (dtProductHelp.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRRecNotExisitValidation"));
				return;
			}
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			FillModel();
			DataTable dataTable3 = Merge_STRQty();
			Shop shop2 = new Shop();
			DataRowView dataRowView2 = (DataRowView)cboDestinationShop.SelectedItem;
			shop2.ShopID = Conversions.ToInteger(dataRowView2["Shop ID"].ToString());
			shop2.ShopName = dataRowView2["Shop"].ToString();
			shop2.ShopCode = dataRowView2["Shop Code"].ToString();
			shop2.IncludeSourceQty = false;
			shop2.STRMode = "ManyToOne";
			MDIParent1 mdiParent2 = default(MDIParent1);
			foreach (Form openForm3 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm3.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent2 = (MDIParent1)openForm3;
				}
			}
			foreach (Form openForm4 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm4.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
				{
					openForm4.BringToFront();
					return;
				}
			}
			frmSTRBeforeGeneration frmSTRBeforeGeneration3 = new frmSTRBeforeGeneration(dtProductHelp, dtSourceShop, shop2);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration3, "frmSTRBeforeGeneration");
			frmSTRBeforeGeneration3.ControlBox = true;
			frmSTRBeforeGeneration3.FormBorderStyle = FormBorderStyle.Sizable;
			frmSTRBeforeGeneration3.MaximizeBox = true;
			frmSTRBeforeGeneration3.WindowState = FormWindowState.Maximized;
			frmSTRBeforeGeneration3.MdiParent = mdiParent2;
			frmSTRBeforeGeneration3.Load -= frmSTRBeforeGeneration3.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration3.Show();
			Application.DoEvents();
			frmSTRBeforeGeneration3.Load += frmSTRBeforeGeneration3.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration3.frmSTRBeforeGeneration_Load(null, null);
		}
	}

	private void cboDestinationShop_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Down)
		{
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dtShop.Rows.RemoveAt(0);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboDestinationShop.SelectedValue), ")")));
			lstSourceShops.ListItem.DataSource = filterDataFromDataTable;
			lstSourceShops.ListItem.DisplayMember = "Shop";
			lstSourceShops.ListItem.ValueMember = "Shop ID";
			lstSourceShops.ListItem.SelectedIndex = -1;
		}
	}

	private void ResetProductControls(int mode)
	{
		UiCtrlProductCode.Enabled = mode != 0;
		lstLineItems.Enabled = mode != 0;
		lstCodes.Enabled = mode != 0;
		lstSizes.Enabled = mode != 0;
		lstCombinitions.Enabled = mode != 0;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		ResetProductControls(1);
		checked
		{
			int num = lstSourceShops.ListItem.Items.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRowView dataRowView = (DataRowView)lstSourceShops.ListItem.Items[num2];
				lstSourceShops.ListItem.SetSelected(num2, value: false);
				num2++;
			}
			grdShop.DataSource = null;
			grdShop.Visible = false;
		}
	}

	private void btnLoader_Click(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboDestinationShop.SelectedValue, 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage("Please select destination shop first");
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Loading....");
				DataTable dataTable = default(DataTable);
				if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
				{
					dataTable = ((!OpenFileDialog1.FileName.Contains(".txt")) ? proReadExcelFile() : GetTextFileData());
				}
				if (dataTable != null)
				{
					int num = dataTable.Columns.Count - 1;
					int num2 = 1;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[num2].Caption, Strings.Mid(cboDestinationShop.Text, 2, Strings.InStr(cboDestinationShop.Text, "]") - 2), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Destination shop should not included in file");
							return;
						}
						int num5 = lstSourceShops.ListItem.Items.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							DataRowView dataRowView = (DataRowView)lstSourceShops.ListItem.Items[num6];
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[num2].Caption.ToString().Trim().ToUpper(), dataRowView[0].ToString().ToUpper(), TextCompare: false) == 0)
							{
								lstSourceShops.ListItem.SetSelected(num6, value: true);
							}
							num6++;
						}
						num2++;
					}
					int num8 = dataTable.Rows.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						int num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						DataRow dataRow = dataTable.Rows[num9];
						dataRow[0] = dataRow[0].ToString().Replace("\r", "").Replace("\n", "");
						num9++;
					}
					string text = "";
					int num11 = dataTable.Rows.Count - 1;
					int num12 = 0;
					while (true)
					{
						int num13 = num12;
						int num4 = num11;
						if (num13 > num4)
						{
							break;
						}
						string text2 = dataTable.Rows[num12][0].ToString();
						if (!text2.Contains("-"))
						{
							text2 += "-999-999";
						}
						text = text + "'" + Strings.Trim(text2.Replace("\r", "").Replace("\n", "")) + "',";
						num12++;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.ToString(), "", TextCompare: false) != 0)
					{
						text = Strings.Mid(text, 1, Strings.Len(text) - 1);
					}
					dtProductHelp = Validate_SelectionCriteria_Loader(text, dataTable);
					grdLoader.DataSource = dtProductHelp;
					grdLoader.RetrieveStructure();
					ApplyGridSettings_Product();
					grdShop.DataSource = dataTable;
					grdShop.RetrieveStructure();
				}
				grdShop.Visible = true;
				ResetProductControls(0);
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
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private DataTable proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		DataTable result = default(DataTable);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog1.FileName;
				empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				result = dataTable;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			grdLoader.ClearStructure();
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
		return result;
	}

	private DataTable GetTextFileData()
	{
		DataTable result = default(DataTable);
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				result = dataTable;
				return result;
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
			Cursor = Cursors.Arrow;
		}
		return result;
	}

	private DataTable Validate_SelectionCriteria_Loader(string PCode, DataTable dtFile)
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT '' as [Sr No], tblDefProducts.Product_Pic, case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID " : "SELECT '' as [Sr No], tblDefProducts.Product_Pic, tblDefProducts.Product_number PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID ");
		text = text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  WHERE tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  IN ( " + PCode + " )   And (tblDefProducts.Status <> 0) And (tblDefProductPrice.end_date Is Null)   ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name";
		DataTable dataTable = new DALReports().GetDataTable(text);
		checked
		{
			if (dataTable.Rows.Count > 0)
			{
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataTable.Rows[num2][0] = num2 + 1;
					num2++;
				}
			}
			return dataTable;
		}
	}

	private void ApplyGridSettings_Product(string Condition = "")
	{
		grdLoader.RootTable.Columns[0].EditType = EditType.NoEdit;
		grdLoader.RootTable.Columns[1].Visible = false;
		grdLoader.RootTable.Columns[4].Visible = false;
		grdLoader.RootTable.Columns[5].Visible = false;
		grdLoader.RootTable.Columns[6].Visible = false;
		grdLoader.RootTable.Columns[2].Caption = "Code";
		grdLoader.RootTable.Columns[3].Caption = "Name";
	}

	private DataTable Merge_STRQty_FromLoader(DataTable dtSourceShop)
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		if (!dtProductHelp.Columns.Contains("Source Qty"))
		{
			dataColumn.ColumnName = "Source Qty";
			dtProductHelp.Columns.Add(dataColumn);
		}
		dtSourceShop = CreateSourceShop();
		checked
		{
			int num = dtSourceShop.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(int);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(double);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString()))
				{
					dataColumn3.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString();
					dtProductHelp.Columns.Add(dataColumn3);
				}
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
				{
					dataColumn4.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
					dtProductHelp.Columns.Add(dataColumn4);
				}
				num2++;
			}
			DataColumn dataColumn5 = new DataColumn();
			DataColumn dataColumn6 = new DataColumn();
			dataColumn5.DataType = typeof(double);
			dataColumn6.DataType = typeof(double);
			dataColumn5.ColumnName = "Total Order Qty";
			dataColumn6.ColumnName = "Src.Bal Qty";
			if (!dtProductHelp.Columns.Contains("Total Order Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn5);
			}
			if (!dtProductHelp.Columns.Contains("Src.Bal Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn6);
			}
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dtProductHelp.Rows.Count, "Moving to step 2");
			Application.DoEvents();
			Application.DoEvents();
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			int num5 = dtProductHelp.Rows.Count - 1;
			int num6 = 0;
			double shopInvLevelQty = default(double);
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2.PB.Value = num6;
				Application.DoEvents();
				STROneToOne sTROneToOne = new STROneToOne();
				sTROneToOne.ToShopID = Conversions.ToInteger(cboDestinationShop.SelectedValue);
				sTROneToOne.Product_Item_ID = Conversions.ToInteger(dtProductHelp.Rows[num6]["PrdItemID"]);
				dtProductHelp.Rows[num6]["Source Qty"] = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
				double num8 = Conversions.ToDouble(dtProductHelp.Rows[num6]["Source Qty"]);
				DataTable dataTable = (DataTable)grdShop.DataSource;
				UniqueConstraint constraint = new UniqueConstraint("Code", dataTable.Columns[0], isPrimaryKey: true);
				if (dataTable.Constraints.Count == 0)
				{
					dataTable.Constraints.Add(constraint);
				}
				int num9 = dtProductHelp.Columns.Count - 3;
				int num10 = 12;
				while (true)
				{
					int num11 = num10;
					num4 = num9;
					if (num11 > num4)
					{
						break;
					}
					DataRow dataRow = dtSourceShop.Rows.Find(dtProductHelp.Columns[num10].Caption);
					if (dataRow != null)
					{
						int toShopID = Conversions.ToInteger(dataRow["ShopID"]);
						sTROneToOne.ToShopID = toShopID;
						if (cboSourceShopInvLevel.SelectedIndex == 1)
						{
							sTROneToOne.InvLevel_ColName = "min_level";
						}
						else if (cboSourceShopInvLevel.SelectedIndex == 2)
						{
							sTROneToOne.InvLevel_ColName = "opt_level";
						}
						else if (cboSourceShopInvLevel.SelectedIndex == 3)
						{
							sTROneToOne.InvLevel_ColName = "max_level";
						}
						if (cboSourceShopInvLevel.SelectedIndex > 0)
						{
							shopInvLevelQty = sTROneToOneDAL.GetShopInvLevelQty(sTROneToOne);
						}
						double num12 = sTROneToOneDAL.GetShopProductQtyCrnt(sTROneToOne, "D");
						if ((cboSourceShopInvLevel.SelectedIndex >= 1) & (shopInvLevelQty == 0.0))
						{
							dtProductHelp.Rows[num6][num10] = 0;
						}
						else if (num12 >= shopInvLevelQty)
						{
							dtProductHelp.Rows[num6][num10] = num12 - shopInvLevelQty;
						}
						else
						{
							if ((((num12 < 0.0) ? 1u : 0u) | unchecked((uint)((num12 < shopInvLevelQty && cboSourceShopInvLevel.SelectedIndex >= 1) ? 1 : 0))) != 0)
							{
								num12 = 0.0;
							}
							dtProductHelp.Rows[num6][num10] = num12;
						}
						dtProductHelp.Rows[num6][num10 + 1] = sTROneToOneDAL.GetShopProductQtyInProcess(sTROneToOne);
						int num13 = dataTable.Columns.Count - 1;
						int num14 = 1;
						while (true)
						{
							int num15 = num14;
							num4 = num13;
							if (num15 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Columns[num14].Caption.ToString().Trim().ToUpper(), dtProductHelp.Columns[num10].Caption.ToString().Trim().ToUpper(), TextCompare: false) == 0)
							{
								DataRow dataRow2 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num6]["PrdCode"]));
								if (dataRow2 != null)
								{
									dtProductHelp.Rows[num6][num10] = RuntimeHelpers.GetObjectValue(dataRow2[num14]);
								}
							}
							num14++;
						}
					}
					num10 += 2;
				}
				num6++;
			}
			frmProgressBar_Dynamic2.Dispose();
			return dtProductHelp;
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Following is the sequence of columns for loader file: \r\n\r\nProduct Code, Shop Code 1, Shop Code 2, Shop Code N \r\n\r\nP1, 4, 66, 33\r\nP2, 34, 42, 73\r\n \r\nNote: Under shop code columns, enter the quantity which is supposed to be dispatched from mentioned shop(s)");
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 165), 395);
		Help.ShowPopup(button, caption, location);
	}
}
