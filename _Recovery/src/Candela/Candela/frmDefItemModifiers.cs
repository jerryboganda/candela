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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefItemModifiers : Form, IGeneral
{
	private enum EnumGridKitchen
	{
		KitchenID,
		KitchenCode,
		KitchenName,
		IsActive,
		SortOrder,
		Printer
	}

	private enum EnumGridKitchenItems
	{
		DetailID,
		KitchenID,
		ProductItemID,
		ProductCode,
		ProductName,
		IsActive,
		SortOrder,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TabModifiers")]
	private TabControl _TabModifiers;

	[AccessedThroughProperty("ModifiersTab")]
	private TabPage _ModifiersTab;

	[AccessedThroughProperty("RecordsTab")]
	private TabPage _RecordsTab;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdDetail")]
	private GridEX _grdDetail;

	[AccessedThroughProperty("gridBarDetail")]
	private uiCtrlGridBar _gridBarDetail;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("chlHold")]
	private CheckBox _chlHold;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("gridbarMaster")]
	private uiCtrlGridBar _gridbarMaster;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("cboTouchProducts")]
	private ComboBox _cboTouchProducts;

	[AccessedThroughProperty("lblMenuItem")]
	private Label _lblMenuItem;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("ddlLineItem")]
	private ComboBox _ddlLineItem;

	[AccessedThroughProperty("btnPrintModifiers")]
	private Button _btnPrintModifiers;

	[AccessedThroughProperty("grdAllModifiers")]
	private GridEX _grdAllModifiers;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	private NameValueCollection mobjControlList;

	private Kitchens mobjModel;

	private int intPkId;

	private ProductPromotion ObjPromotion;

	private object newbtnState;

	private object savebtnState;

	private object updbtnState;

	private object delbtnState;

	private object canbtnState;

	private uiCtrlGridBar gridBar;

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

	internal virtual TabControl TabModifiers
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabModifiers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabModifiers_SelectedIndexChanged;
			if (_TabModifiers != null)
			{
				_TabModifiers.SelectedIndexChanged -= value2;
			}
			_TabModifiers = value;
			if (_TabModifiers != null)
			{
				_TabModifiers.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage ModifiersTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _ModifiersTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ModifiersTab = value;
		}
	}

	internal virtual TabPage RecordsTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _RecordsTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RecordsTab = value;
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

	internal virtual GridEX grdDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdDetail_ColumnButtonClick;
			if (_grdDetail != null)
			{
				_grdDetail.ColumnButtonClick -= value2;
			}
			_grdDetail = value;
			if (_grdDetail != null)
			{
				_grdDetail.ColumnButtonClick += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar gridBarDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridBarDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridBarDetail = value;
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual CheckBox chlHold
	{
		[DebuggerNonUserCode]
		get
		{
			return _chlHold;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chlHold_CheckedChanged;
			if (_chlHold != null)
			{
				_chlHold.CheckedChanged -= value2;
			}
			_chlHold = value;
			if (_chlHold != null)
			{
				_chlHold.CheckedChanged += value2;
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

	internal virtual uiCtrlGridBar gridbarMaster
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridbarMaster;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gridbarMaster = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			RowActionEventHandler value3 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
				_grdAllRecords.RowDoubleClick -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
				_grdAllRecords.RowDoubleClick += value3;
			}
		}
	}

	internal virtual ComboBox cboTouchProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboTouchProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboTouchProducts_SelectedIndexChanged;
			if (_cboTouchProducts != null)
			{
				_cboTouchProducts.SelectedIndexChanged -= value2;
			}
			_cboTouchProducts = value;
			if (_cboTouchProducts != null)
			{
				_cboTouchProducts.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblMenuItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMenuItem = value;
		}
	}

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	internal virtual ComboBox ddlLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlLineItem_SelectedIndexChanged;
			if (_ddlLineItem != null)
			{
				_ddlLineItem.SelectedIndexChanged -= value2;
			}
			_ddlLineItem = value;
			if (_ddlLineItem != null)
			{
				_ddlLineItem.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Button btnPrintModifiers
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrintModifiers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrintModifiers_Click;
			if (_btnPrintModifiers != null)
			{
				_btnPrintModifiers.Click -= value2;
			}
			_btnPrintModifiers = value;
			if (_btnPrintModifiers != null)
			{
				_btnPrintModifiers.Click += value2;
			}
		}
	}

	internal virtual GridEX grdAllModifiers
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllModifiers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllModifiers = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	public frmDefItemModifiers()
	{
		base.KeyDown += frmDefItemModifiers_KeyDown;
		base.Load += frmDefItemModifiers_Load;
		__ENCAddToList(this);
		ObjPromotion = new ProductPromotion();
		gridBar = new uiCtrlGridBar();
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TabModifiers = new System.Windows.Forms.TabControl();
		this.ModifiersTab = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.gridBarDetail = new Candela.uiCtrlGridBar();
		this.grdDetail = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.chlHold = new System.Windows.Forms.CheckBox();
		this.ddlLineItem = new System.Windows.Forms.ComboBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.lblMenuItem = new System.Windows.Forms.Label();
		this.cboTouchProducts = new System.Windows.Forms.ComboBox();
		this.RecordsTab = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.grdAllModifiers = new Janus.Windows.GridEX.GridEX();
		this.gridbarMaster = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnPrintModifiers = new System.Windows.Forms.Button();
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
		this.TabModifiers.SuspendLayout();
		this.ModifiersTab.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetail).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.RecordsTab.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllModifiers).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		System.Drawing.Size size = new System.Drawing.Size(200, 100);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.TabModifiers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabModifiers.Controls.Add(this.ModifiersTab);
		this.TabModifiers.Controls.Add(this.RecordsTab);
		System.Windows.Forms.TabControl tabModifiers = this.TabModifiers;
		location = new System.Drawing.Point(1, 1);
		tabModifiers.Location = location;
		this.TabModifiers.Name = "TabModifiers";
		this.TabModifiers.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabModifiers2 = this.TabModifiers;
		size = new System.Drawing.Size(1028, 555);
		tabModifiers2.Size = size;
		this.TabModifiers.TabIndex = 0;
		this.ModifiersTab.Controls.Add(this.GroupBox3);
		this.ModifiersTab.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage modifiersTab = this.ModifiersTab;
		location = new System.Drawing.Point(4, 22);
		modifiersTab.Location = location;
		this.ModifiersTab.Name = "ModifiersTab";
		System.Windows.Forms.TabPage modifiersTab2 = this.ModifiersTab;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		modifiersTab2.Padding = padding;
		System.Windows.Forms.TabPage modifiersTab3 = this.ModifiersTab;
		size = new System.Drawing.Size(1020, 529);
		modifiersTab3.Size = size;
		this.ModifiersTab.TabIndex = 0;
		this.ModifiersTab.Text = "Modifiers";
		this.ModifiersTab.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.gridBarDetail);
		this.GroupBox3.Controls.Add(this.grdDetail);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(6, 165);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 358);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		Candela.uiCtrlGridBar obj = this.gridBarDetail;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.gridBarDetail.MyGrid = this.grdDetail;
		this.gridBarDetail.Name = "gridBarDetail";
		Candela.uiCtrlGridBar obj2 = this.gridBarDetail;
		size = new System.Drawing.Size(999, 25);
		obj2.Size = size;
		this.gridBarDetail.TabIndex = 7;
		this.gridBarDetail.TabStop = false;
		this.grdDetail.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdDetail.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDetail.EmptyRows = true;
		this.grdDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDetail.GroupByBoxVisible = false;
		this.grdDetail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdDetail;
		location = new System.Drawing.Point(6, 50);
		gridEX.Location = location;
		this.grdDetail.Name = "grdDetail";
		this.grdDetail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdDetail;
		size = new System.Drawing.Size(1002, 302);
		gridEX2.Size = size;
		this.grdDetail.TabIndex = 7;
		this.grdDetail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDetail.Tag = "NotSearchScreen";
		this.grdDetail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.chlHold);
		this.GroupBox1.Controls.Add(this.ddlLineItem);
		this.GroupBox1.Controls.Add(this.lblProduct);
		this.GroupBox1.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox1.Controls.Add(this.lblLineItem);
		this.GroupBox1.Controls.Add(this.lblMenuItem);
		this.GroupBox1.Controls.Add(this.cboTouchProducts);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(7, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 153);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(6, 55);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(299, 18);
		label2.Size = size;
		this.Label1.TabIndex = 23;
		this.Label1.Text = "Select line item from which you need to select modifiers.";
		this.chlHold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chlHold;
		location = new System.Drawing.Point(285, 122);
		checkBox.Location = location;
		this.chlHold.Name = "chlHold";
		System.Windows.Forms.CheckBox checkBox2 = this.chlHold;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chlHold.TabIndex = 22;
		this.chlHold.Text = "Hold";
		this.chlHold.UseVisualStyleBackColor = true;
		this.ddlLineItem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlLineItem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.ddlLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlLineItem;
		location = new System.Drawing.Point(116, 80);
		comboBox.Location = location;
		this.ddlLineItem.Name = "ddlLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlLineItem;
		size = new System.Drawing.Size(163, 21);
		comboBox2.Size = size;
		this.ddlLineItem.TabIndex = 20;
		System.Windows.Forms.Label label3 = this.lblProduct;
		location = new System.Drawing.Point(6, 121);
		label3.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label4 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblProduct.TabIndex = 17;
		this.lblProduct.Text = "Select Product";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = true;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = true;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = this.ddlLineItem;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(116, 119);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(163, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 21;
		this.UiCtrlProductCode1.Tag = "IsRequired";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label5 = this.lblLineItem;
		location = new System.Drawing.Point(6, 80);
		label5.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label6 = this.lblLineItem;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblLineItem.TabIndex = 19;
		this.lblLineItem.Text = "Line Item";
		System.Windows.Forms.Label label7 = this.lblMenuItem;
		location = new System.Drawing.Point(6, 16);
		label7.Location = location;
		this.lblMenuItem.Name = "lblMenuItem";
		System.Windows.Forms.Label label8 = this.lblMenuItem;
		size = new System.Drawing.Size(109, 15);
		label8.Size = size;
		this.lblMenuItem.TabIndex = 18;
		this.lblMenuItem.Text = "Select Menu Product";
		this.cboTouchProducts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboTouchProducts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboTouchProducts.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboTouchProducts;
		location = new System.Drawing.Point(116, 11);
		comboBox3.Location = location;
		this.cboTouchProducts.Name = "cboTouchProducts";
		System.Windows.Forms.ComboBox comboBox4 = this.cboTouchProducts;
		size = new System.Drawing.Size(234, 21);
		comboBox4.Size = size;
		this.cboTouchProducts.TabIndex = 17;
		this.RecordsTab.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage recordsTab = this.RecordsTab;
		location = new System.Drawing.Point(4, 22);
		recordsTab.Location = location;
		this.RecordsTab.Name = "RecordsTab";
		System.Windows.Forms.TabPage recordsTab2 = this.RecordsTab;
		padding = new System.Windows.Forms.Padding(3);
		recordsTab2.Padding = padding;
		System.Windows.Forms.TabPage recordsTab3 = this.RecordsTab;
		size = new System.Drawing.Size(1020, 529);
		recordsTab3.Size = size;
		this.RecordsTab.TabIndex = 1;
		this.RecordsTab.Text = "Records";
		this.RecordsTab.UseVisualStyleBackColor = true;
		this.GroupBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox5.Controls.Add(this.grdAllModifiers);
		this.GroupBox5.Controls.Add(this.gridbarMaster);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(7, 6);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1007, 517);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.grdAllModifiers.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllModifiers.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllModifiers.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllModifiers.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllModifiers.GroupByBoxVisible = false;
		this.grdAllModifiers.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllModifiers;
		location = new System.Drawing.Point(6, 93);
		gridEX3.Location = location;
		this.grdAllModifiers.Name = "grdAllModifiers";
		this.grdAllModifiers.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllModifiers.ShowEmptyFields = false;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllModifiers;
		size = new System.Drawing.Size(995, 358);
		gridEX4.Size = size;
		this.grdAllModifiers.TabIndex = 10;
		this.grdAllModifiers.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllModifiers.Tag = "NotSearchScreen";
		this.grdAllModifiers.Visible = false;
		Candela.uiCtrlGridBar obj3 = this.gridbarMaster;
		location = new System.Drawing.Point(5, 19);
		obj3.Location = location;
		this.gridbarMaster.MyGrid = this.grdAllRecords;
		this.gridbarMaster.Name = "gridbarMaster";
		Candela.uiCtrlGridBar obj4 = this.gridbarMaster;
		size = new System.Drawing.Size(999, 25);
		obj4.Size = size;
		this.gridbarMaster.TabIndex = 9;
		this.gridbarMaster.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdAllRecords;
		location = new System.Drawing.Point(2, 50);
		gridEX5.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdAllRecords;
		size = new System.Drawing.Size(1002, 461);
		gridEX6.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.Controls.Add(this.btnPrintModifiers);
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnPrintModifiers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnPrintModifiers;
		location = new System.Drawing.Point(843, 3);
		button.Location = location;
		this.btnPrintModifiers.Name = "btnPrintModifiers";
		System.Windows.Forms.Button button2 = this.btnPrintModifiers;
		size = new System.Drawing.Size(69, 44);
		button2.Size = size;
		this.btnPrintModifiers.TabIndex = 11;
		this.btnPrintModifiers.Tag = "";
		this.btnPrintModifiers.Text = " Print";
		this.btnPrintModifiers.UseVisualStyleBackColor = true;
		this.btnPrintModifiers.Visible = false;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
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
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabModifiers);
		this.KeyPreview = true;
		this.Name = "frmDefItemModifiers";
		this.Text = "Item Modifiers";
		this.TabModifiers.ResumeLayout(false);
		this.ModifiersTab.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDetail).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.RecordsTab.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllModifiers).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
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
				grdAllRecords_SelectionChanged(null, null);
				ddlLineItem.SelectedValue = 0;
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
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void frmDefItemModifiers_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			grdAllRecords_SelectionChanged(grdAllRecords, null);
			TabModifiers.SelectedTab = ModifiersTab;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdAllRecords.GetRow() != null)
			{
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue("ProductItemID").ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue("ProductItemID").ToString())));
					cboTouchProducts.SelectedValue = intPkId;
					grdDetail.DataSource = new ProductDAL().GetItemModifiersSpecific(intPkId);
					grdDetail.RetrieveStructure();
					ApplyDetailGridSettings();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void frmDefItemModifiers_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ActiveControl = cboTouchProducts;
			SetConfigurationBaseSetting();
			FillCombos();
			GetAllRecords();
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.EmptyRows = false;
			grdAllRecords.RootTable.Columns["ProductItemID"].Visible = false;
			grdAllRecords.RootTable.Columns["ProductItemID"].FormatString = "";
			grdAllRecords.RootTable.Columns["Item Code"].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns["Item Code"].Caption = "Product Code";
			grdAllRecords.RootTable.Columns["Item Name"].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns["Item Name"].Width = 200;
			grdAllRecords.RootTable.Columns["Item Name"].Caption = "Product Name";
			grdAllRecords.RootTable.Columns["Modifier Count"].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns["Modifier Count"].FormatString = "";
			grdAllRecords.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	private void ApplyDetailGridSettings()
	{
		try
		{
			grdDetail.EmptyRows = false;
			grdDetail.RootTable.Columns["ProductItemId"].Visible = false;
			grdDetail.RootTable.Columns["ProductCode"].EditType = EditType.NoEdit;
			grdDetail.RootTable.Columns["ProductName"].EditType = EditType.NoEdit;
			grdDetail.RootTable.Columns["ProductName"].Width = 200;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdDetail.RootTable.Columns["CostPrice"].Visible = true;
			}
			else
			{
				grdDetail.RootTable.Columns["CostPrice"].Visible = false;
			}
			grdDetail.RootTable.Columns["CostPrice"].EditType = EditType.NoEdit;
			grdDetail.RootTable.Columns["CostPrice"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetail.RootTable.Columns["Price"].EditType = EditType.NoEdit;
			grdDetail.RootTable.Columns["Price"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdDetail.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
			grdDetail.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			try
			{
				grdDetail.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			grdDetail.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDetail.Name, grdDetail);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				cboTouchProducts.Enabled = false;
				ddlLineItem.Enabled = false;
				UiCtrlProductCode1.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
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
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			if (mobjControlList["btnExport"] == null)
			{
				gridbarMaster.btnExport.Enabled = false;
				gridBarDetail.btnExport.Enabled = false;
				gridbarMaster.btnCSV.Enabled = false;
				gridBarDetail.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				gridbarMaster.btnPrint.Enabled = false;
				gridBarDetail.btnPrint.Enabled = false;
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					int num = Conversions.ToInteger(NewLateBinding.LateGet(NewLateBinding.LateGet(grdDetail.DataSource, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null));
					int num2 = num;
					int num3 = 1;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						grdDetail_ColumnButtonClick(null, null);
						num3 = checked(num3 + 1);
					}
					DataTable dt = (DataTable)grdDetail.DataSource;
					if (new ProductDAL().SavePromotion(ObjPromotion, dt))
					{
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						ModUtlGlobalFunctions.ShowInformationMessage("Record has been deleted successfully");
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			DataTable detailByGroups = new TouchScreenDAL().GetDetailByGroups();
			DataRow dataRow = detailByGroups.NewRow();
			dataRow["ProductItemID"] = 0;
			dataRow["Product Name"] = ModUtlVariables.gstrComboZeroIndexString;
			detailByGroups.Rows.InsertAt(dataRow, 0);
			cboTouchProducts.DisplayMember = "Product Name";
			cboTouchProducts.ValueMember = "ProductItemID";
			cboTouchProducts.DataSource = detailByGroups;
			AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
			foreach (DataRow row in detailByGroups.Rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row["ProductItemID"], "0", TextCompare: false))
				{
					autoCompleteStringCollection.Add(Conversions.ToString(row["Product Name"]));
				}
			}
			cboTouchProducts.AutoCompleteCustomSource = autoCompleteStringCollection;
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			ddlLineItem.DisplayMember = "Line Item Name";
			ddlLineItem.ValueMember = "Line Item ID";
			ddlLineItem.DataSource = dataTable;
			ddlLineItem.AutoCompleteMode = AutoCompleteMode.Suggest;
			ddlLineItem.AutoCompleteSource = AutoCompleteSource.ListItems;
			DataView dataView = null;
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
		try
		{
			ObjPromotion = new ProductPromotion();
			ObjPromotion.productItemID = Conversions.ToInteger(cboTouchProducts.SelectedValue);
			ObjPromotion.startDate = Conversions.ToDate(DateTime.Now.Date.ToString("yyyy-MM-dd"));
			ObjPromotion.EndDate = Conversions.ToDate(DateTime.Now.Date.ToString("yyyy-MM-dd"));
			ObjPromotion.PromotionMessage = " ";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			DataTable itemModifiersMaster = new ProductDAL().GetItemModifiersMaster();
			grdAllRecords.DataSource = itemModifiersMaster;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboTouchProducts.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please Select Menu Item");
					cboTouchProducts.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(grdDetail.DataSource, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please select at least 1 product");
					UiCtrlProductCode1.Focus();
					return false;
				}
			}
			FillModel();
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
			intPkId = 0;
			cboTouchProducts.SelectedValue = intPkId;
			ddlLineItem.SelectedValue = 0;
			grdDetail.DataSource = new ProductDAL().GetItemModifiersSpecific(0);
			grdDetail.RetrieveStructure();
			ApplyDetailGridSettings();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					DataTable dt = (DataTable)grdDetail.DataSource;
					if (new ProductDAL().SavePromotion(ObjPromotion, dt))
					{
						GetAllRecords();
						ReSetControls();
						grdAllRecords_SelectionChanged(null, null);
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chlHold.Checked = true;
			}
			else
			{
				chlHold.Checked = false;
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

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					DataTable dt = (DataTable)grdDetail.DataSource;
					if (new ProductDAL().SavePromotion(ObjPromotion, dt))
					{
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void chlHold_CheckedChanged(object sender, EventArgs e)
	{
		UiCtrlProductCode1.AllowHold = chlHold.Checked;
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboTouchProducts.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please Select Menu Item First");
				return;
			}
			DataTable dataTable = (DataTable)grdDetail.DataSource;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboTouchProducts.SelectedValue, sender.ProductItemID, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Menu product cannot be loaded as modifier.");
				return;
			}
			if (dataTable.Rows.Count == 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow["ProductItemId"] = sender.ProductItemID;
				dataRow["ProductCode"] = sender.ProductCode;
				dataRow["ProductName"] = sender.ProductName;
				dataRow["CostPrice"] = sender.CostPrice;
				dataRow["Price"] = sender.Price;
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				DataRow[] array = dataTable.Select("ProductItemId = " + Conversions.ToString(sender.ProductItemID));
				if (array.Length == 0)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["ProductItemId"] = sender.ProductItemID;
					dataRow2["ProductCode"] = sender.ProductCode;
					dataRow2["ProductName"] = sender.ProductName;
					dataRow2["CostPrice"] = sender.CostPrice;
					dataRow2["Price"] = sender.Price;
					dataTable.Rows.Add(dataRow2);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Product is already loaded in the grid.");
				}
			}
			UiCtrlProductCode1.txtProductCode.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdDetail_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdDetail.Delete();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlLineItem.SelectedValue.ToString(), "0", TextCompare: false) == 0)
		{
			UiCtrlProductCode1.ApplyLineItemFilter = false;
		}
		else
		{
			UiCtrlProductCode1.ApplyLineItemFilter = true;
		}
	}

	private void cboTouchProducts_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			int num = Conversions.ToInteger(cboTouchProducts.SelectedValue);
			grdDetail.DataSource = new ProductDAL().GetItemModifiersSpecific(Conversions.ToInteger(cboTouchProducts.SelectedValue));
			grdDetail.RetrieveStructure();
			ApplyDetailGridSettings();
			if (grdDetail.DataSource != null)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(grdDetail.DataSource, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
				else
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void TabModifiers_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabModifiers.SelectedIndex == 1)
			{
				if (mobjControlList["btnPrint"] != null)
				{
					btnPrintModifiers.Visible = true;
				}
				btnUpdate.Visible = false;
				btnDelete.Visible = false;
				btnCancel.Visible = false;
				btnNew.Visible = false;
				btnSave.Visible = false;
			}
			else
			{
				btnPrintModifiers.Visible = false;
				btnUpdate.Visible = true;
				btnDelete.Visible = true;
				btnCancel.Visible = true;
				btnNew.Visible = true;
				btnSave.Visible = true;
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

	private void FillAllModifiersGrid()
	{
		try
		{
			grdAllModifiers.DataSource = new ProductDAL().PrintAllModifiers();
			grdAllModifiers.RetrieveStructure();
			grdAllModifiers.EmptyRows = false;
			grdAllModifiers.RootTable.Columns["Sr."].EditType = EditType.NoEdit;
			grdAllModifiers.RootTable.Columns["Sr."].Width = 30;
			grdAllModifiers.RootTable.Columns["Item Code"].EditType = EditType.NoEdit;
			grdAllModifiers.RootTable.Columns["Item Code"].Caption = "Product Code";
			grdAllModifiers.RootTable.Columns["Item Name"].EditType = EditType.NoEdit;
			grdAllModifiers.RootTable.Columns["Item Name"].Width = 200;
			grdAllModifiers.RootTable.Columns["Item Name"].Caption = "Product Name";
			grdAllModifiers.RootTable.Columns["Modifier Code"].EditType = EditType.NoEdit;
			grdAllModifiers.RootTable.Columns["Modifier Name"].EditType = EditType.NoEdit;
			grdAllModifiers.RootTable.Columns["Modifier Name"].Width = 200;
			grdAllModifiers.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllModifiers.Name, grdAllModifiers);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnPrintModifiers_Click(object sender, EventArgs e)
	{
		try
		{
			FillAllModifiersGrid();
			if (grdAllModifiers.RowCount <= 0)
			{
				Interaction.MsgBox("No data to print", MsgBoxStyle.Critical);
				return;
			}
			uiCtrlGridBar uiCtrlGridBar2 = new uiCtrlGridBar();
			uiCtrlGridBar2.MyGrid = grdAllModifiers;
			if (uiCtrlGridBar2.PageSetupDialog1.ShowDialog() == DialogResult.OK)
			{
				uiCtrlGridBar2.GridEXPrintDocument1.HeaderDistance = checked(uiCtrlGridBar2.PageSetupDialog1.PageSettings.Margins.Top - 5);
				uiCtrlGridBar2.GridEXPrintDocument1.PageHeaderCenter = uiCtrlGridBar2.txtGridTitle.Text;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrinterFriendlyGrid").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					uiCtrlGridBar2.GridEXPrintDocument1.PrintCellBackground = false;
				}
				uiCtrlGridBar2.GridEXPrintDocument1.PrintCollapsedRows = false;
				uiCtrlGridBar2.GridEXPrintDocument1.GridEX.RowHeaders = InheritableBoolean.False;
				if (uiCtrlGridBar2.PrintDialog1.ShowDialog() == DialogResult.OK && !Information.IsNothing(uiCtrlGridBar2.PrintPreviewDialog1.Document))
				{
					uiCtrlGridBar2.PrintPreviewDialog1.ShowDialog();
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
}
