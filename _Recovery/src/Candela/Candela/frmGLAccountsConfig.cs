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
public class frmGLAccountsConfig : Form, IGeneral
{
	private enum EnumOperatingOnEntity
	{
		Supplier,
		Customer
	}

	private enum EnumSuppGrid
	{
		SNo,
		CSuppID,
		CSuppCode,
		CSuppName,
		GLSuppID,
		GLSuppCode,
		GLSuppName
	}

	private enum EnumCustGrid
	{
		SNo,
		ShopID,
		MemberID,
		ShopName,
		MemeberNo,
		MemberCNo,
		MemberCName,
		MemberGLID,
		MemberGLCode,
		MemberGLName
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("tabMapping")]
	private TabControl _tabMapping;

	[AccessedThroughProperty("TabPgSupplier")]
	private TabPage _TabPgSupplier;

	[AccessedThroughProperty("grpSupplier")]
	private GroupBox _grpSupplier;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdSupplierM")]
	private GridEX _grdSupplierM;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("btnSaveSuppMapping")]
	private Button _btnSaveSuppMapping;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("optAllSupp")]
	private RadioButton _optAllSupp;

	[AccessedThroughProperty("optMappedAccSupp")]
	private RadioButton _optMappedAccSupp;

	[AccessedThroughProperty("optUnMappedAccSupp")]
	private RadioButton _optUnMappedAccSupp;

	[AccessedThroughProperty("tabpgCustomer")]
	private TabPage _tabpgCustomer;

	[AccessedThroughProperty("grpCustomer")]
	private GroupBox _grpCustomer;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("optAllCustomers")]
	private RadioButton _optAllCustomers;

	[AccessedThroughProperty("optMappedCustomers")]
	private RadioButton _optMappedCustomers;

	[AccessedThroughProperty("optUnMappedCustomers")]
	private RadioButton _optUnMappedCustomers;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnSaveCusMapping")]
	private Button _btnSaveCusMapping;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("grdCustomerM")]
	private GridEX _grdCustomerM;

	private NameValueCollection mobjControlList;

	private Customer mobjModelCust;

	private Supplier mobjModelSupp;

	private int intPKID;

	private int intCountTran;

	internal virtual TabControl tabMapping
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabMapping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlEventHandler value2 = tabMapping_Selected;
			if (_tabMapping != null)
			{
				_tabMapping.Selected -= value2;
			}
			_tabMapping = value;
			if (_tabMapping != null)
			{
				_tabMapping.Selected += value2;
			}
		}
	}

	internal virtual TabPage TabPgSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSupplier = value;
		}
	}

	internal virtual GroupBox grpSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSupplier = value;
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

	internal virtual GridEX grdSupplierM
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSupplierM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = grdSupplierM_KeyUp;
			ColumnActionEventHandler value3 = grdSupplierM_CellUpdated;
			if (_grdSupplierM != null)
			{
				_grdSupplierM.KeyUp -= value2;
				_grdSupplierM.CellUpdated -= value3;
			}
			_grdSupplierM = value;
			if (_grdSupplierM != null)
			{
				_grdSupplierM.KeyUp += value2;
				_grdSupplierM.CellUpdated += value3;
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

	internal virtual Button btnSaveSuppMapping
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveSuppMapping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveSuppMapping_Click;
			if (_btnSaveSuppMapping != null)
			{
				_btnSaveSuppMapping.Click -= value2;
			}
			_btnSaveSuppMapping = value;
			if (_btnSaveSuppMapping != null)
			{
				_btnSaveSuppMapping.Click += value2;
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

	internal virtual RadioButton optAllSupp
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllSupp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAllSupp_CheckedChanged;
			if (_optAllSupp != null)
			{
				_optAllSupp.CheckedChanged -= value2;
			}
			_optAllSupp = value;
			if (_optAllSupp != null)
			{
				_optAllSupp.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMappedAccSupp
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMappedAccSupp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optMappedAccSupp_CheckedChanged;
			if (_optMappedAccSupp != null)
			{
				_optMappedAccSupp.CheckedChanged -= value2;
			}
			_optMappedAccSupp = value;
			if (_optMappedAccSupp != null)
			{
				_optMappedAccSupp.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optUnMappedAccSupp
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUnMappedAccSupp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optUnMappedAccSupp_CheckedChanged;
			if (_optUnMappedAccSupp != null)
			{
				_optUnMappedAccSupp.CheckedChanged -= value2;
			}
			_optUnMappedAccSupp = value;
			if (_optUnMappedAccSupp != null)
			{
				_optUnMappedAccSupp.CheckedChanged += value2;
			}
		}
	}

	internal virtual TabPage tabpgCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabpgCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabpgCustomer = value;
		}
	}

	internal virtual GroupBox grpCustomer
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpCustomer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpCustomer = value;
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

	internal virtual RadioButton optAllCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAllCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optAllCustomers_CheckedChanged;
			if (_optAllCustomers != null)
			{
				_optAllCustomers.CheckedChanged -= value2;
			}
			_optAllCustomers = value;
			if (_optAllCustomers != null)
			{
				_optAllCustomers.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optMappedCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _optMappedCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optMappedCustomers_CheckedChanged;
			if (_optMappedCustomers != null)
			{
				_optMappedCustomers.CheckedChanged -= value2;
			}
			_optMappedCustomers = value;
			if (_optMappedCustomers != null)
			{
				_optMappedCustomers.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optUnMappedCustomers
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUnMappedCustomers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optUnMappedCustomers_CheckedChanged;
			if (_optUnMappedCustomers != null)
			{
				_optUnMappedCustomers.CheckedChanged -= value2;
			}
			_optUnMappedCustomers = value;
			if (_optUnMappedCustomers != null)
			{
				_optUnMappedCustomers.CheckedChanged += value2;
			}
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

	internal virtual Button btnSaveCusMapping
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveCusMapping;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveCusMapping_Click;
			if (_btnSaveCusMapping != null)
			{
				_btnSaveCusMapping.Click -= value2;
			}
			_btnSaveCusMapping = value;
			if (_btnSaveCusMapping != null)
			{
				_btnSaveCusMapping.Click += value2;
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

	internal virtual GridEX grdCustomerM
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomerM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = grdCustomerM_KeyUp;
			ColumnActionEventHandler value3 = grdCustomerM_CellUpdated;
			if (_grdCustomerM != null)
			{
				_grdCustomerM.KeyUp -= value2;
				_grdCustomerM.CellUpdated -= value3;
			}
			_grdCustomerM = value;
			if (_grdCustomerM != null)
			{
				_grdCustomerM.KeyUp += value2;
				_grdCustomerM.CellUpdated += value3;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmGLAccountsConfig()
	{
		base.Resize += frmEmployeeType_Resize;
		base.KeyDown += frmGLAccountsConfig_KeyDown;
		base.Load += frmCustomerReceipt_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.tabMapping = new System.Windows.Forms.TabControl();
		this.TabPgSupplier = new System.Windows.Forms.TabPage();
		this.grpSupplier = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optAllSupp = new System.Windows.Forms.RadioButton();
		this.optMappedAccSupp = new System.Windows.Forms.RadioButton();
		this.optUnMappedAccSupp = new System.Windows.Forms.RadioButton();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdSupplierM = new Janus.Windows.GridEX.GridEX();
		this.btnSaveSuppMapping = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.tabpgCustomer = new System.Windows.Forms.TabPage();
		this.grpCustomer = new System.Windows.Forms.GroupBox();
		this.grdCustomerM = new Janus.Windows.GridEX.GridEX();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.optAllCustomers = new System.Windows.Forms.RadioButton();
		this.optMappedCustomers = new System.Windows.Forms.RadioButton();
		this.optUnMappedCustomers = new System.Windows.Forms.RadioButton();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.btnSaveCusMapping = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.tabMapping.SuspendLayout();
		this.TabPgSupplier.SuspendLayout();
		this.grpSupplier.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSupplierM).BeginInit();
		this.tabpgCustomer.SuspendLayout();
		this.grpCustomer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerM).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.tabMapping.Controls.Add(this.TabPgSupplier);
		this.tabMapping.Controls.Add(this.tabpgCustomer);
		System.Windows.Forms.TabControl tabControl = this.tabMapping;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.tabMapping;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.tabMapping.Name = "tabMapping";
		System.Windows.Forms.TabControl tabControl3 = this.tabMapping;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.tabMapping.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.tabMapping;
		System.Drawing.Size size = new System.Drawing.Size(1028, 552);
		tabControl4.Size = size;
		this.tabMapping.TabIndex = 2;
		this.tabMapping.TabStop = false;
		this.TabPgSupplier.Controls.Add(this.grpSupplier);
		System.Windows.Forms.TabPage tabPgSupplier = this.TabPgSupplier;
		location = new System.Drawing.Point(4, 22);
		tabPgSupplier.Location = location;
		System.Windows.Forms.TabPage tabPgSupplier2 = this.TabPgSupplier;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSupplier2.Margin = margin;
		this.TabPgSupplier.Name = "TabPgSupplier";
		System.Windows.Forms.TabPage tabPgSupplier3 = this.TabPgSupplier;
		size = new System.Drawing.Size(1020, 526);
		tabPgSupplier3.Size = size;
		this.TabPgSupplier.TabIndex = 0;
		this.TabPgSupplier.Text = "Supplier Mapping";
		this.TabPgSupplier.UseVisualStyleBackColor = true;
		this.grpSupplier.Controls.Add(this.GroupBox1);
		this.grpSupplier.Controls.Add(this.UiCtrlGridBar1);
		this.grpSupplier.Controls.Add(this.grdSupplierM);
		this.grpSupplier.Controls.Add(this.btnSaveSuppMapping);
		this.grpSupplier.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.grpSupplier;
		location = new System.Drawing.Point(5, 5);
		groupBox.Location = location;
		this.grpSupplier.Name = "grpSupplier";
		System.Windows.Forms.GroupBox groupBox2 = this.grpSupplier;
		size = new System.Drawing.Size(1009, 515);
		groupBox2.Size = size;
		this.grpSupplier.TabIndex = 9;
		this.grpSupplier.TabStop = false;
		this.grpSupplier.Text = "Supplier";
		this.GroupBox1.Controls.Add(this.optAllSupp);
		this.GroupBox1.Controls.Add(this.optMappedAccSupp);
		this.GroupBox1.Controls.Add(this.optUnMappedAccSupp);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 14);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(386, 34);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 9;
		this.GroupBox1.TabStop = false;
		this.optAllSupp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optAllSupp;
		location = new System.Drawing.Point(11, 12);
		radioButton.Location = location;
		this.optAllSupp.Name = "optAllSupp";
		System.Windows.Forms.RadioButton radioButton2 = this.optAllSupp;
		size = new System.Drawing.Size(36, 17);
		radioButton2.Size = size;
		this.optAllSupp.TabIndex = 2;
		this.optAllSupp.TabStop = true;
		this.optAllSupp.Text = "All";
		this.optAllSupp.UseVisualStyleBackColor = true;
		this.optMappedAccSupp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optMappedAccSupp;
		location = new System.Drawing.Point(94, 12);
		radioButton3.Location = location;
		this.optMappedAccSupp.Name = "optMappedAccSupp";
		System.Windows.Forms.RadioButton radioButton4 = this.optMappedAccSupp;
		size = new System.Drawing.Size(112, 17);
		radioButton4.Size = size;
		this.optMappedAccSupp.TabIndex = 1;
		this.optMappedAccSupp.TabStop = true;
		this.optMappedAccSupp.Text = "Mapped Accounts";
		this.optMappedAccSupp.UseVisualStyleBackColor = true;
		this.optUnMappedAccSupp.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optUnMappedAccSupp;
		location = new System.Drawing.Point(253, 12);
		radioButton5.Location = location;
		this.optUnMappedAccSupp.Name = "optUnMappedAccSupp";
		System.Windows.Forms.RadioButton radioButton6 = this.optUnMappedAccSupp;
		size = new System.Drawing.Size(126, 17);
		radioButton6.Size = size;
		this.optUnMappedAccSupp.TabIndex = 0;
		this.optUnMappedAccSupp.TabStop = true;
		this.optUnMappedAccSupp.Text = "UnMapped Accounts";
		this.optUnMappedAccSupp.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 54);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdSupplierM;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(876, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		gridEXLayout.LayoutString = "<GridEXLayoutData><RootTable><AllowEdit>True</AllowEdit><GridLineStyle>Solid</GridLineStyle><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdSupplierM.DesignTimeLayout = gridEXLayout;
		this.grdSupplierM.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdSupplierM.EmptyRows = true;
		this.grdSupplierM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSupplierM.GroupByBoxVisible = false;
		this.grdSupplierM.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdSupplierM;
		location = new System.Drawing.Point(6, 80);
		gridEX.Location = location;
		this.grdSupplierM.Name = "grdSupplierM";
		this.grdSupplierM.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdSupplierM;
		size = new System.Drawing.Size(871, 395);
		gridEX2.Size = size;
		this.grdSupplierM.TabIndex = 2;
		this.grdSupplierM.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdSupplierM.Tag = "";
		this.grdSupplierM.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		System.Windows.Forms.Button button = this.btnSaveSuppMapping;
		location = new System.Drawing.Point(754, 481);
		button.Location = location;
		this.btnSaveSuppMapping.Name = "btnSaveSuppMapping";
		System.Windows.Forms.Button button2 = this.btnSaveSuppMapping;
		size = new System.Drawing.Size(123, 29);
		button2.Size = size;
		this.btnSaveSuppMapping.TabIndex = 6;
		this.btnSaveSuppMapping.TabStop = false;
		this.btnSaveSuppMapping.Text = "Save Mapping";
		this.btnSaveSuppMapping.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(771, 256);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.Label1.TabIndex = 7;
		this.tabpgCustomer.Controls.Add(this.grpCustomer);
		System.Windows.Forms.TabPage tabPage = this.tabpgCustomer;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tabpgCustomer.Name = "tabpgCustomer";
		System.Windows.Forms.TabPage tabPage2 = this.tabpgCustomer;
		size = new System.Drawing.Size(1020, 526);
		tabPage2.Size = size;
		this.tabpgCustomer.TabIndex = 1;
		this.tabpgCustomer.Text = "Customer Mapping";
		this.tabpgCustomer.UseVisualStyleBackColor = true;
		this.grpCustomer.Controls.Add(this.grdCustomerM);
		this.grpCustomer.Controls.Add(this.GroupBox3);
		this.grpCustomer.Controls.Add(this.UiCtrlGridBar2);
		this.grpCustomer.Controls.Add(this.btnSaveCusMapping);
		this.grpCustomer.Controls.Add(this.Label2);
		System.Windows.Forms.GroupBox groupBox5 = this.grpCustomer;
		location = new System.Drawing.Point(6, 5);
		groupBox5.Location = location;
		this.grpCustomer.Name = "grpCustomer";
		System.Windows.Forms.GroupBox groupBox6 = this.grpCustomer;
		size = new System.Drawing.Size(1009, 516);
		groupBox6.Size = size;
		this.grpCustomer.TabIndex = 10;
		this.grpCustomer.TabStop = false;
		this.grpCustomer.Text = "Customer";
		gridEXLayout2.LayoutString = "<GridEXLayoutData><RootTable><AllowEdit>True</AllowEdit><GridLineStyle>Solid</GridLineStyle><GroupCondition /></RootTable></GridEXLayoutData>";
		this.grdCustomerM.DesignTimeLayout = gridEXLayout2;
		this.grdCustomerM.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCustomerM.EmptyRows = true;
		this.grdCustomerM.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdCustomerM.GroupByBoxVisible = false;
		this.grdCustomerM.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdCustomerM;
		location = new System.Drawing.Point(1, 82);
		gridEX3.Location = location;
		this.grdCustomerM.Name = "grdCustomerM";
		this.grdCustomerM.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdCustomerM;
		size = new System.Drawing.Size(871, 395);
		gridEX4.Size = size;
		this.grdCustomerM.TabIndex = 10;
		this.grdCustomerM.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCustomerM.Tag = "";
		this.grdCustomerM.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox3.Controls.Add(this.optAllCustomers);
		this.GroupBox3.Controls.Add(this.optMappedCustomers);
		this.GroupBox3.Controls.Add(this.optUnMappedCustomers);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(6, 12);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(385, 34);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.optAllCustomers.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton7 = this.optAllCustomers;
		location = new System.Drawing.Point(12, 13);
		radioButton7.Location = location;
		this.optAllCustomers.Name = "optAllCustomers";
		System.Windows.Forms.RadioButton radioButton8 = this.optAllCustomers;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.optAllCustomers.TabIndex = 2;
		this.optAllCustomers.TabStop = true;
		this.optAllCustomers.Text = "All";
		this.optAllCustomers.UseVisualStyleBackColor = true;
		this.optMappedCustomers.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton9 = this.optMappedCustomers;
		location = new System.Drawing.Point(93, 13);
		radioButton9.Location = location;
		this.optMappedCustomers.Name = "optMappedCustomers";
		System.Windows.Forms.RadioButton radioButton10 = this.optMappedCustomers;
		size = new System.Drawing.Size(112, 17);
		radioButton10.Size = size;
		this.optMappedCustomers.TabIndex = 1;
		this.optMappedCustomers.TabStop = true;
		this.optMappedCustomers.Text = "Mapped Accounts";
		this.optMappedCustomers.UseVisualStyleBackColor = true;
		this.optUnMappedCustomers.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton11 = this.optUnMappedCustomers;
		location = new System.Drawing.Point(250, 13);
		radioButton11.Location = location;
		this.optUnMappedCustomers.Name = "optUnMappedCustomers";
		System.Windows.Forms.RadioButton radioButton12 = this.optUnMappedCustomers;
		size = new System.Drawing.Size(126, 17);
		radioButton12.Size = size;
		this.optUnMappedCustomers.TabIndex = 0;
		this.optUnMappedCustomers.TabStop = true;
		this.optUnMappedCustomers.Text = "UnMapped Accounts";
		this.optUnMappedCustomers.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(0, 52);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdCustomerM;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(877, 26);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 8;
		System.Windows.Forms.Button button3 = this.btnSaveCusMapping;
		location = new System.Drawing.Point(754, 481);
		button3.Location = location;
		this.btnSaveCusMapping.Name = "btnSaveCusMapping";
		System.Windows.Forms.Button button4 = this.btnSaveCusMapping;
		size = new System.Drawing.Size(123, 29);
		button4.Size = size;
		this.btnSaveCusMapping.TabIndex = 6;
		this.btnSaveCusMapping.TabStop = false;
		this.btnSaveCusMapping.Text = "Save Mapping";
		this.btnSaveCusMapping.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(771, 256);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(0, 13);
		label4.Size = size;
		this.Label2.TabIndex = 7;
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
		this.Panel1.TabIndex = 11;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.tabMapping);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmGLAccountsConfig";
		this.Text = "GL Accounts Configuration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.tabMapping.ResumeLayout(false);
		this.TabPgSupplier.ResumeLayout(false);
		this.grpSupplier.ResumeLayout(false);
		this.grpSupplier.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSupplierM).EndInit();
		this.tabpgCustomer.ResumeLayout(false);
		this.grpCustomer.ResumeLayout(false);
		this.grpCustomer.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerM).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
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

	public void ApplySupplierGridSettings(string Condition = "")
	{
		try
		{
			grdSupplierM.RootTable.Columns[1].Visible = false;
			grdSupplierM.RootTable.Columns[4].Visible = false;
			grdSupplierM.RootTable.Columns[2].Visible = false;
			grdSupplierM.RootTable.Columns[0].Width = 40;
			grdSupplierM.RootTable.Columns[2].Width = 120;
			grdSupplierM.RootTable.Columns[3].Width = 340;
			grdSupplierM.RootTable.Columns[5].Width = 120;
			grdSupplierM.RootTable.Columns[6].Width = 360;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSupplierM", grdSupplierM);
			grdSupplierM.AllowEdit = InheritableBoolean.True;
			grdSupplierM.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdSupplierM.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdSupplierM.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdSupplierM.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdSupplierM.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdSupplierM.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdSupplierM.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdSupplierM.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdSupplierM.RootTable.Columns[5].InputMask = "99-999-999-99999";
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
		//ILSpy generated this explicit interface implementation from .override directive in ApplySupplierGridSettings
		this.ApplySupplierGridSettings(Condition);
	}

	public void ApplyCustomerGridSettings(string Condition = "")
	{
		try
		{
			grdCustomerM.RootTable.Columns[1].Visible = false;
			grdCustomerM.RootTable.Columns[2].Visible = false;
			grdCustomerM.RootTable.Columns[7].Visible = false;
			grdCustomerM.RootTable.Columns[5].Visible = false;
			grdCustomerM.ShowErrors = false;
			grdCustomerM.RootTable.Columns[0].Width = 30;
			grdCustomerM.RootTable.Columns[3].Width = 90;
			grdCustomerM.RootTable.Columns[6].Width = 250;
			grdCustomerM.RootTable.Columns[9].Width = 260;
			grdCustomerM.RootTable.Columns[4].Width = 110;
			grdCustomerM.RootTable.Columns[8].Width = 120;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdCustomerM", grdCustomerM);
			grdCustomerM.AllowEdit = InheritableBoolean.True;
			grdCustomerM.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdCustomerM.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdCustomerM.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdCustomerM.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdCustomerM.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdCustomerM.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdCustomerM.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdCustomerM.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdCustomerM.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdCustomerM.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdCustomerM.RootTable.Columns[9].FilterEditType = FilterEditType.TextBox;
			grdCustomerM.RootTable.Columns[8].InputMask = "99-999-999-99999";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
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
		checked
		{
			try
			{
				intCountTran = 0;
				if (Conversions.ToDouble(Condition) == 0.0)
				{
					mobjModelSupp = new Supplier();
					DataTable changes = ((DataTable)grdSupplierM.DataSource).GetChanges(DataRowState.Modified);
					if (changes == null)
					{
						return;
					}
					Supplier supplier = mobjModelSupp;
					foreach (DataRow row in changes.Rows)
					{
						Application.DoEvents();
						SuppAcList suppAcList = new SuppAcList();
						SuppAcList suppAcList2 = suppAcList;
						intCountTran++;
						suppAcList2.SuppCandelaID = Conversions.ToInteger(row[1].ToString());
						if (Conversion.Val(row[4].ToString()) == 0.0)
						{
							suppAcList2.SuppGLID = 0;
						}
						else
						{
							suppAcList2.SuppGLID = Conversions.ToInteger(row[4].ToString());
						}
						suppAcList2 = null;
						supplier.SuppList.Add(suppAcList);
					}
					supplier = null;
				}
				else
				{
					if (Conversions.ToDouble(Condition) != 1.0)
					{
						return;
					}
					mobjModelCust = new Customer();
					DataTable changes2 = ((DataTable)grdCustomerM.DataSource).GetChanges(DataRowState.Modified);
					if (changes2 == null)
					{
						return;
					}
					Customer customer = mobjModelCust;
					foreach (DataRow row2 in changes2.Rows)
					{
						Application.DoEvents();
						CustAccList custAccList = new CustAccList();
						CustAccList custAccList2 = custAccList;
						intCountTran++;
						custAccList2.CustCID = Conversions.ToInteger(row2[2].ToString());
						custAccList2.CustCNo = row2[5].ToString();
						custAccList2.CustCShopID = Conversions.ToInteger(row2[1].ToString());
						if (Conversion.Val(row2[7].ToString()) == 0.0)
						{
							custAccList2.CustGLID = 0;
						}
						else
						{
							custAccList2.CustGLID = Conversions.ToInteger(row2[7].ToString());
						}
						custAccList2 = null;
						customer.CustList.Add(custAccList);
					}
					customer = null;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		string whereClause = string.Empty;
		try
		{
			if (Conversions.ToDouble(Condition) == 0.0)
			{
				if (optAllSupp.Checked)
				{
					whereClause = "";
				}
				else if (optMappedAccSupp.Checked)
				{
					whereClause = " where gl_acc_supplier is not null and gl_acc_supplier <> 0";
				}
				else if (optUnMappedAccSupp.Checked)
				{
					whereClause = " where gl_acc_supplier is null or gl_acc_supplier=0 ";
				}
				DataTable listOfSuppliers = new GLAccountsConfigDAL().GetListOfSuppliers(whereClause);
				grdSupplierM.DataSource = listOfSuppliers;
				grdSupplierM.RetrieveStructure();
				ApplySupplierGridSettings();
				ModUtlGlobalFunctions.AddEmployeeTypeListToHashTable();
			}
			else if (Conversions.ToDouble(Condition) == 1.0)
			{
				if (optAllCustomers.Checked)
				{
					whereClause = "";
				}
				else if (optMappedCustomers.Checked)
				{
					whereClause = " where tblMemberInfo.gl_acc_member  is not null and tblmemberinfo.gl_acc_member <> 0";
				}
				else if (optUnMappedCustomers.Checked)
				{
					whereClause = " where tblMemberInfo.gl_acc_member  is null or tblmemberinfo.gl_acc_member=0";
				}
				DataTable listOfCustomers = new GLAccountsConfigDAL().GetListOfCustomers(whereClause);
				grdCustomerM.DataSource = listOfCustomers;
				grdCustomerM.RetrieveStructure();
				ApplyCustomerGridSettings();
				ModUtlGlobalFunctions.AddEmployeeTypeListToHashTable();
			}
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
		bool flag = false;
		try
		{
			bool result = default(bool);
			return result;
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
			if (Conversions.ToDouble(Condition) == 0.0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
					Application.DoEvents();
					FillModel(Condition);
					Application.DoEvents();
					if (intCountTran > 0 && !new GLAccountsConfigDAL().SaveSuppMapping(mobjModelSupp))
					{
					}
				}
			}
			else if (Conversions.ToDouble(Condition) == 1.0)
			{
				DialogResult dialogResult2 = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult2 == DialogResult.Yes)
				{
					Application.DoEvents();
					ModUtlGlobalFunctions.ShowProgressBar(ModUtlGlobalFunctions.GetMessageString("gMsgSavingRecInfo"), this);
					Application.DoEvents();
					FillModel(Condition);
					Application.DoEvents();
					if (intCountTran > 0 && !new GLAccountsConfigDAL().SaveCustMapping(mobjModelCust))
					{
					}
				}
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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

	private void SetNavigation()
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

	private void frmGLAccountsConfig_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (!(e.Control & (e.KeyCode == Keys.S)) && !(e.Control & (e.KeyCode == Keys.U)) && !(e.Control & (e.KeyCode == Keys.D)) && !(e.Control & (e.KeyCode == Keys.N)) && !(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmEmployeeType_Resize(object sender, EventArgs e)
	{
	}

	private void frmCustomerReceipt_Load(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f"), "1", TextCompare: false) != 0)
			{
				btnSaveCusMapping.Enabled = false;
				btnSaveSuppMapping.Enabled = false;
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			optAllSupp.Checked = true;
			GetAllRecords(Conversions.ToString(0));
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
	}

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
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

	private void grdSupplierM_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column == null || e.Column.Index != 5 || grdSupplierM.GetValue(5) == null || 1 == 0)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdSupplierM.GetValue(5).ToString(), "", TextCompare: false) != 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = new GLAccountsConfigDAL().GetDetailofAccCode(grdSupplierM.GetValue(5).ToString());
				if (dataTable.Rows.Count > 0)
				{
					grdSupplierM.SetValue(4, dataTable.Rows[0]["COA Dtl ID"].ToString());
					grdSupplierM.SetValue(5, dataTable.Rows[0]["Dtl Code"].ToString());
					grdSupplierM.SetValue(6, dataTable.Rows[0]["Dtl Title"].ToString());
				}
				else
				{
					grdSupplierM.SetValue(4, 0);
					grdSupplierM.SetValue(5, string.Empty);
					grdSupplierM.SetValue(6, string.Empty);
				}
			}
			else
			{
				grdSupplierM.SetValue(4, 0);
				grdSupplierM.SetValue(5, string.Empty);
				grdSupplierM.SetValue(6, string.Empty);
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

	private void grdSupplierM_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyData == Keys.F1 && (grdSupplierM.GetRow().RowType == RowType.TotalRow || grdSupplierM.Col != 5))
			{
				return;
			}
			uiCtrlGLAccount uiCtrlGLAccount2 = new uiCtrlGLAccount();
			if (e.KeyData == Keys.F1)
			{
				frmAccountHelp frmAccountHelp2 = new frmAccountHelp();
				frmAccountHelp2.ShowDialog();
				if (frmAccountHelp2.Tag != null)
				{
					grdSupplierM.SetValue(4, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[0].Value));
					grdSupplierM.SetValue(5, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[2].Value));
					grdSupplierM.SetValue(6, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[3].Value));
				}
				frmAccountHelp2 = null;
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

	private void btnSaveSuppMapping_Click(object sender, EventArgs e)
	{
		try
		{
			Save(Conversions.ToString(0));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tabMapping_Selected(object sender, TabControlEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 0)
			{
				GetAllRecords(Conversions.ToString(0));
			}
			else if (e.TabPageIndex == 1)
			{
				optAllCustomers.Checked = true;
				GetAllRecords(Conversions.ToString(1));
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

	private void grdCustomerM_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column == null || e.Column.Index != 8 || grdCustomerM.GetValue(8) == null || 1 == 0)
			{
				return;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdCustomerM.GetValue(8).ToString(), "", TextCompare: false) != 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = new GLAccountsConfigDAL().GetDetailofAccCode(grdCustomerM.GetValue(8).ToString());
				if (dataTable.Rows.Count > 0)
				{
					grdCustomerM.SetValue(7, dataTable.Rows[0]["COA Dtl ID"].ToString());
					grdCustomerM.SetValue(8, dataTable.Rows[0]["Dtl Code"].ToString());
					grdCustomerM.SetValue(9, dataTable.Rows[0]["Dtl Title"].ToString());
				}
				else
				{
					grdCustomerM.SetValue(7, 0);
					grdCustomerM.SetValue(8, string.Empty);
					grdCustomerM.SetValue(9, string.Empty);
				}
			}
			else
			{
				grdCustomerM.Refetch();
				grdCustomerM.SetValue(7, 0);
				grdCustomerM.SetValue(8, string.Empty);
				grdCustomerM.SetValue(9, string.Empty);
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

	private void grdCustomerM_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyData == Keys.F1 && (grdCustomerM.GetRow().RowType == RowType.TotalRow || grdCustomerM.Col != 8))
			{
				return;
			}
			uiCtrlGLAccount uiCtrlGLAccount2 = new uiCtrlGLAccount();
			if (e.KeyData == Keys.F1)
			{
				frmAccountHelp frmAccountHelp2 = new frmAccountHelp();
				frmAccountHelp2.ShowDialog();
				if (frmAccountHelp2.Tag != null)
				{
					grdCustomerM.SetValue(7, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[0].Value));
					grdCustomerM.SetValue(8, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[2].Value));
					grdCustomerM.SetValue(9, RuntimeHelpers.GetObjectValue(((GridEXRow)frmAccountHelp2.Tag).Cells[3].Value));
				}
				frmAccountHelp2 = null;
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

	private void btnSaveCusMapping_Click(object sender, EventArgs e)
	{
		try
		{
			Save(Conversions.ToString(1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optAllCustomers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords(Conversions.ToString(1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optAllSupp_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords(Conversions.ToString(0));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optMappedAccSupp_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords(Conversions.ToString(0));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optMappedCustomers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords(Conversions.ToString(1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optUnMappedAccSupp_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords(Conversions.ToString(0));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void optUnMappedCustomers_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			GetAllRecords(Conversions.ToString(1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
}
