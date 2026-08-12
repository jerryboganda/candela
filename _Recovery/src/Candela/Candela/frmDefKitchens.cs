using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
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
public class frmDefKitchens : Form, IGeneral
{
	private enum EnumGridKitchen
	{
		KitchenID,
		KitchenCode,
		KitchenName,
		IsActive,
		SortOrder,
		Printer,
		NoOfCopies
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

	[AccessedThroughProperty("TabKitchen")]
	private TabControl _TabKitchen;

	[AccessedThroughProperty("tabpgKitchen")]
	private TabPage _tabpgKitchen;

	[AccessedThroughProperty("tabpgRecords")]
	private TabPage _tabpgRecords;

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

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("chkActive")]
	private CheckBox _chkActive;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdDetail")]
	private GridEX _grdDetail;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("gridBarDetail")]
	private uiCtrlGridBar _gridBarDetail;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("chlHold")]
	private CheckBox _chlHold;

	[AccessedThroughProperty("cmbPrinter")]
	private ComboBox _cmbPrinter;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("gridbarMaster")]
	private uiCtrlGridBar _gridbarMaster;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("NoOfCopies")]
	private TextBox _NoOfCopies;

	[AccessedThroughProperty("NoOfCopiesLabel")]
	private Label _NoOfCopiesLabel;

	private NameValueCollection mobjControlList;

	private Kitchens mobjModel;

	private int intPkId;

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

	internal virtual TabControl TabKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabKitchen = value;
		}
	}

	internal virtual TabPage tabpgKitchen
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgKitchen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgKitchen = value;
		}
	}

	internal virtual TabPage tabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgRecords = value;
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

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
		}
	}

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual TextBox txtSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSortOrder = value;
		}
	}

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual CheckBox chkActive
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActive;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActive = value;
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

	internal virtual ComboBox cmbPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPrinter = value;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
				_grdAllRecords.SelectionChanged += value3;
			}
		}
	}

	internal virtual TextBox NoOfCopies
	{
		[DebuggerNonUserCode]
		get
		{
			return _NoOfCopies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = NoOfCopies_KeyDown;
			if (_NoOfCopies != null)
			{
				_NoOfCopies.KeyDown -= value2;
			}
			_NoOfCopies = value;
			if (_NoOfCopies != null)
			{
				_NoOfCopies.KeyDown += value2;
			}
		}
	}

	internal virtual Label NoOfCopiesLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _NoOfCopiesLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NoOfCopiesLabel = value;
		}
	}

	[DebuggerNonUserCode]
	public frmDefKitchens()
	{
		base.KeyDown += frmDefKitchens_KeyDown;
		base.Load += frmDefKitchens_Load;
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
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TabKitchen = new System.Windows.Forms.TabControl();
		this.tabpgKitchen = new System.Windows.Forms.TabPage();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.chlHold = new System.Windows.Forms.CheckBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.gridBarDetail = new Candela.uiCtrlGridBar();
		this.grdDetail = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.NoOfCopiesLabel = new System.Windows.Forms.Label();
		this.NoOfCopies = new System.Windows.Forms.TextBox();
		this.cmbPrinter = new System.Windows.Forms.ComboBox();
		this.chkActive = new System.Windows.Forms.CheckBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.tabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.gridbarMaster = new Candela.uiCtrlGridBar();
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
		this.TabKitchen.SuspendLayout();
		this.tabpgKitchen.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDetail).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.tabpgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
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
		this.TabKitchen.Controls.Add(this.tabpgKitchen);
		this.TabKitchen.Controls.Add(this.tabpgRecords);
		System.Windows.Forms.TabControl tabKitchen = this.TabKitchen;
		location = new System.Drawing.Point(1, 1);
		tabKitchen.Location = location;
		this.TabKitchen.Name = "TabKitchen";
		this.TabKitchen.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabKitchen2 = this.TabKitchen;
		size = new System.Drawing.Size(1028, 555);
		tabKitchen2.Size = size;
		this.TabKitchen.TabIndex = 0;
		this.tabpgKitchen.Controls.Add(this.GroupBox4);
		this.tabpgKitchen.Controls.Add(this.GroupBox3);
		this.tabpgKitchen.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.tabpgKitchen;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgKitchen.Name = "tabpgKitchen";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgKitchen;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.tabpgKitchen;
		size = new System.Drawing.Size(1020, 529);
		tabPage3.Size = size;
		this.tabpgKitchen.TabIndex = 0;
		this.tabpgKitchen.Text = "Kitchen";
		this.tabpgKitchen.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.chlHold);
		this.GroupBox4.Controls.Add(this.lblProduct);
		this.GroupBox4.Controls.Add(this.UiCtrlProductCode1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(7, 165);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(1010, 43);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 2;
		this.GroupBox4.TabStop = false;
		this.chlHold.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chlHold;
		location = new System.Drawing.Point(281, 18);
		checkBox.Location = location;
		this.chlHold.Name = "chlHold";
		System.Windows.Forms.CheckBox checkBox2 = this.chlHold;
		size = new System.Drawing.Size(48, 17);
		checkBox2.Size = size;
		this.chlHold.TabIndex = 6;
		this.chlHold.Text = "Hold";
		this.chlHold.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblProduct;
		location = new System.Drawing.Point(6, 17);
		label.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label2 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblProduct.TabIndex = 17;
		this.lblProduct.Text = "Select Product";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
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
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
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
		location = new System.Drawing.Point(112, 15);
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
		this.UiCtrlProductCode1.TabIndex = 5;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.gridBarDetail);
		this.GroupBox3.Controls.Add(this.grdDetail);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 214);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 309);
		groupBox6.Size = size;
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
		size = new System.Drawing.Size(1002, 253);
		gridEX2.Size = size;
		this.grdDetail.TabIndex = 7;
		this.grdDetail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDetail.Tag = "NotSearchScreen";
		this.grdDetail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.NoOfCopiesLabel);
		this.GroupBox1.Controls.Add(this.NoOfCopies);
		this.GroupBox1.Controls.Add(this.cmbPrinter);
		this.GroupBox1.Controls.Add(this.chkActive);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtSortOrder);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblName);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(7, 6);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 153);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label noOfCopiesLabel = this.NoOfCopiesLabel;
		location = new System.Drawing.Point(9, 125);
		noOfCopiesLabel.Location = location;
		this.NoOfCopiesLabel.Name = "NoOfCopiesLabel";
		System.Windows.Forms.Label noOfCopiesLabel2 = this.NoOfCopiesLabel;
		size = new System.Drawing.Size(100, 15);
		noOfCopiesLabel2.Size = size;
		this.NoOfCopiesLabel.TabIndex = 18;
		this.NoOfCopiesLabel.Text = "No. Of Copies";
		System.Windows.Forms.TextBox noOfCopies = this.NoOfCopies;
		location = new System.Drawing.Point(112, 122);
		noOfCopies.Location = location;
		this.NoOfCopies.Name = "NoOfCopies";
		System.Windows.Forms.TextBox noOfCopies2 = this.NoOfCopies;
		size = new System.Drawing.Size(103, 20);
		noOfCopies2.Size = size;
		this.NoOfCopies.TabIndex = 17;
		this.cmbPrinter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbPrinter;
		location = new System.Drawing.Point(112, 96);
		comboBox.Location = location;
		this.cmbPrinter.Name = "cmbPrinter";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPrinter;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cmbPrinter.TabIndex = 3;
		this.chkActive.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkActive;
		location = new System.Drawing.Point(346, 99);
		checkBox3.Location = location;
		this.chkActive.Name = "chkActive";
		System.Windows.Forms.CheckBox checkBox4 = this.chkActive;
		size = new System.Drawing.Size(67, 17);
		checkBox4.Size = size;
		this.chkActive.TabIndex = 4;
		this.chkActive.Text = "Is Active";
		this.chkActive.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblComments;
		location = new System.Drawing.Point(6, 97);
		label3.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label4 = this.lblComments;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblComments.TabIndex = 16;
		this.lblComments.Text = "Printer";
		System.Windows.Forms.Label label5 = this.lblSortOrder;
		location = new System.Drawing.Point(6, 72);
		label5.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label6 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblSortOrder.TabIndex = 15;
		this.lblSortOrder.Text = "Sort Order";
		System.Windows.Forms.Label label7 = this.lblCode;
		location = new System.Drawing.Point(6, 44);
		label7.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label8 = this.lblCode;
		size = new System.Drawing.Size(100, 15);
		label8.Size = size;
		this.lblCode.TabIndex = 14;
		this.lblCode.Text = "Code";
		System.Windows.Forms.TextBox textBox = this.txtSortOrder;
		location = new System.Drawing.Point(112, 69);
		textBox.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox2 = this.txtSortOrder;
		size = new System.Drawing.Size(103, 20);
		textBox2.Size = size;
		this.txtSortOrder.TabIndex = 2;
		this.txtSortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtCode;
		location = new System.Drawing.Point(112, 41);
		textBox3.Location = location;
		this.txtCode.MaxLength = 500;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox4 = this.txtCode;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtCode.TabIndex = 1;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtName;
		location = new System.Drawing.Point(112, 13);
		textBox5.Location = location;
		this.txtName.MaxLength = 500;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox6 = this.txtName;
		size = new System.Drawing.Size(212, 20);
		textBox6.Size = size;
		this.txtName.TabIndex = 0;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblName;
		location = new System.Drawing.Point(6, 16);
		label9.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label10 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label10.Size = size;
		this.lblName.TabIndex = 9;
		this.lblName.Text = "Name";
		this.tabpgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage4 = this.tabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabpgRecords.Name = "tabpgRecords";
		System.Windows.Forms.TabPage tabPage5 = this.tabpgRecords;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.tabpgRecords;
		size = new System.Drawing.Size(1020, 529);
		tabPage6.Size = size;
		this.tabpgRecords.TabIndex = 1;
		this.tabpgRecords.Text = "Records";
		this.tabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.gridbarMaster);
		this.GroupBox5.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox5;
		location = new System.Drawing.Point(7, 6);
		groupBox9.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox5;
		size = new System.Drawing.Size(1007, 517);
		groupBox10.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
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
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(2, 50);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(1002, 461);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		size = new System.Drawing.Size(1029, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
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
		location = new System.Drawing.Point(565, 0);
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
		location = new System.Drawing.Point(511, 0);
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
		location = new System.Drawing.Point(457, 0);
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
		location = new System.Drawing.Point(403, 0);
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
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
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
		this.Controls.Add(this.TabKitchen);
		this.KeyPreview = true;
		this.Name = "frmDefKitchens";
		this.Text = "Kitchen Configuration";
		this.TabKitchen.ResumeLayout(false);
		this.tabpgKitchen.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDetail).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.tabpgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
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

	private void frmDefKitchens_KeyDown(object sender, KeyEventArgs e)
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
			TabKitchen.SelectedTab = tabpgKitchen;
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
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), " ", grdAllRecords.GetValue(1).ToString()));
					txtSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(4).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(4).ToString()))));
					cmbPrinter.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(5).ToString()), " ", grdAllRecords.GetValue(5).ToString()));
					NoOfCopies.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(6).ToString()), " ", grdAllRecords.GetValue(6).ToString()));
					try
					{
						chkActive.Checked = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), false, grdAllRecords.GetValue(3).ToString()));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						chkActive.Checked = false;
						ProjectData.ClearProjectError();
					}
					grdDetail.DataSource = new KitchenDAL().GetDetail(intPkId);
					grdDetail.RetrieveStructure();
					ApplyDetailGridSettings();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void frmDefKitchens_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ActiveControl = txtName;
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
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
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
			grdDetail.RootTable.Columns[0].Visible = false;
			grdDetail.RootTable.Columns[0].FormatString = string.Empty;
			grdDetail.RootTable.Columns[1].Visible = false;
			grdDetail.RootTable.Columns[1].FormatString = string.Empty;
			grdDetail.RootTable.Columns[2].Visible = false;
			grdDetail.RootTable.Columns[2].FormatString = string.Empty;
			grdDetail.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdDetail.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdDetail.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
			grdDetail.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			try
			{
				grdDetail.RootTable.Columns[7].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			grdDetail.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdDetail.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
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
			txtName.Enabled = true;
			txtCode.Enabled = true;
			txtSortOrder.Enabled = true;
			cmbPrinter.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				txtName.Text = "";
				txtCode.Text = "";
				txtSortOrder.Text = "";
				cmbPrinter.Text = "";
				txtName.Enabled = false;
				txtCode.Enabled = false;
				txtSortOrder.Enabled = false;
				cmbPrinter.Enabled = false;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new KitchenDAL().Delete(mobjModel))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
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
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
		checked
		{
			try
			{
				int num = PrinterSettings.InstalledPrinters.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					cmbPrinter.Items.Add(PrinterSettings.InstalledPrinters[num2].ToString());
					num2++;
				}
				object instance = new PrinterSettings();
				cmbPrinter.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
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
			mobjModel = new Kitchens();
			Kitchens kitchens = mobjModel;
			kitchens.KitchenId = intPkId;
			kitchens.KitchenName = txtName.Text.Trim().Replace("'", "''");
			kitchens.KitchenCode = txtCode.Text.Trim().Replace("'", "''");
			kitchens.IsActive = chkActive.Checked;
			kitchens.NoOfCopiesForKitchen = checked((int)Math.Round(Conversion.Val(NoOfCopies.Text)));
			try
			{
				kitchens.SortOrder = Conversions.ToInteger(txtSortOrder.Text.Trim());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				kitchens.SortOrder = 0;
				ProjectData.ClearProjectError();
			}
			kitchens.PrinterName = cmbPrinter.Text.Trim().Replace("'", "''");
			kitchens.ActivityLog = new ActivityLog();
			kitchens.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			kitchens.ActivityLog.ScreenTitle = "Kitchen Definition";
			kitchens.ActivityLog.LogGroup = "Utilities > Restaurant Configurations";
			kitchens.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			DataTable dataTable = (DataTable)grdDetail.DataSource;
			dataTable.AcceptChanges();
			kitchens.KitchenItems = new List<KitchenItems>();
			foreach (DataRow row in dataTable.Rows)
			{
				KitchenItems kitchenItems = new KitchenItems();
				kitchenItems.KitchenItemId = Conversions.ToInteger(row[0]);
				kitchenItems.KitchenId = intPkId;
				kitchenItems.ItemId = Conversions.ToInteger(row[2]);
				kitchenItems.IsActive = Conversions.ToBoolean(row[5]);
				try
				{
					kitchenItems.SortOrder = Conversions.ToInteger(row[6]);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					kitchenItems.SortOrder = 0;
					ProjectData.ClearProjectError();
				}
				kitchenItems.ActivityLog = kitchens.ActivityLog;
				kitchens.KitchenItems.Add(kitchenItems);
			}
			kitchens = null;
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			throw ex6;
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
			DataTable all = new KitchenDAL().GetAll();
			grdAllRecords.DataSource = all;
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
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
					txtName.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtCode.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					txtSortOrder.Text = Conversions.ToString(0);
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSortOrder.Text.Trim(), string.Empty, TextCompare: false) != 0) & !Versioned.IsNumeric(txtSortOrder.Text.Trim()))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgWrongInput"));
					txtSortOrder.Focus();
					return false;
				}
			}
			FillModel();
			if ((Mode == global::Utility.Utility.EnumDataMode.Edit) | (Mode == global::Utility.Utility.EnumDataMode.New))
			{
				new KitchenDAL().IsValidateForSave(mobjModel);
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
			intPkId = 0;
			txtName.Text = string.Empty;
			txtCode.Text = string.Empty;
			NoOfCopies.Text = "1";
			txtSortOrder.Text = Conversions.ToString(0);
			txtName.Focus();
			grdDetail.DataSource = new KitchenDAL().GetDetail(0);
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
				if (dialogResult == DialogResult.Yes && new KitchenDAL().Add(mobjModel))
				{
					GetAllRecords();
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				MessageBox.Show(ex2.Message);
				txtName.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
			{
				MessageBox.Show(ex2.Message);
				txtCode.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
				{
					throw ex2;
				}
				txtName.Focus();
			}
			ProjectData.ClearProjectError();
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new KitchenDAL().Update(mobjModel))
					{
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.KitchenId, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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
			DataTable dataTable = (DataTable)grdDetail.DataSource;
			if (dataTable.Rows.Count == 0)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = 0;
				dataRow[1] = 0;
				dataRow[2] = sender.ProductItemID;
				dataRow[3] = sender.ProductCode;
				dataRow[4] = sender.ProductName;
				dataRow[6] = 0;
				dataRow[5] = true;
				dataTable.Rows.Add(dataRow);
			}
			else
			{
				DataRow[] array = dataTable.Select("ItemID = " + Conversions.ToString(sender.ProductItemID));
				if (array.Length == 0)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2[0] = 0;
					dataRow2[1] = 0;
					dataRow2[2] = sender.ProductItemID;
					dataRow2[3] = sender.ProductCode;
					dataRow2[4] = sender.ProductName;
					dataRow2[6] = 0;
					dataRow2[5] = true;
					dataTable.Rows.Add(dataRow2);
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

	private void NoOfCopies_KeyDown(object sender, KeyEventArgs e)
	{
		if (!((e.KeyCode == Keys.Back) | ((e.KeyValue >= 96) & (e.KeyValue <= 105)) | ((e.KeyValue >= 48) & (e.KeyValue <= 57)) | ((e.KeyValue >= 35) & (e.KeyValue <= 40))))
		{
			e.Handled = true;
			e.SuppressKeyPress = true;
		}
	}
}
