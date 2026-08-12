using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCheckGLIntegration : Form, IGeneral
{
	public enum EnumGrid
	{
		GLIntegration,
		Status,
		Resolve
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabGLIntegration")]
	private TabControl _TabGLIntegration;

	[AccessedThroughProperty("TabPgGLIntegration")]
	private TabPage _TabPgGLIntegration;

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

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstGLIntegratedShops")]
	private uiListControl _lstGLIntegratedShops;

	[AccessedThroughProperty("lstGLNonIntegratedShops")]
	private uiListControl _lstGLNonIntegratedShops;

	[AccessedThroughProperty("TabPgeGRNDiagnose")]
	private TabPage _TabPgeGRNDiagnose;

	[AccessedThroughProperty("grpDiagnoseGRN")]
	private GroupBox _grpDiagnoseGRN;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdDiagnoseGRN")]
	private GridEX _grdDiagnoseGRN;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lblGRNInvoiceNo")]
	private Label _lblGRNInvoiceNo;

	[AccessedThroughProperty("btnDiagnoseGRN")]
	private Button _btnDiagnoseGRN;

	[AccessedThroughProperty("txtGRNInvoiceNo")]
	private TextBox _txtGRNInvoiceNo;

	[AccessedThroughProperty("lblShops")]
	private Label _lblShops;

	[AccessedThroughProperty("cmbShops")]
	private ComboBox _cmbShops;

	[AccessedThroughProperty("btnCheckGLIntegration")]
	private Button _btnCheckGLIntegration;

	private NameValueCollection mobjControlList;

	private CheckGLIntegratoinDAL objDAL;

	private DataTable dtShop;

	private DataSet ds;

	private string[] strIntegratedShopIDs;

	private string[] strIntegratedShopNames;

	internal virtual TabControl TabGLIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGLIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabGLIntegration = value;
		}
	}

	internal virtual TabPage TabPgGLIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgGLIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgGLIntegration = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.SelectionChanged += value3;
			}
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

	internal virtual uiListControl lstGLIntegratedShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstGLIntegratedShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstGLIntegratedShops = value;
		}
	}

	internal virtual uiListControl lstGLNonIntegratedShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstGLNonIntegratedShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstGLNonIntegratedShops = value;
		}
	}

	internal virtual TabPage TabPgeGRNDiagnose
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgeGRNDiagnose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgeGRNDiagnose = value;
		}
	}

	internal virtual GroupBox grpDiagnoseGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpDiagnoseGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpDiagnoseGRN = value;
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

	internal virtual GridEX grdDiagnoseGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdDiagnoseGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdDiagnoseGRN = value;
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

	internal virtual Label lblGRNInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGRNInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGRNInvoiceNo = value;
		}
	}

	internal virtual Button btnDiagnoseGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDiagnoseGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDiagnoseGRN_Click;
			if (_btnDiagnoseGRN != null)
			{
				_btnDiagnoseGRN.Click -= value2;
			}
			_btnDiagnoseGRN = value;
			if (_btnDiagnoseGRN != null)
			{
				_btnDiagnoseGRN.Click += value2;
			}
		}
	}

	internal virtual TextBox txtGRNInvoiceNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGRNInvoiceNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtGRNInvoiceNo_TextChanged;
			if (_txtGRNInvoiceNo != null)
			{
				_txtGRNInvoiceNo.TextChanged -= value2;
			}
			_txtGRNInvoiceNo = value;
			if (_txtGRNInvoiceNo != null)
			{
				_txtGRNInvoiceNo.TextChanged += value2;
			}
		}
	}

	internal virtual Label lblShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShops = value;
		}
	}

	internal virtual ComboBox cmbShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbShops = value;
		}
	}

	internal virtual Button btnCheckGLIntegration
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCheckGLIntegration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCheckGLIntegration_Click;
			if (_btnCheckGLIntegration != null)
			{
				_btnCheckGLIntegration.Click -= value2;
			}
			_btnCheckGLIntegration = value;
			if (_btnCheckGLIntegration != null)
			{
				_btnCheckGLIntegration.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmCheckGLIntegration()
	{
		base.KeyDown += frmCheckGLIntegration_KeyDown;
		base.Load += frmCheckGLIntegration_Load;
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
		this.TabGLIntegration = new System.Windows.Forms.TabControl();
		this.TabPgGLIntegration = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnCheckGLIntegration = new System.Windows.Forms.Button();
		this.lstGLNonIntegratedShops = new Candela.uiListControl();
		this.lstGLIntegratedShops = new Candela.uiListControl();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPgeGRNDiagnose = new System.Windows.Forms.TabPage();
		this.grpDiagnoseGRN = new System.Windows.Forms.GroupBox();
		this.cmbShops = new System.Windows.Forms.ComboBox();
		this.lblShops = new System.Windows.Forms.Label();
		this.btnDiagnoseGRN = new System.Windows.Forms.Button();
		this.txtGRNInvoiceNo = new System.Windows.Forms.TextBox();
		this.lblGRNInvoiceNo = new System.Windows.Forms.Label();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdDiagnoseGRN = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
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
		this.TabGLIntegration.SuspendLayout();
		this.TabPgGLIntegration.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPgeGRNDiagnose.SuspendLayout();
		this.grpDiagnoseGRN.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdDiagnoseGRN).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabGLIntegration.Controls.Add(this.TabPgGLIntegration);
		this.TabGLIntegration.Controls.Add(this.TabPgeGRNDiagnose);
		System.Windows.Forms.TabControl tabGLIntegration = this.TabGLIntegration;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabGLIntegration.Location = location;
		System.Windows.Forms.TabControl tabGLIntegration2 = this.TabGLIntegration;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabGLIntegration2.Margin = margin;
		this.TabGLIntegration.Name = "TabGLIntegration";
		this.TabGLIntegration.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGLIntegration3 = this.TabGLIntegration;
		System.Drawing.Size size = new System.Drawing.Size(1028, 561);
		tabGLIntegration3.Size = size;
		this.TabGLIntegration.TabIndex = 0;
		this.TabPgGLIntegration.Controls.Add(this.GroupBox1);
		this.TabPgGLIntegration.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgGLIntegration = this.TabPgGLIntegration;
		location = new System.Drawing.Point(4, 22);
		tabPgGLIntegration.Location = location;
		System.Windows.Forms.TabPage tabPgGLIntegration2 = this.TabPgGLIntegration;
		margin = new System.Windows.Forms.Padding(0);
		tabPgGLIntegration2.Margin = margin;
		this.TabPgGLIntegration.Name = "TabPgGLIntegration";
		System.Windows.Forms.TabPage tabPgGLIntegration3 = this.TabPgGLIntegration;
		size = new System.Drawing.Size(1020, 535);
		tabPgGLIntegration3.Size = size;
		this.TabPgGLIntegration.TabIndex = 0;
		this.TabPgGLIntegration.Text = "Check GL Integration";
		this.TabPgGLIntegration.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnCheckGLIntegration);
		this.GroupBox1.Controls.Add(this.lstGLNonIntegratedShops);
		this.GroupBox1.Controls.Add(this.lstGLIntegratedShops);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 0);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(226, 525);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnCheckGLIntegration;
		location = new System.Drawing.Point(6, 473);
		button.Location = location;
		this.btnCheckGLIntegration.Name = "btnCheckGLIntegration";
		System.Windows.Forms.Button button2 = this.btnCheckGLIntegration;
		size = new System.Drawing.Size(212, 46);
		button2.Size = size;
		this.btnCheckGLIntegration.TabIndex = 2;
		this.btnCheckGLIntegration.Text = "Check GL Integration >>>";
		this.btnCheckGLIntegration.UseVisualStyleBackColor = true;
		this.lstGLNonIntegratedShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGLNonIntegratedShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGLNonIntegratedShops.BackColor = System.Drawing.Color.Transparent;
		this.lstGLNonIntegratedShops.disableWhenChecked = false;
		this.lstGLNonIntegratedShops.HeadingLabelName = null;
		this.lstGLNonIntegratedShops.HeadingText = "GL Non-Integrated Shops";
		Candela.uiListControl obj = this.lstGLNonIntegratedShops;
		location = new System.Drawing.Point(15, 266);
		obj.Location = location;
		this.lstGLNonIntegratedShops.Name = "lstGLNonIntegratedShops";
		this.lstGLNonIntegratedShops.OnlyActiveShops = false;
		this.lstGLNonIntegratedShops.ShopOwnerID = null;
		this.lstGLNonIntegratedShops.ShowAddNewButton = false;
		this.lstGLNonIntegratedShops.ShowFilterButton = true;
		this.lstGLNonIntegratedShops.ShowInverse = true;
		this.lstGLNonIntegratedShops.ShowMagnifierButton = false;
		this.lstGLNonIntegratedShops.ShowNoCheck = false;
		this.lstGLNonIntegratedShops.ShowResetAllButton = false;
		this.lstGLNonIntegratedShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstGLNonIntegratedShops;
		size = new System.Drawing.Size(204, 190);
		obj2.Size = size;
		this.lstGLNonIntegratedShops.TabIndex = 1;
		this.lstGLNonIntegratedShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstGLIntegratedShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstGLIntegratedShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstGLIntegratedShops.BackColor = System.Drawing.Color.Transparent;
		this.lstGLIntegratedShops.disableWhenChecked = false;
		this.lstGLIntegratedShops.HeadingLabelName = null;
		this.lstGLIntegratedShops.HeadingText = "GL Integrated Shops";
		Candela.uiListControl obj3 = this.lstGLIntegratedShops;
		location = new System.Drawing.Point(15, 23);
		obj3.Location = location;
		this.lstGLIntegratedShops.Name = "lstGLIntegratedShops";
		this.lstGLIntegratedShops.OnlyActiveShops = false;
		this.lstGLIntegratedShops.ShopOwnerID = null;
		this.lstGLIntegratedShops.ShowAddNewButton = false;
		this.lstGLIntegratedShops.ShowFilterButton = true;
		this.lstGLIntegratedShops.ShowInverse = true;
		this.lstGLIntegratedShops.ShowMagnifierButton = false;
		this.lstGLIntegratedShops.ShowNoCheck = false;
		this.lstGLIntegratedShops.ShowResetAllButton = false;
		this.lstGLIntegratedShops.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstGLIntegratedShops;
		size = new System.Drawing.Size(204, 228);
		obj4.Size = size;
		this.lstGLIntegratedShops.TabIndex = 0;
		this.lstGLIntegratedShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(231, 2);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(786, 525);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(778, 478);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 8;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(760, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabPgeGRNDiagnose.Controls.Add(this.grpDiagnoseGRN);
		this.TabPgeGRNDiagnose.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgeGRNDiagnose = this.TabPgeGRNDiagnose;
		location = new System.Drawing.Point(4, 22);
		tabPgeGRNDiagnose.Location = location;
		this.TabPgeGRNDiagnose.Name = "TabPgeGRNDiagnose";
		System.Windows.Forms.TabPage tabPgeGRNDiagnose2 = this.TabPgeGRNDiagnose;
		size = new System.Drawing.Size(1020, 535);
		tabPgeGRNDiagnose2.Size = size;
		this.TabPgeGRNDiagnose.TabIndex = 1;
		this.TabPgeGRNDiagnose.Text = "Diagnose GRN";
		this.TabPgeGRNDiagnose.UseVisualStyleBackColor = true;
		this.grpDiagnoseGRN.Controls.Add(this.cmbShops);
		this.grpDiagnoseGRN.Controls.Add(this.lblShops);
		this.grpDiagnoseGRN.Controls.Add(this.btnDiagnoseGRN);
		this.grpDiagnoseGRN.Controls.Add(this.txtGRNInvoiceNo);
		this.grpDiagnoseGRN.Controls.Add(this.lblGRNInvoiceNo);
		System.Windows.Forms.GroupBox groupBox5 = this.grpDiagnoseGRN;
		location = new System.Drawing.Point(3, 2);
		groupBox5.Location = location;
		this.grpDiagnoseGRN.Name = "grpDiagnoseGRN";
		System.Windows.Forms.GroupBox groupBox6 = this.grpDiagnoseGRN;
		size = new System.Drawing.Size(1011, 121);
		groupBox6.Size = size;
		this.grpDiagnoseGRN.TabIndex = 4;
		this.grpDiagnoseGRN.TabStop = false;
		this.cmbShops.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbShops.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbShops;
		location = new System.Drawing.Point(110, 52);
		comboBox.Location = location;
		this.cmbShops.Name = "cmbShops";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbShops;
		size = new System.Drawing.Size(211, 21);
		comboBox2.Size = size;
		this.cmbShops.TabIndex = 4;
		this.cmbShops.Tag = "IsRequired";
		this.lblShops.AutoSize = true;
		System.Windows.Forms.Label label = this.lblShops;
		location = new System.Drawing.Point(21, 56);
		label.Location = location;
		this.lblShops.Name = "lblShops";
		System.Windows.Forms.Label label2 = this.lblShops;
		size = new System.Drawing.Size(37, 13);
		label2.Size = size;
		this.lblShops.TabIndex = 3;
		this.lblShops.Text = "Shops";
		System.Windows.Forms.Button button3 = this.btnDiagnoseGRN;
		location = new System.Drawing.Point(219, 80);
		button3.Location = location;
		this.btnDiagnoseGRN.Name = "btnDiagnoseGRN";
		System.Windows.Forms.Button button4 = this.btnDiagnoseGRN;
		size = new System.Drawing.Size(103, 31);
		button4.Size = size;
		this.btnDiagnoseGRN.TabIndex = 2;
		this.btnDiagnoseGRN.Text = "Diagnose GRN";
		this.btnDiagnoseGRN.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtGRNInvoiceNo;
		location = new System.Drawing.Point(110, 25);
		textBox.Location = location;
		this.txtGRNInvoiceNo.Name = "txtGRNInvoiceNo";
		System.Windows.Forms.TextBox textBox2 = this.txtGRNInvoiceNo;
		size = new System.Drawing.Size(211, 20);
		textBox2.Size = size;
		this.txtGRNInvoiceNo.TabIndex = 1;
		this.txtGRNInvoiceNo.Tag = "IsRequired";
		this.lblGRNInvoiceNo.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblGRNInvoiceNo;
		location = new System.Drawing.Point(20, 26);
		label3.Location = location;
		this.lblGRNInvoiceNo.Name = "lblGRNInvoiceNo";
		System.Windows.Forms.Label label4 = this.lblGRNInvoiceNo;
		size = new System.Drawing.Size(86, 13);
		label4.Size = size;
		this.lblGRNInvoiceNo.TabIndex = 0;
		this.lblGRNInvoiceNo.Text = "GRN Invoice No";
		this.GroupBox3.Controls.Add(this.grdDiagnoseGRN);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(3, 126);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 402);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.grdDiagnoseGRN.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdDiagnoseGRN.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdDiagnoseGRN.EmptyRows = true;
		this.grdDiagnoseGRN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdDiagnoseGRN.GroupByBoxVisible = false;
		this.grdDiagnoseGRN.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdDiagnoseGRN;
		location = new System.Drawing.Point(5, 41);
		gridEX3.Location = location;
		this.grdDiagnoseGRN.Name = "grdDiagnoseGRN";
		this.grdDiagnoseGRN.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdDiagnoseGRN;
		size = new System.Drawing.Size(1000, 355);
		gridEX4.Size = size;
		this.grdDiagnoseGRN.TabIndex = 8;
		this.grdDiagnoseGRN.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdDiagnoseGRN.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdDiagnoseGRN;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(1000, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 7;
		this.UiCtrlGridBar2.TabStop = false;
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
		this.Panel1.TabIndex = 9;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 610);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGLIntegration);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCheckGLIntegration";
		this.Text = "Check GL Integration";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabGLIntegration.ResumeLayout(false);
		this.TabPgGLIntegration.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPgeGRNDiagnose.ResumeLayout(false);
		this.grpDiagnoseGRN.ResumeLayout(false);
		this.grpDiagnoseGRN.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdDiagnoseGRN).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				if (Operators.CompareString(Condition, grdDiagnoseGRN.Name, TextCompare: false) == 0)
				{
					grdDiagnoseGRN.RootTable.Columns[0].Width = 300;
					ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdDiagnoseGRN.Name, grdDiagnoseGRN);
					return;
				}
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.Columns[1], ConditionOperator.Equal, "Problem Found");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords.RootTable.FormatConditions.Add(gridEXFormatCondition);
				grdAllRecords.RootTable.Columns[0].Width = 300;
				int num = strIntegratedShopIDs.Length;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					grdAllRecords.RootTable.Columns[2 + num2].Visible = false;
					grdAllRecords.RootTable.ChildTables[num2 - 1].Columns[2].Visible = false;
					grdAllRecords.RootTable.ChildTables[num2 - 1].Columns[0].Width = 300;
					gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords.RootTable.ChildTables[num2 - 1].Columns[1], ConditionOperator.Equal, "Un-Mapped");
					gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
					grdAllRecords.RootTable.ChildTables[num2 - 1].FormatConditions.Add(gridEXFormatCondition);
					num2++;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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
			if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
		try
		{
			objDAL = new CheckGLIntegratoinDAL();
			lstGLIntegratedShops.ListItem.DisplayMember = "Shop Name";
			lstGLIntegratedShops.ListItem.ValueMember = "Shop ID";
			lstGLIntegratedShops.ListItem.DataSource = objDAL.GLIntegratedShops();
			lstGLIntegratedShops.SelectAll();
			lstGLNonIntegratedShops.ListItem.DisplayMember = "Shop Name";
			lstGLNonIntegratedShops.ListItem.ValueMember = "Shop ID";
			lstGLNonIntegratedShops.ListItem.DataSource = objDAL.GLNonIntegratedShops();
			lstGLNonIntegratedShops.DeSelect();
			lstGLNonIntegratedShops.Enabled = false;
			cmbShops.DataSource = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()];
			cmbShops.DisplayMember = "Shop";
			cmbShops.ValueMember = "Shop ID";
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
		bool result = default(bool);
		try
		{
			if (Operators.CompareString(Condition, "ForGRN", TextCompare: false) == 0)
			{
				if (cmbShops.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					cmbShops.Focus();
					result = false;
					return result;
				}
				if (Operators.CompareString(txtGRNInvoiceNo.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidInvNo"));
					txtGRNInvoiceNo.Focus();
					result = false;
					return result;
				}
			}
			else if (lstGLIntegratedShops.SelectedItems.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select an Integrated Shop");
				lstGLIntegratedShops.Focus();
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

	private void frmCheckGLIntegration_KeyDown(object sender, KeyEventArgs e)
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

	private void frmCheckGLIntegration_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void CheckIntegration()
	{
		checked
		{
			try
			{
				objDAL = new CheckGLIntegratoinDAL();
				DataTable dataTable = new DataTable("GLIntegration");
				DataColumn column = new DataColumn("GL Integration", typeof(string));
				DataColumn column2 = new DataColumn("Status", typeof(string));
				DataColumn column3 = new DataColumn("Resolve", typeof(string));
				dataTable.Columns.Add(column);
				dataTable.Columns.Add(column2);
				dataTable.Columns.Add(column3);
				DataRow dataRow = dataTable.NewRow();
				dataRow[column] = "Integrated with GL";
				dataRow[column2] = IntegratedwithGL();
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Integration Type";
				dataRow[column2] = IntegrationType();
				dataTable.Rows.Add(dataRow);
				if (Operators.CompareString(IntegrationType(), "Line Item wise", TextCompare: false) == 0)
				{
					dataRow = dataTable.NewRow();
					dataRow[column] = "Line Items Accounts Mapped";
					dataRow[column2] = objDAL.LineItemsIntegration();
					dataTable.Rows.Add(dataRow);
				}
				dataRow = dataTable.NewRow();
				dataRow[column] = "Income Tax Payable Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_income_tax_payable");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Income Tax Deductable Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_income_tax_deducted");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Sales Tax Payable Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_sales_tax_payable");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Sales Tax Deductable Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_sales_tax_deducted");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Freight Expense Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_freight_expense");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Loading Expense Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_loading_expense");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Other Expense Account Mapped";
				dataRow[column2] = SystemLevelAccounts("gl_acc_other_expense");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "GL Location Code";
				dataRow[column2] = SystemLevelAccounts("gl_location_code");
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "All Supplier Accounts Mapped";
				dataRow[column2] = objDAL.ALLSupplierAccountsMapped();
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "All Customers Accounts Mapped";
				dataRow[column2] = objDAL.ALLCustomersAccountsMapped();
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow[column] = "Financial Year Exist";
				dataRow[column2] = objDAL.FinancialYearExist();
				dataTable.Rows.Add(dataRow);
				dataTable.AcceptChanges();
				ds = new DataSet("GLIntegrationDataSet");
				ds.Tables.Add(dataTable);
				strIntegratedShopIDs = lstGLIntegratedShops.SelectedIDs.Split(',');
				strIntegratedShopNames = lstGLIntegratedShops.SelectedItems.Split(',');
				int num = strIntegratedShopIDs.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DataColumn column4 = new DataColumn("ShopID-" + strIntegratedShopIDs[num2] + "", typeof(string));
					dataTable.Columns.Add(column4);
					dataTable.AcceptChanges();
					dataRow = dataTable.NewRow();
					dataRow[column] = strIntegratedShopNames[num2].Replace("'", "") + " Integrated";
					dataRow[column2] = ShopIntegration(Conversions.ToInteger(strIntegratedShopIDs[num2]));
					dataRow[column4] = strIntegratedShopIDs[num2];
					dataTable.Rows.Add(dataRow);
					dataRow = dataTable.NewRow();
					dataRow[column] = "GL Company";
					dataRow[column2] = GLCompany(Conversions.ToInteger(strIntegratedShopIDs[num2]));
					dataTable.Rows.Add(dataRow);
					dataTable.AcceptChanges();
					DataColumn[] array = new DataColumn[1];
					DataColumn[] array2 = new DataColumn[1];
					array[0] = dataTable.Columns["ShopID-" + strIntegratedShopIDs[num2] + ""];
					array2[0] = dtShop.Columns["ShopID-" + strIntegratedShopIDs[num2] + ""];
					ds.Relations.Add("Relation(" + num2 + ")", array, array2, createConstraints: false);
					ds.AcceptChanges();
					num2++;
				}
				Application.DoEvents();
				grdAllRecords.DataSource = ds;
				grdAllRecords.DataMember = ds.Tables["GLIntegration"].TableName;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure(retrieveChildTables: true);
				ApplyGridSettings();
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

	private string IntegrationType()
	{
		string result = default(string);
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("line_item_wise_integrated").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				result = "Line Item wise";
				return result;
			}
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("gl_acc_stock_value_account"), "", TextCompare: false) != 0)
			{
				result = "Stock wise";
				return result;
			}
			result = "Not Defined";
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

	private string IntegratedwithGL()
	{
		string result = default(string);
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "", TextCompare: false) == 0)
			{
				result = "Problem Found";
				return result;
			}
			result = "Yes";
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

	private string SystemLevelAccounts(string RCMSKey)
	{
		string result = default(string);
		try
		{
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue(RCMSKey), "", TextCompare: false) == 0)
			{
				result = "Problem Found";
				return result;
			}
			result = "Yes";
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

	private string GLCompany(int shopId)
	{
		string result = default(string);
		try
		{
			string commandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Select config_value from tblShopConfiguration  WHERE Config_Name ='GL_Company'  and shop_id= ", Interaction.IIf(shopId != 0, shopId, 0)), ""));
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (!sqlDataReader.HasRows)
			{
				result = "Problem Found";
				return result;
			}
			if (sqlDataReader.Read())
			{
				if (sqlDataReader["config_value"].ToString().Equals(""))
				{
					result = "Problem Found";
					return result;
				}
				result = "Yes";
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
		return result;
	}

	private string ShopIntegration(int ShopID)
	{
		string text = "Yes";
		dtShop = new DataTable("ShopIntegration-" + ShopID + "");
		DataColumn column = new DataColumn("Shop Integration", typeof(string));
		DataColumn column2 = new DataColumn("Status", typeof(string));
		DataColumn column3 = new DataColumn("ShopID-" + ShopID + "", typeof(string));
		dtShop.Columns.Add(column);
		dtShop.Columns.Add(column2);
		dtShop.Columns.Add(column3);
		string value = string.Empty;
		string result = default(string);
		try
		{
			objDAL = new CheckGLIntegratoinDAL();
			DataTable dataTable = objDAL.ShopIntegration(ShopID);
			foreach (DataRow row in dataTable.Rows)
			{
				DataRow dataRow2 = dtShop.NewRow();
				switch (row["config_name"].ToString().Trim())
				{
				case "isGLIntegratedForShop":
					value = "Shop Integrated with GL";
					break;
				case "gl_acc_sale":
					value = "Shop Sale Account";
					break;
				case "gl_acc_expense":
					value = "Shop Expense Account";
					break;
				case "gl_acc_cash_in_hand":
					value = "Shop Case in Hand Account";
					break;
				case "gl_acc_COGS":
					value = "Shop COGS Account";
					break;
				case "gl_acc_cr_card_rec":
					value = "Shop CR Card Account";
					break;
				case "gl_shop_code":
					value = "Shop Code";
					break;
				case "GL_Company":
					value = "GL Company";
					break;
				}
				dataRow2[column] = value;
				if (Operators.ConditionalCompareObjectNotEqual(row["config_value"], "0", TextCompare: false))
				{
					if (Operators.CompareString(row["config_name"].ToString().Trim(), "isGLIntegratedForShop", TextCompare: false) == 0)
					{
						dataRow2[column2] = RuntimeHelpers.GetObjectValue(row["config_value"]);
					}
					else if (Operators.CompareString(row["config_name"].ToString().Trim(), "gl_shop_code", TextCompare: false) == 0)
					{
						if (row["config_value"].ToString().Length > 1)
						{
							dataRow2[column2] = RuntimeHelpers.GetObjectValue(row["config_value"]);
						}
						else
						{
							dataRow2[column2] = "Un-Mapped";
							text = "Problem Found";
						}
					}
					else
					{
						dataRow2[column2] = "Mapped";
					}
				}
				else
				{
					dataRow2[column2] = "Un-Mapped";
					text = "Problem Found";
				}
				dataRow2[column3] = RuntimeHelpers.GetObjectValue(row["shop_id"]);
				dtShop.Rows.Add(dataRow2);
			}
			dtShop.AcceptChanges();
			ds.Tables.Add(dtShop);
			result = text;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			if (Operators.CompareString(grdAllRecords.GetRow().Cells[1].Value.ToString().ToUpper(), "PROBLEM FOUND", TextCompare: false) == 0)
			{
				string empty = string.Empty;
				empty = grdAllRecords.GetRow().Cells[0].Value.ToString();
				MDIParent1 mDIParent = (MDIParent1)MdiParent;
				if (Operators.CompareString(empty, "All Customers Accounts Mapped", TextCompare: false) == 0)
				{
					mDIParent.ShowForm(MyProject.Forms.frmGLAccountsConfig);
				}
				else if (Operators.CompareString(empty, "All Supplier Accounts Mapped", TextCompare: false) == 0)
				{
					mDIParent.ShowForm(MyProject.Forms.frmGLAccountsConfig);
				}
				else if ((Operators.CompareString(empty, "Integrated with GL", TextCompare: false) == 0) | (Operators.CompareString(empty, "Integration Type", TextCompare: false) == 0) | (Operators.CompareString(empty, "Sales Tax Payable Account Mapped", TextCompare: false) == 0) | (Operators.CompareString(empty, "Sales Tax Deductable Account Mapped", TextCompare: false) == 0) | (Operators.CompareString(empty, "Other Expense Account Mapped", TextCompare: false) == 0) | (Operators.CompareString(empty, "Loading Expense Account Mapped", TextCompare: false) == 0) | (Operators.CompareString(empty, "Income Tax Payable Account Mapped", TextCompare: false) == 0) | (Operators.CompareString(empty, "Income Tax Deductable Account Mapped", TextCompare: false) == 0) | (Operators.CompareString(empty, "GL Location Code", TextCompare: false) == 0) | (Operators.CompareString(empty, "Freight Expense Account Mapped", TextCompare: false) == 0))
				{
					mDIParent.ShowForm(MyProject.Forms.frmSystemConfiguration);
				}
				else if (Operators.CompareString(empty, "Line Items Accounts Mapped", TextCompare: false) == 0)
				{
					mDIParent.ShowForm(MyProject.Forms.frmDefLineItem);
				}
				else
				{
					mDIParent.ShowForm(MyProject.Forms.frmDefShop);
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
			Cursor = Cursors.Default;
		}
	}

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow() != null && grdAllRecords.GetRow().Cells[1].Value != null)
			{
				string text = grdAllRecords.GetRow().Cells[1].Value.ToString().ToUpper();
				if (text.Contains("PROBLEM FOUND"))
				{
					grdAllRecords.RootTable.Columns[2].ButtonText = "Resolve";
					grdAllRecords.RootTable.Columns[2].Selectable = true;
					grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.ButtonCell;
					grdAllRecords.RootTable.Columns[2].ButtonDisplayMode = CellButtonDisplayMode.CurrentRow;
				}
				else
				{
					grdAllRecords.RootTable.Columns[2].ButtonStyle = ButtonStyle.NoButton;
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

	private void DiagnoseGRN()
	{
		try
		{
			DataTable dataTable = new DataTable("GRN");
			DataColumn column = new DataColumn("GRN Voucher Detail", typeof(string));
			DataColumn column2 = new DataColumn("Status", typeof(string));
			objDAL = new CheckGLIntegratoinDAL();
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			DataRow dataRow = dataTable.NewRow();
			dataRow[column] = "Financial Year Status";
			dataRow[column2] = objDAL.FinancialYearStatus(Conversions.ToInteger(cmbShops.SelectedValue), txtGRNInvoiceNo.Text.Trim().Replace("'", ""));
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[column] = "Voucher Duplicate";
			dataRow[column2] = objDAL.IsDuplicateVouchers(Conversions.ToInteger(cmbShops.SelectedValue), txtGRNInvoiceNo.Text.Trim().Replace("'", ""));
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[column] = "Is Supplier Configured as Assembly Supplier";
			dataRow[column2] = IsAssemblySupplier();
			dataTable.Rows.Add(dataRow);
			dataTable.AcceptChanges();
			grdDiagnoseGRN.DataSource = dataTable;
			grdDiagnoseGRN.RetrieveStructure();
			ApplyGridSettings(grdDiagnoseGRN.Name);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDiagnoseGRN_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "ForGRN"))
			{
				ModUtlGlobalFunctions.ShowProgressBar("Getting Voucher Detail");
				DiagnoseGRN();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void txtGRNInvoiceNo_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(txtGRNInvoiceNo.Text.Trim()))
			{
				txtGRNInvoiceNo.Text = string.Empty;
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

	private string IsAssemblySupplier()
	{
		string result = default(string);
		try
		{
			objDAL = new CheckGLIntegratoinDAL();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AssemblySupplierID"), objDAL.GetSupplierID(Conversions.ToInteger(cmbShops.SelectedValue), txtGRNInvoiceNo.Text.Trim().Replace(",", "")), TextCompare: false) == 0)
			{
				result = "Yes";
				return result;
			}
			result = "No";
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

	private void btnCheckGLIntegration_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				ModUtlGlobalFunctions.ShowProgressBar("Checking GL Integration");
				CheckIntegration();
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}
}
