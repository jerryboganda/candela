using System;
using System.Collections.Generic;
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
public class uiListControl : UserControl
{
	public enum enumWhichHelpForm
	{
		_ProductSearchHelp,
		_ShopSearchHelp
	}

	public delegate void SelectionChange(object sender, IndexEventArgs e);

	public delegate void MagnifireEventHandler(object sender, EventArgs e);

	public delegate void OnRefreshEventHandler(object sender, EventArgs e);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("TableLayoutPanel2")]
	private TableLayoutPanel _TableLayoutPanel2;

	[AccessedThroughProperty("ListItem")]
	private ListBox _ListItem;

	[AccessedThroughProperty("lblHeading")]
	private Label _lblHeading;

	[AccessedThroughProperty("uichkNot")]
	private CheckBox _uichkNot;

	[AccessedThroughProperty("TableLayoutPanel3")]
	private TableLayoutPanel _TableLayoutPanel3;

	[AccessedThroughProperty("btnSelectAll")]
	private Button _btnSelectAll;

	[AccessedThroughProperty("uibtnAddNew")]
	private Button _uibtnAddNew;

	[AccessedThroughProperty("btnInverse")]
	private Button _btnInverse;

	[AccessedThroughProperty("uibtnResetAll")]
	private Button _uibtnResetAll;

	[AccessedThroughProperty("uibtnMagnifier")]
	private Button _uibtnMagnifier;

	[AccessedThroughProperty("lblCount")]
	private Label _lblCount;

	[AccessedThroughProperty("btnFilter")]
	private Button _btnFilter;

	private string _ShopOwnerID;

	private bool _DisableWhenChecked;

	private string _strIDs;

	private string _HeadingLabelName;

	private string _SelectedItems;

	private enumWhichHelpForm _WhichHelp;

	private bool _ShowNoCheck;

	private bool _ShowSelectAll;

	private bool _ShowInverse;

	private string _HeadingText;

	private bool _ShowResetAllButton;

	private bool _ShowMagnifierButton;

	private bool _ShowAddNewButton;

	private bool _ShowFilterButton;

	private global::Utility.Utility.EnumProjectForms _AddWhichConfiguration;

	private bool _OnlyActiveShops;

	private bool _FBREnabled;

	private bool _OnlyReplicatedShops;

	public string ListItemText;

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel2 = value;
		}
	}

	internal virtual ListBox ListItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ListItem_SelectedIndexChanged;
			if (_ListItem != null)
			{
				_ListItem.SelectedIndexChanged -= value2;
			}
			_ListItem = value;
			if (_ListItem != null)
			{
				_ListItem.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblHeading
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblHeading;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblHeading = value;
		}
	}

	internal virtual CheckBox uichkNot
	{
		[DebuggerNonUserCode]
		get
		{
			return _uichkNot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = uichkNot_CheckedChanged;
			if (_uichkNot != null)
			{
				_uichkNot.CheckedChanged -= value2;
			}
			_uichkNot = value;
			if (_uichkNot != null)
			{
				_uichkNot.CheckedChanged += value2;
			}
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel3 = value;
		}
	}

	internal virtual Button btnSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectAll_Click;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click -= value2;
			}
			_btnSelectAll = value;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click += value2;
			}
		}
	}

	internal virtual Button uibtnAddNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _uibtnAddNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = uibtnAddNew_Click;
			if (_uibtnAddNew != null)
			{
				_uibtnAddNew.Click -= value2;
			}
			_uibtnAddNew = value;
			if (_uibtnAddNew != null)
			{
				_uibtnAddNew.Click += value2;
			}
		}
	}

	internal virtual Button btnInverse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInverse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInverse_Click;
			if (_btnInverse != null)
			{
				_btnInverse.Click -= value2;
			}
			_btnInverse = value;
			if (_btnInverse != null)
			{
				_btnInverse.Click += value2;
			}
		}
	}

	internal virtual Button uibtnResetAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _uibtnResetAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ResetAll_Click;
			if (_uibtnResetAll != null)
			{
				_uibtnResetAll.Click -= value2;
			}
			_uibtnResetAll = value;
			if (_uibtnResetAll != null)
			{
				_uibtnResetAll.Click += value2;
			}
		}
	}

	internal virtual Button uibtnMagnifier
	{
		[DebuggerNonUserCode]
		get
		{
			return _uibtnMagnifier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Magnifier_Click;
			if (_uibtnMagnifier != null)
			{
				_uibtnMagnifier.Click -= value2;
			}
			_uibtnMagnifier = value;
			if (_uibtnMagnifier != null)
			{
				_uibtnMagnifier.Click += value2;
			}
		}
	}

	internal virtual Label lblCount
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCount = value;
		}
	}

	internal virtual Button btnFilter
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFilter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFilter_Click;
			if (_btnFilter != null)
			{
				_btnFilter.Click -= value2;
			}
			_btnFilter = value;
			if (_btnFilter != null)
			{
				_btnFilter.Click += value2;
			}
		}
	}

	public string ShopOwnerID
	{
		get
		{
			return _ShopOwnerID;
		}
		set
		{
			_ShopOwnerID = value;
		}
	}

	public bool disableWhenChecked
	{
		get
		{
			return _DisableWhenChecked;
		}
		set
		{
			_DisableWhenChecked = value;
			uichkNot.Checked = value;
		}
	}

	public string SelectedIDs
	{
		get
		{
			_strIDs = GetSelectedIDs();
			return _strIDs;
		}
	}

	public string HeadingLabelName
	{
		get
		{
			return _HeadingLabelName;
		}
		set
		{
			lblHeading.Name = value;
			_HeadingLabelName = value;
		}
	}

	public string SelectedItems
	{
		get
		{
			GetSelectedItems();
			return _SelectedItems;
		}
	}

	public enumWhichHelpForm WhichHelp
	{
		get
		{
			return _WhichHelp;
		}
		set
		{
			_WhichHelp = value;
		}
	}

	public bool ShowNoCheck
	{
		get
		{
			return _ShowNoCheck;
		}
		set
		{
			_ShowNoCheck = value;
			uichkNot.Visible = value;
		}
	}

	public bool ShowSelectall
	{
		get
		{
			return _ShowSelectAll;
		}
		set
		{
			_ShowSelectAll = value;
			btnSelectAll.Visible = value;
		}
	}

	public bool ShowInverse
	{
		get
		{
			return _ShowInverse;
		}
		set
		{
			_ShowInverse = value;
			btnInverse.Visible = value;
		}
	}

	public string HeadingText
	{
		get
		{
			return _HeadingText;
		}
		set
		{
			_HeadingText = value;
			lblHeading.Text = value;
		}
	}

	public bool ShowResetAllButton
	{
		get
		{
			return _ShowResetAllButton;
		}
		set
		{
			_ShowResetAllButton = value;
			uibtnResetAll.Visible = value;
		}
	}

	public bool ShowMagnifierButton
	{
		get
		{
			return _ShowMagnifierButton;
		}
		set
		{
			_ShowMagnifierButton = value;
			uibtnMagnifier.Visible = value;
		}
	}

	public bool ShowAddNewButton
	{
		get
		{
			return _ShowAddNewButton;
		}
		set
		{
			_ShowAddNewButton = value;
			uibtnAddNew.Visible = value;
		}
	}

	public bool ShowFilterButton
	{
		get
		{
			return _ShowFilterButton;
		}
		set
		{
			_ShowFilterButton = value;
			btnFilter.Visible = value;
		}
	}

	public global::Utility.Utility.EnumProjectForms AddWhichConfiguration
	{
		get
		{
			return _AddWhichConfiguration;
		}
		set
		{
			_AddWhichConfiguration = value;
		}
	}

	public bool OnlyActiveShops
	{
		get
		{
			return _OnlyActiveShops;
		}
		set
		{
			_OnlyActiveShops = value;
		}
	}

	public bool FBREnabled
	{
		get
		{
			return _FBREnabled;
		}
		set
		{
			_FBREnabled = value;
		}
	}

	public bool OnlyReplicatedShops
	{
		get
		{
			return _OnlyReplicatedShops;
		}
		set
		{
			_OnlyReplicatedShops = value;
		}
	}

	[method: DebuggerNonUserCode]
	public event SelectionChange SelectedIndexChaned;

	[method: DebuggerNonUserCode]
	public event MagnifireEventHandler Magnifire;

	[method: DebuggerNonUserCode]
	public event OnRefreshEventHandler OnRefresh;

	public uiListControl()
	{
		base.Load += uiListControl_Load;
		base.CausesValidationChanged += uiListControl_Load;
		base.BindingContextChanged += uiListControl_Load;
		base.Layout += uiListControl_Layout;
		base.StyleChanged += uiListControl_StyleChanged;
		base.ImeModeChanged += uiListControl_ImeModeChanged;
		base.Validated += uiListControl_ImeModeChanged;
		base.GotFocus += uiListControl_GotFocus;
		base.Click += uiListControl_GotFocus;
		base.KeyPress += uiListControl_KeyPress;
		__ENCAddToList(this);
		_DisableWhenChecked = false;
		_strIDs = string.Empty;
		_WhichHelp = enumWhichHelpForm._ProductSearchHelp;
		_ShowNoCheck = false;
		_ShowSelectAll = true;
		_ShowInverse = true;
		_ShowResetAllButton = false;
		_ShowMagnifierButton = false;
		_ShowAddNewButton = false;
		_ShowFilterButton = true;
		_AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		_OnlyActiveShops = false;
		_FBREnabled = false;
		_OnlyReplicatedShops = false;
		ListItemText = "";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiListControl));
		this.TableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.ListItem = new System.Windows.Forms.ListBox();
		this.lblHeading = new System.Windows.Forms.Label();
		this.TableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
		this.lblCount = new System.Windows.Forms.Label();
		this.uichkNot = new System.Windows.Forms.CheckBox();
		this.TableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
		this.btnSelectAll = new System.Windows.Forms.Button();
		this.uibtnAddNew = new System.Windows.Forms.Button();
		this.btnInverse = new System.Windows.Forms.Button();
		this.uibtnResetAll = new System.Windows.Forms.Button();
		this.btnFilter = new System.Windows.Forms.Button();
		this.uibtnMagnifier = new System.Windows.Forms.Button();
		this.TableLayoutPanel1.SuspendLayout();
		this.TableLayoutPanel3.SuspendLayout();
		this.TableLayoutPanel2.SuspendLayout();
		this.SuspendLayout();
		this.TableLayoutPanel1.ColumnCount = 2;
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.TableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.TableLayoutPanel1.Controls.Add(this.ListItem, 0, 1);
		this.TableLayoutPanel1.Controls.Add(this.lblHeading, 0, 0);
		this.TableLayoutPanel1.Controls.Add(this.TableLayoutPanel3, 0, 2);
		this.TableLayoutPanel1.Controls.Add(this.TableLayoutPanel2, 1, 1);
		this.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel = this.TableLayoutPanel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tableLayoutPanel.Location = location;
		this.TableLayoutPanel1.Name = "TableLayoutPanel1";
		this.TableLayoutPanel1.RowCount = 3;
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14f));
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.TableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 17f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel2 = this.TableLayoutPanel1;
		System.Drawing.Size size = new System.Drawing.Size(114, 269);
		tableLayoutPanel2.Size = size;
		this.TableLayoutPanel1.TabIndex = 68;
		this.ListItem.Dock = System.Windows.Forms.DockStyle.Fill;
		this.ListItem.FormattingEnabled = true;
		System.Windows.Forms.ListBox listItem = this.ListItem;
		location = new System.Drawing.Point(0, 14);
		listItem.Location = location;
		System.Windows.Forms.ListBox listItem2 = this.ListItem;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		listItem2.Margin = margin;
		this.ListItem.Name = "ListItem";
		this.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		System.Windows.Forms.ListBox listItem3 = this.ListItem;
		size = new System.Drawing.Size(87, 238);
		listItem3.Size = size;
		this.ListItem.TabIndex = 68;
		this.lblHeading.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblHeading.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.lblHeading;
		location = new System.Drawing.Point(3, 0);
		label.Location = location;
		this.lblHeading.Name = "lblHeading";
		System.Windows.Forms.Label label2 = this.lblHeading;
		size = new System.Drawing.Size(81, 14);
		label2.Size = size;
		this.lblHeading.TabIndex = 70;
		this.lblHeading.Text = "Lable Text";
		this.TableLayoutPanel3.ColumnCount = 2;
		this.TableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.TableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.TableLayoutPanel3.Controls.Add(this.lblCount, 0, 1);
		this.TableLayoutPanel3.Controls.Add(this.uichkNot, 1, 1);
		this.TableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel3 = this.TableLayoutPanel3;
		location = new System.Drawing.Point(0, 252);
		tableLayoutPanel3.Location = location;
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel4 = this.TableLayoutPanel3;
		margin = new System.Windows.Forms.Padding(0);
		tableLayoutPanel4.Margin = margin;
		this.TableLayoutPanel3.Name = "TableLayoutPanel3";
		this.TableLayoutPanel3.RowCount = 2;
		this.TableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.TableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel5 = this.TableLayoutPanel3;
		size = new System.Drawing.Size(87, 17);
		tableLayoutPanel5.Size = size;
		this.TableLayoutPanel3.TabIndex = 72;
		this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblCount.Font = new System.Drawing.Font("Arial", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblCount;
		location = new System.Drawing.Point(3, -3);
		label3.Location = location;
		this.lblCount.Name = "lblCount";
		System.Windows.Forms.Label label4 = this.lblCount;
		size = new System.Drawing.Size(38, 20);
		label4.Size = size;
		this.lblCount.TabIndex = 72;
		this.lblCount.Text = "Lable Text";
		this.lblCount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
		this.uichkNot.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.CheckBox checkBox = this.uichkNot;
		location = new System.Drawing.Point(44, 0);
		checkBox.Location = location;
		System.Windows.Forms.CheckBox checkBox2 = this.uichkNot;
		margin = new System.Windows.Forms.Padding(0);
		checkBox2.Margin = margin;
		this.uichkNot.Name = "uichkNot";
		System.Windows.Forms.CheckBox checkBox3 = this.uichkNot;
		size = new System.Drawing.Size(43, 17);
		checkBox3.Size = size;
		this.uichkNot.TabIndex = 71;
		this.uichkNot.Text = "Not";
		this.uichkNot.UseVisualStyleBackColor = true;
		this.TableLayoutPanel2.ColumnCount = 1;
		this.TableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.TableLayoutPanel2.Controls.Add(this.btnSelectAll, 0, 1);
		this.TableLayoutPanel2.Controls.Add(this.uibtnAddNew, 0, 3);
		this.TableLayoutPanel2.Controls.Add(this.btnInverse, 0, 2);
		this.TableLayoutPanel2.Controls.Add(this.uibtnResetAll, 0, 6);
		this.TableLayoutPanel2.Controls.Add(this.btnFilter, 0, 6);
		this.TableLayoutPanel2.Controls.Add(this.uibtnMagnifier, 0, 4);
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel6 = this.TableLayoutPanel2;
		location = new System.Drawing.Point(90, 17);
		tableLayoutPanel6.Location = location;
		this.TableLayoutPanel2.Name = "TableLayoutPanel2";
		this.TableLayoutPanel2.RowCount = 7;
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.TableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		System.Windows.Forms.TableLayoutPanel tableLayoutPanel7 = this.TableLayoutPanel2;
		size = new System.Drawing.Size(21, 134);
		tableLayoutPanel7.Size = size;
		this.TableLayoutPanel2.TabIndex = 0;
		this.btnSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSelectAll;
		location = new System.Drawing.Point(0, 0);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnSelectAll;
		margin = new System.Windows.Forms.Padding(0);
		button2.Margin = margin;
		this.btnSelectAll.Name = "btnSelectAll";
		System.Windows.Forms.Button button3 = this.btnSelectAll;
		size = new System.Drawing.Size(20, 22);
		button3.Size = size;
		this.btnSelectAll.TabIndex = 70;
		this.btnSelectAll.Tag = "";
		this.btnSelectAll.Text = "A";
		this.btnSelectAll.UseVisualStyleBackColor = true;
		this.uibtnAddNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button4 = this.uibtnAddNew;
		location = new System.Drawing.Point(0, 44);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.uibtnAddNew;
		margin = new System.Windows.Forms.Padding(0);
		button5.Margin = margin;
		this.uibtnAddNew.Name = "uibtnAddNew";
		System.Windows.Forms.Button button6 = this.uibtnAddNew;
		size = new System.Drawing.Size(20, 22);
		button6.Size = size;
		this.uibtnAddNew.TabIndex = 71;
		this.uibtnAddNew.Tag = "HideText";
		this.uibtnAddNew.Text = "+";
		this.uibtnAddNew.UseVisualStyleBackColor = true;
		this.btnInverse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this.btnInverse;
		location = new System.Drawing.Point(0, 22);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnInverse;
		margin = new System.Windows.Forms.Padding(0);
		button8.Margin = margin;
		this.btnInverse.Name = "btnInverse";
		System.Windows.Forms.Button button9 = this.btnInverse;
		size = new System.Drawing.Size(20, 22);
		button9.Size = size;
		this.btnInverse.TabIndex = 72;
		this.btnInverse.Tag = "";
		this.btnInverse.Text = "I";
		this.btnInverse.UseVisualStyleBackColor = true;
		this.uibtnResetAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button10 = this.uibtnResetAll;
		location = new System.Drawing.Point(0, 88);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.uibtnResetAll;
		margin = new System.Windows.Forms.Padding(0);
		button11.Margin = margin;
		this.uibtnResetAll.Name = "uibtnResetAll";
		System.Windows.Forms.Button button12 = this.uibtnResetAll;
		size = new System.Drawing.Size(20, 22);
		button12.Size = size;
		this.uibtnResetAll.TabIndex = 74;
		this.uibtnResetAll.Tag = "";
		this.uibtnResetAll.Text = "R";
		this.uibtnResetAll.UseVisualStyleBackColor = true;
		this.btnFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this.btnFilter;
		location = new System.Drawing.Point(0, 110);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnFilter;
		margin = new System.Windows.Forms.Padding(0);
		button14.Margin = margin;
		this.btnFilter.Name = "btnFilter";
		System.Windows.Forms.Button button15 = this.btnFilter;
		size = new System.Drawing.Size(20, 22);
		button15.Size = size;
		this.btnFilter.TabIndex = 76;
		this.btnFilter.Tag = "";
		this.btnFilter.Text = "S";
		this.btnFilter.UseVisualStyleBackColor = true;
		this.uibtnMagnifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.uibtnMagnifier.Image = (System.Drawing.Image)resources.GetObject("uibtnMagnifier.Image");
		System.Windows.Forms.Button button16 = this.uibtnMagnifier;
		location = new System.Drawing.Point(0, 66);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.uibtnMagnifier;
		margin = new System.Windows.Forms.Padding(0);
		button17.Margin = margin;
		this.uibtnMagnifier.Name = "uibtnMagnifier";
		System.Windows.Forms.Button button18 = this.uibtnMagnifier;
		size = new System.Drawing.Size(20, 22);
		button18.Size = size;
		this.uibtnMagnifier.TabIndex = 75;
		this.uibtnMagnifier.Tag = "Hide Text";
		this.uibtnMagnifier.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.BackColor = System.Drawing.Color.Transparent;
		this.Controls.Add(this.TableLayoutPanel1);
		this.Name = "uiListControl";
		size = new System.Drawing.Size(114, 269);
		this.Size = size;
		this.TableLayoutPanel1.ResumeLayout(false);
		this.TableLayoutPanel3.ResumeLayout(false);
		this.TableLayoutPanel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetProperties()
	{
		uibtnResetAll.Visible = _ShowResetAllButton;
		uibtnMagnifier.Visible = _ShowMagnifierButton;
		uichkNot.Visible = _ShowNoCheck;
		lblHeading.Text = _HeadingText;
		uibtnAddNew.Visible = _ShowAddNewButton;
		Refresh();
	}

	public void CountSelected()
	{
		lblCount.Text = "[" + Conversions.ToString(ListItem.SelectedItems.Count) + "/" + Conversions.ToString(ListItem.Items.Count) + "]";
	}

	private void uiListControl_Load(object sender, EventArgs e)
	{
		lblCount.Text = "[0/" + Conversions.ToString(ListItem.Items.Count) + "]";
		if (ListItem.SelectionMode == SelectionMode.One)
		{
			btnFilter.Visible = false;
		}
	}

	private void btnSelectAll_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ListItem.SelectedIndexChanged -= ListItem_SelectedIndexChanged;
				long num = 0L;
				long num2 = ListItem.Items.Count - 1;
				long num3 = num;
				while (true)
				{
					long num4 = num3;
					long num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (num3 == ListItem.Items.Count - 1)
					{
						ListItem.SelectedIndexChanged += ListItem_SelectedIndexChanged;
					}
					ListItem.SetSelected((int)num3, value: true);
					num3++;
				}
				CountSelected();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ListItem.SelectedIndexChanged += ListItem_SelectedIndexChanged;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void btnInverse_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				ListItem.SelectedIndexChanged -= ListItem_SelectedIndexChanged;
				long num = 0L;
				long num2 = ListItem.Items.Count - 1;
				long num3 = num;
				while (true)
				{
					long num4 = num3;
					long num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					ListItem.SetSelected((int)num3, !ListItem.GetSelected((int)num3));
					if (num3 == ListItem.Items.Count - 1)
					{
						ListItem.SelectedIndexChanged += ListItem_SelectedIndexChanged;
					}
					num3++;
				}
				ListItem_SelectedIndexChanged(this, null);
				CountSelected();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ListItem.SelectedIndexChanged += ListItem_SelectedIndexChanged;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Magnifier_Click(object sender, EventArgs e)
	{
		try
		{
			if (_WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp == enumWhichHelpForm._ShopSearchHelp)
			{
				frmShopSelectionHelp frmShopSelectionHelp2 = new frmShopSelectionHelp();
				frmShopSelectionHelp2.ShowInTaskbar = false;
				frmShopSelectionHelp2.ShopList = this;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmShopSelectionHelp2, frmShopSelectionHelp2.Name);
				frmShopSelectionHelp2.ShowDialog();
			}
			Magnifire?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ResetAll_Click(object sender, EventArgs e)
	{
		try
		{
			if (_WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp == enumWhichHelpForm._ShopSearchHelp)
			{
				ConfigureControl();
			}
			OnRefresh?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void uiListControl_Layout(object sender, LayoutEventArgs e)
	{
		SetProperties();
	}

	private void uiListControl_StyleChanged(object sender, EventArgs e)
	{
		SetProperties();
	}

	private void uiListControl_ImeModeChanged(object sender, EventArgs e)
	{
		SetProperties();
	}

	private void uiListControl_GotFocus(object sender, EventArgs e)
	{
		SetProperties();
	}

	private void uiListControl_KeyPress(object sender, KeyPressEventArgs e)
	{
		SetProperties();
	}

	private void ListItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		IndexEventArgs e2 = new IndexEventArgs();
		e2.IDs = GetSelectedIDs();
		SelectedIndexChaned?.Invoke(this, e2);
		CountSelected();
	}

	private string GetSelectedIDs()
	{
		try
		{
			string text = string.Empty;
			foreach (object selectedItem in ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				if (objectValue is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)objectValue;
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), dataRowView.Row[dataRowView.Row.Table.Columns[ListItem.ValueMember].ColumnName]));
				}
				else if (objectValue is string)
				{
					string right = Conversions.ToString(objectValue);
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",", "")), right));
				}
			}
			return text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void GetSelectedItems()
	{
		try
		{
			string text = string.Empty;
			foreach (object selectedItem in ListItem.SelectedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
				if (objectValue is DataRowView)
				{
					DataRowView dataRowView = (DataRowView)objectValue;
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",  '", "'")), Strings.Replace(Conversions.ToString(dataRowView.Row[dataRowView.Row.Table.Columns[ListItem.DisplayMember].ColumnName]), "'", "''")), "'"));
				}
				else if (objectValue is string)
				{
					string right = Conversions.ToString(objectValue);
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text, Interaction.IIf(text.Length > 0, ",  '", "'")), right), "'"));
				}
			}
			_SelectedItems = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void uibtnAddNew_Click(object sender, EventArgs e)
	{
	}

	public void SelectAll()
	{
		if (ListItem.Items.Count > 0)
		{
			btnSelectAll_Click(null, null);
		}
	}

	public void DeSelect()
	{
		if (ListItem.Items.Count > 0)
		{
			ListItem.SelectedIndex = -1;
		}
	}

	public void SelectItemsByIDs(string IDs)
	{
		try
		{
			if (IDs.Length != 0)
			{
				DeSelect();
				string[] array = IDs.Split(',');
				foreach (string selectedValue in array)
				{
					ListItem.SelectedValue = selectedValue;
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

	private void uichkNot_CheckedChanged(object sender, EventArgs e)
	{
		if (!_DisableWhenChecked)
		{
			return;
		}
		ListItem.Enabled = true;
		uibtnResetAll.Enabled = true;
		uibtnMagnifier.Enabled = true;
		uibtnAddNew.Enabled = true;
		btnInverse.Enabled = true;
		btnSelectAll.Enabled = true;
		if (uichkNot.Visible)
		{
			if (uichkNot.Checked)
			{
				ListItem.SelectedItems.Clear();
				ListItem.Enabled = false;
				uibtnResetAll.Enabled = false;
				uibtnMagnifier.Enabled = false;
				uibtnAddNew.Enabled = false;
				btnInverse.Enabled = false;
				btnSelectAll.Enabled = false;
			}
			else
			{
				ListItem.Enabled = true;
				uibtnResetAll.Enabled = true;
				uibtnMagnifier.Enabled = true;
				uibtnAddNew.Enabled = true;
				btnInverse.Enabled = true;
				btnSelectAll.Enabled = true;
			}
		}
		else
		{
			ListItem.Enabled = true;
			uibtnResetAll.Enabled = true;
			uibtnMagnifier.Enabled = true;
			uibtnAddNew.Enabled = true;
			btnInverse.Enabled = true;
			btnSelectAll.Enabled = true;
		}
	}

	public void ConfigureControl()
	{
		int num = 0;
		try
		{
			if (_WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp == enumWhichHelpForm._ShopSearchHelp)
			{
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					btnFilter.Visible = false;
					btnInverse.Visible = false;
					btnSelectAll.Visible = false;
					uibtnMagnifier.Enabled = false;
					uibtnResetAll.Enabled = false;
					uibtnAddNew.Visible = false;
				}
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
				{
					Visible = false;
				}
				else
				{
					Visible = true;
				}
				ListItem.DataSource = null;
				ListItem.DisplayMember = "Shop";
				ListItem.ValueMember = "Shop ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				dataTable.Rows.RemoveAt(0);
				if (FBREnabled)
				{
					DataTable allShopConfiguration = new ShopDAL().GetAllShopConfiguration();
					dataTable.Columns.Add("FBR Status", typeof(string));
					foreach (DataRow row in allShopConfiguration.Rows)
					{
						num = checked(num + 1);
						if (Convert.ToBoolean(Strings.Split(global::Utility.Utility.SymmetricEncryption.Decrypt(Conversions.ToString(row[1]), "f"), "-")[0]) ? true : false)
						{
							if (dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Shop ID]='", row[0]), "' "))).Length > 0)
							{
								dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Shop ID]='", row[0]), "' ")))[0]["FBR Status"] = "True";
							}
						}
						else if (dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Shop ID]='", row[0]), "' "))).Length > 0)
						{
							dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("[Shop ID]='", row[0]), "' ")))[0]["FBR Status"] = "False";
						}
					}
				}
				DataView dataView = ((OnlyActiveShops & FBREnabled) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [FBR Status]= True and closing_date is null ") : ((!OnlyActiveShops & FBREnabled) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " [FBR Status]= True and 1 = 1 ") : ((!(OnlyActiveShops & !FBREnabled)) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " 1 = 1 ") : global::Utility.Utility.GetFilterDataFromDataTable(dataTable, " closing_date is null "))));
				if (OnlyReplicatedShops & ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2)))
				{
					dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataView.ToTable(), "isreplecatedshop=" + Conversions.ToString(Value: false) + "");
				}
				if (Operators.CompareString(ShopOwnerID, string.Empty, TextCompare: false) != 0)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataView.ToTable(), "[Owner Ship] = " + ShopOwnerID);
					ListItem.DataSource = filterDataFromDataTable;
				}
				else
				{
					ListItem.DataSource = dataView.ToTable();
				}
				if (ListItem.Items.Count > 0)
				{
					ListItem.SelectedIndex = 0;
				}
			}
			uibtnMagnifier.Text = "";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(num.ToString());
			throw ex2;
		}
	}

	public void ConfigureControlForShopRegion()
	{
		try
		{
			if (_WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp != enumWhichHelpForm._ProductSearchHelp && _WhichHelp == enumWhichHelpForm._ShopSearchHelp)
			{
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					btnFilter.Visible = false;
					btnInverse.Visible = false;
					btnSelectAll.Visible = false;
					uibtnMagnifier.Enabled = false;
					uibtnResetAll.Enabled = false;
					uibtnAddNew.Visible = false;
				}
				if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
				{
					Visible = false;
				}
				else
				{
					Visible = true;
				}
				uibtnMagnifier.Visible = false;
				uibtnMagnifier.Enabled = false;
				uibtnResetAll.Enabled = false;
				uibtnResetAll.Visible = false;
				ListItem.DataSource = null;
				ListItem.DisplayMember = "Type Name";
				ListItem.ValueMember = "Shop Type ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString()]).Copy();
				dataTable.Rows.RemoveAt(0);
				if (Operators.CompareString(ShopOwnerID, string.Empty, TextCompare: false) != 0)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopTypeList.ToString()], "");
					ListItem.DataSource = filterDataFromDataTable;
				}
				else
				{
					ListItem.DataSource = dataTable;
				}
				if (ListItem.Items.Count > 0)
				{
					ListItem.SelectedIndex = 0;
				}
			}
			uibtnMagnifier.Hide();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnFilter_Click(object sender, EventArgs e)
	{
		try
		{
			frmListBoxFilter frmListBoxFilter2 = new frmListBoxFilter();
			frmListBoxFilter2.ShowInTaskbar = false;
			frmListBoxFilter2.lstSource.ListItem.DisplayMember = ListItem.DisplayMember;
			frmListBoxFilter2.lstSource.ListItem.ValueMember = ListItem.ValueMember;
			frmListBoxFilter2.lstSource.ListItem.Items.AddRange(ListItem.Items);
			frmListBoxFilter2.lstDestination.ListItem.DisplayMember = ListItem.DisplayMember;
			frmListBoxFilter2.lstDestination.ListItem.ValueMember = ListItem.ValueMember;
			if (ListItem.SelectedItems.Count > 0)
			{
				foreach (object selectedItem in ListItem.SelectedItems)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
					frmListBoxFilter2.lstSource.ListItem.SelectedItem = RuntimeHelpers.GetObjectValue(objectValue);
				}
			}
			if (frmListBoxFilter2.ShowDialog() == DialogResult.OK)
			{
				SelectItemsByIDs(frmListBoxFilter2.lstDestination.SelectedIDs);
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
