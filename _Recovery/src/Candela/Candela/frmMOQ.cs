using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
internal class frmMOQ : Form, IGeneral
{
	private enum EnumAllRecords
	{
		ProductItemID,
		ProductCode,
		ProductName,
		MOQ,
		Technical_detail,
		Con_factor,
		Delete
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabControlMOQ")]
	private TabControl _TabControlMOQ;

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

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblSupplier")]
	private Label _lblSupplier;

	[AccessedThroughProperty("LbldefltMOQ")]
	private Label _LbldefltMOQ;

	[AccessedThroughProperty("LblProduct")]
	private Label _LblProduct;

	[AccessedThroughProperty("cboSupplierRecords")]
	private ComboBox _cboSupplierRecords;

	[AccessedThroughProperty("TxtDefaultMOQ")]
	private TextBox _TxtDefaultMOQ;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("btnCriteriaLoader")]
	private Button _btnCriteriaLoader;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("grpSearchLoader")]
	private GroupBox _grpSearchLoader;

	[AccessedThroughProperty("btnCancelSearch")]
	private Button _btnCancelSearch;

	[AccessedThroughProperty("btnExecute")]
	private Button _btnExecute;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	private NameValueCollection mobjControlList;

	private DataTable dtProductHelp;

	private MOQDAL objDAL;

	internal virtual TabControl TabControlMOQ
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControlMOQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControlMOQ = value;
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
			_btnNew = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPage1_Click;
			if (_TabPage1 != null)
			{
				_TabPage1.Click -= value2;
			}
			_TabPage1 = value;
			if (_TabPage1 != null)
			{
				_TabPage1.Click += value2;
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
			EventHandler value2 = GroupBox1_Enter;
			if (_GroupBox1 != null)
			{
				_GroupBox1.Enter -= value2;
			}
			_GroupBox1 = value;
			if (_GroupBox1 != null)
			{
				_GroupBox1.Enter += value2;
			}
		}
	}

	internal virtual Label lblSupplier
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSupplier;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSupplier = value;
		}
	}

	internal virtual Label LbldefltMOQ
	{
		[DebuggerNonUserCode]
		get
		{
			return _LbldefltMOQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LbldefltMOQ = value;
		}
	}

	internal virtual Label LblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblProduct = value;
		}
	}

	internal virtual ComboBox cboSupplierRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSupplierRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboSupplier_SelectedIndexChanged;
			if (_cboSupplierRecords != null)
			{
				_cboSupplierRecords.SelectedIndexChanged -= value2;
			}
			_cboSupplierRecords = value;
			if (_cboSupplierRecords != null)
			{
				_cboSupplierRecords.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TextBox TxtDefaultMOQ
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtDefaultMOQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TxtDefaultMOQ_TextChanged;
			if (_TxtDefaultMOQ != null)
			{
				_TxtDefaultMOQ.TextChanged -= value2;
			}
			_TxtDefaultMOQ = value;
			if (_TxtDefaultMOQ != null)
			{
				_TxtDefaultMOQ.TextChanged += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode txtProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProductCode_GetProduct;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct -= obj;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct += obj;
			}
		}
	}

	internal virtual Button btnCriteriaLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCriteriaLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCriteriaLoader_Click;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click -= value2;
			}
			_btnCriteriaLoader = value;
			if (_btnCriteriaLoader != null)
			{
				_btnCriteriaLoader.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
			}
		}
	}

	internal virtual GroupBox grpSearchLoader
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSearchLoader;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSearchLoader = value;
		}
	}

	internal virtual Button btnCancelSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancelSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCancelSearch_Click;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click -= value2;
			}
			_btnCancelSearch = value;
			if (_btnCancelSearch != null)
			{
				_btnCancelSearch.Click += value2;
			}
		}
	}

	internal virtual Button btnExecute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExecute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExecute_Click;
			if (_btnExecute != null)
			{
				_btnExecute.Click -= value2;
			}
			_btnExecute = value;
			if (_btnExecute != null)
			{
				_btnExecute.Click += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria UiCtrlReportCriteria1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportCriteria1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportCriteria1 = value;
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
			EventHandler value2 = UiCtrlGridBar1_Load;
			if (_UiCtrlGridBar1 != null)
			{
				_UiCtrlGridBar1.Load -= value2;
			}
			_UiCtrlGridBar1 = value;
			if (_UiCtrlGridBar1 != null)
			{
				_UiCtrlGridBar1.Load += value2;
			}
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
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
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

	internal virtual Button btnLoadProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadProducts_Click;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click -= value2;
			}
			_btnLoadProducts = value;
			if (_btnLoadProducts != null)
			{
				_btnLoadProducts.Click += value2;
			}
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

	public frmMOQ()
	{
		base.Load += frmMOQ_Load;
		base.KeyDown += frmMOQ_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		objDAL = new MOQDAL();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmMOQ));
		Model.ProductControl productControl = new Model.ProductControl();
		this.TabControlMOQ = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.grpSearchLoader = new System.Windows.Forms.GroupBox();
		this.btnCancelSearch = new System.Windows.Forms.Button();
		this.btnExecute = new System.Windows.Forms.Button();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.lblSupplier = new System.Windows.Forms.Label();
		this.btnCriteriaLoader = new System.Windows.Forms.Button();
		this.LbldefltMOQ = new System.Windows.Forms.Label();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.LblProduct = new System.Windows.Forms.Label();
		this.cboSupplierRecords = new System.Windows.Forms.ComboBox();
		this.TxtDefaultMOQ = new System.Windows.Forms.TextBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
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
		this.TabControlMOQ.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.grpSearchLoader.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabControlMOQ.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControlMOQ.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControlMOQ = this.TabControlMOQ;
		System.Drawing.Point location = new System.Drawing.Point(1, 2);
		tabControlMOQ.Location = location;
		this.TabControlMOQ.Name = "TabControlMOQ";
		this.TabControlMOQ.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControlMOQ2 = this.TabControlMOQ;
		System.Drawing.Size size = new System.Drawing.Size(891, 502);
		tabControlMOQ2.Size = size;
		this.TabControlMOQ.TabIndex = 23;
		this.TabPage1.Controls.Add(this.GroupBox2);
		this.TabPage1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(883, 476);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "MOQ";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grpSearchLoader);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 134);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(877, 336);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 34;
		this.GroupBox2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(865, 27);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 23;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 52);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(865, 264);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 22;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grpSearchLoader.Controls.Add(this.btnCancelSearch);
		this.grpSearchLoader.Controls.Add(this.btnExecute);
		this.grpSearchLoader.Controls.Add(this.UiCtrlReportCriteria1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSearchLoader;
		location = new System.Drawing.Point(39, 62);
		groupBox3.Location = location;
		this.grpSearchLoader.Name = "grpSearchLoader";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSearchLoader;
		size = new System.Drawing.Size(759, 223);
		groupBox4.Size = size;
		this.grpSearchLoader.TabIndex = 30;
		this.grpSearchLoader.TabStop = false;
		this.grpSearchLoader.Visible = false;
		System.Windows.Forms.Button button = this.btnCancelSearch;
		location = new System.Drawing.Point(709, 15);
		button.Location = location;
		this.btnCancelSearch.Name = "btnCancelSearch";
		System.Windows.Forms.Button button2 = this.btnCancelSearch;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnCancelSearch.TabIndex = 10;
		this.btnCancelSearch.Tag = "HideText";
		this.btnCancelSearch.Text = " ";
		this.btnCancelSearch.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnExecute;
		location = new System.Drawing.Point(474, 15);
		button3.Location = location;
		this.btnExecute.Name = "btnExecute";
		System.Windows.Forms.Button button4 = this.btnExecute;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExecute.TabIndex = 9;
		this.btnExecute.Tag = "HideText";
		this.btnExecute.Text = " ";
		this.btnExecute.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(3, 16);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(753, 204);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.btnLoadProducts);
		this.GroupBox1.Controls.Add(this.lblSupplier);
		this.GroupBox1.Controls.Add(this.btnCriteriaLoader);
		this.GroupBox1.Controls.Add(this.LbldefltMOQ);
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.LblProduct);
		this.GroupBox1.Controls.Add(this.cboSupplierRecords);
		this.GroupBox1.Controls.Add(this.TxtDefaultMOQ);
		this.GroupBox1.Controls.Add(this.txtProductCode);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(877, 122);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 33;
		this.GroupBox1.TabStop = false;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button5 = this.btnHelp;
		location = new System.Drawing.Point(631, 86);
		button5.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button6 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button6.Size = size;
		this.btnHelp.TabIndex = 34;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLoadProducts;
		location = new System.Drawing.Point(536, 86);
		button7.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button8 = this.btnLoadProducts;
		size = new System.Drawing.Size(89, 23);
		button8.Size = size;
		this.btnLoadProducts.TabIndex = 33;
		this.btnLoadProducts.Tag = "HideText";
		this.btnLoadProducts.Text = " Load File";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblSupplier;
		location = new System.Drawing.Point(27, 41);
		label.Location = location;
		this.lblSupplier.Name = "lblSupplier";
		System.Windows.Forms.Label label2 = this.lblSupplier;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblSupplier.TabIndex = 20;
		this.lblSupplier.Text = "Supplier";
		this.btnCriteriaLoader.Image = (System.Drawing.Image)resources.GetObject("btnCriteriaLoader.Image");
		System.Windows.Forms.Button button9 = this.btnCriteriaLoader;
		location = new System.Drawing.Point(471, 81);
		button9.Location = location;
		this.btnCriteriaLoader.Name = "btnCriteriaLoader";
		System.Windows.Forms.Button button10 = this.btnCriteriaLoader;
		size = new System.Drawing.Size(36, 30);
		button10.Size = size;
		this.btnCriteriaLoader.TabIndex = 32;
		this.btnCriteriaLoader.Tag = "HideText";
		this.btnCriteriaLoader.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label lbldefltMOQ = this.LbldefltMOQ;
		location = new System.Drawing.Point(27, 68);
		lbldefltMOQ.Location = location;
		this.LbldefltMOQ.Name = "LbldefltMOQ";
		System.Windows.Forms.Label lbldefltMOQ2 = this.LbldefltMOQ;
		size = new System.Drawing.Size(100, 15);
		lbldefltMOQ2.Size = size;
		this.LbldefltMOQ.TabIndex = 24;
		this.LbldefltMOQ.Text = "Default MOQ";
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(352, 92);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 31;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label lblProduct = this.LblProduct;
		location = new System.Drawing.Point(27, 96);
		lblProduct.Location = location;
		this.LblProduct.Name = "LblProduct";
		System.Windows.Forms.Label lblProduct2 = this.LblProduct;
		size = new System.Drawing.Size(100, 15);
		lblProduct2.Size = size;
		this.LblProduct.TabIndex = 21;
		this.LblProduct.Text = "Product";
		this.cboSupplierRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cboSupplierRecords.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cboSupplierRecords.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cboSupplierRecords.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboSupplierRecords;
		location = new System.Drawing.Point(133, 35);
		comboBox.Location = location;
		this.cboSupplierRecords.Name = "cboSupplierRecords";
		System.Windows.Forms.ComboBox comboBox2 = this.cboSupplierRecords;
		size = new System.Drawing.Size(525, 21);
		comboBox2.Size = size;
		this.cboSupplierRecords.TabIndex = 17;
		this.cboSupplierRecords.Tag = "IsRequired";
		this.TxtDefaultMOQ.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.TextBox txtDefaultMOQ = this.TxtDefaultMOQ;
		location = new System.Drawing.Point(133, 62);
		txtDefaultMOQ.Location = location;
		this.TxtDefaultMOQ.Name = "TxtDefaultMOQ";
		System.Windows.Forms.TextBox txtDefaultMOQ2 = this.TxtDefaultMOQ;
		size = new System.Drawing.Size(212, 20);
		txtDefaultMOQ2.Size = size;
		this.TxtDefaultMOQ.TabIndex = 25;
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = true;
		this.txtProductCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.txtProductCode.ApplyLineItemFilter = false;
		this.txtProductCode.BarcodeType = "";
		this.txtProductCode.batchNo = "";
		this.txtProductCode.ClearAfterSelection = true;
		this.txtProductCode.CombinitionCode = "";
		this.txtProductCode.CombinitionID = 0;
		this.txtProductCode.CombinitionName = "";
		this.txtProductCode.CompleteLengthWhenEmpty = true;
		this.txtProductCode.ConFactor = 1.0;
		this.txtProductCode.CostPrice = 0.0;
		this.txtProductCode.CustomerBarCodeEnabled = true;
		this.txtProductCode.EditMask = null;
		this.txtProductCode.EnableMissedSale = false;
		this.txtProductCode.EnableProductCodeSecurity = false;
		this.txtProductCode.FilterByLineItemCombo = null;
		this.txtProductCode.IsLoyaltyClubItem = false;
		this.txtProductCode.IsNestedBarcode = false;
		this.txtProductCode.IsNewRecord = false;
		this.txtProductCode.IsOneLoadLineItem = false;
		this.txtProductCode.IsWeightedBarcode = false;
		this.txtProductCode.KeepFocus = true;
		this.txtProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.LastSelectedLineItem = null;
		this.txtProductCode.LineItemID = 0;
		this.txtProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtProductCode;
		location = new System.Drawing.Point(133, 88);
		obj.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.NestedBarcodeID = 0L;
		this.txtProductCode.NestedBarcodePackQty = 0.0;
		this.txtProductCode.NewMode = false;
		this.txtProductCode.Price = 0.0;
		productControl.AllowHold = false;
		productControl.AllowiWeightBarCodeScanning = false;
		productControl.ApplyLineItemFilter = false;
		productControl.BarcodeType = "";
		productControl.batchNo = "";
		productControl.ClearAfterSelection = true;
		productControl.CombinitionCode = "";
		productControl.CombinitionID = 0;
		productControl.CombinitionName = "";
		productControl.ConFactor = 1.0;
		productControl.CostPrice = 0.0;
		productControl.CustomerBarCodeEnabled = false;
		productControl.EditMask = "";
		productControl.IsLoyaltyClubItem = false;
		productControl.IsNestedBarcode = false;
		productControl.IsNewRecord = false;
		productControl.IsOneLoadLineItem = false;
		productControl.IsUserDefine = false;
		productControl.IsWeightedBarcode = false;
		productControl.KeepFocus = true;
		productControl.LastSelectedLineItem = null;
		productControl.LastSelectedSKUID = 0L;
		productControl.LineItemID = 0;
		productControl.LineItemName = "";
		productControl.NestedBarcodeID = 0L;
		productControl.NestedBarcodePackQty = 0.0;
		productControl.NewMode = false;
		productControl.OtherCode = null;
		productControl.Price = 0.0;
		productControl.ProductCode = "";
		productControl.ProductCombinitionID = 0;
		productControl.ProductID = 0;
		productControl.ProductItemID = 0;
		productControl.ProductName = "";
		productControl.Qty = 0.0;
		productControl.Remarks = "";
		productControl.ScanningMode = Model.ProductControl.BarCodeStyles.StandardBarCode;
		productControl.SessionQty = 0.0;
		productControl.SizeCode = "";
		productControl.SizeID = 0;
		productControl.SizeName = "";
		productControl.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		productControl.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		productControl.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		productControl.Stock = 0.0;
		productControl.SupplierID = "";
		productControl.Tag = "";
		productControl.Text = "";
		productControl.UsingForSessions = false;
		productControl.VAT = 0.0;
		productControl.VatType = "";
		productControl.VatValue = 0.0;
		productControl.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProdControl = productControl;
		this.txtProductCode.ProductCode = "";
		this.txtProductCode.ProductCombinitionID = 0;
		this.txtProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProductCode.ProductID = 0;
		this.txtProductCode.ProductItemID = 0;
		this.txtProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.Remarks = "";
		this.txtProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtProductCode;
		size = new System.Drawing.Size(212, 20);
		obj2.Size = size;
		this.txtProductCode.SizeCode = "";
		this.txtProductCode.SizeID = 0;
		this.txtProductCode.SizeName = "";
		this.txtProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.txtProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.txtProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.txtProductCode.Stock = 0.0;
		this.txtProductCode.SupplierID = "";
		this.txtProductCode.TabIndex = 14;
		this.txtProductCode.Tag = "IsRequired";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 506);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(895, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 26;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(838, 4);
		button11.Location = location;
		System.Windows.Forms.Button button12 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button12.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button13 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button14 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button14.Location = location;
		System.Windows.Forms.Button button15 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button15.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button16 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button17.Location = location;
		System.Windows.Forms.Button button18 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button18.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button19 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button20 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button20.Location = location;
		System.Windows.Forms.Button button21 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button21.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button22 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button23 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button23.Location = location;
		System.Windows.Forms.Button button24 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button24.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button25 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button25.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button26 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button26.Location = location;
		System.Windows.Forms.Button button27 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button27.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button28 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button29 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button29.Location = location;
		System.Windows.Forms.Button button30 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button30.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button31 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button31.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button32 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button32.Location = location;
		System.Windows.Forms.Button button33 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button33.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button34 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button34.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button35 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button35.Location = location;
		System.Windows.Forms.Button button36 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button36.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button37 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button37.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button38 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button38.Location = location;
		System.Windows.Forms.Button button39 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button39.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button40 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button40.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(895, 561);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControlMOQ);
		this.KeyPreview = true;
		this.Name = "frmMOQ";
		this.Tag = "frmMOQ";
		this.Text = "frmMOQ";
		this.TabControlMOQ.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.grpSearchLoader.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void cboSupplier_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			dtProductHelp = null;
			grdAllRecords.DataSource = null;
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				GetAllRecords();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[1].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[2].Width = 200;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].Caption = "MOQ";
			grdAllRecords.RootTable.Columns[3].Width = 200;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].MaxLength = 10;
			grdAllRecords.RootTable.Columns[6].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[6].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[6].Width = 70;
			grdAllRecords.RootTable.Columns[6].Selectable = true;
			grdAllRecords.RootTable.Columns[6].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.EmptyRows = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			grdAllRecords.Delete();
			grdAllRecords.Update();
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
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
			DataTable all = new SupplierDAL().GetAll("DeActive");
			DataRow dataRow = all.NewRow();
			dataRow["Supplier ID"] = 0;
			dataRow["Supplier Name"] = ModUtlVariables.gstrComboZeroIndexString;
			all.Rows.InsertAt(dataRow, 0);
			cboSupplierRecords.DisplayMember = "Supplier Name";
			cboSupplierRecords.ValueMember = "Supplier ID";
			cboSupplierRecords.DataSource = all;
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

	private void GetProductHelp()
	{
		try
		{
			grdAllRecords.UpdateData();
			dtProductHelp = (DataTable)grdAllRecords.DataSource;
			if (dtProductHelp == null)
			{
				dtProductHelp = new DataTable();
			}
			if (dtProductHelp.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("ProductItemID", typeof(string));
				dtProductHelp.Columns.Add(column);
				DataColumn column2 = new DataColumn("ProductCode", typeof(string));
				dtProductHelp.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ProductName", typeof(string));
				dtProductHelp.Columns.Add(column3);
				DataColumn column4 = new DataColumn("MOQ", typeof(double));
				dtProductHelp.Columns.Add(column4);
				DataColumn column5 = new DataColumn("ConvrsionFactor", typeof(double));
				dtProductHelp.Columns.Add(column5);
				DataColumn column6 = new DataColumn("TechnicalDetail", typeof(string));
				dtProductHelp.Columns.Add(column6);
				DataColumn column7 = new DataColumn("Delete", typeof(string));
				dtProductHelp.Columns.Add(column7);
			}
			DataRow[] array = dtProductHelp.Select("ProductItemID=" + Conversions.ToString(txtProductCode.ProductItemID) + "");
			int count = dtProductHelp.Rows.Count;
			double num = Math.Round(0.0, global::Utility.Utility.gintQtyRound);
			if (array.Length > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgProductisAlreadyLoaded"));
				return;
			}
			DataRow dataRow = dtProductHelp.NewRow();
			dataRow["ProductName"] = txtProductCode.ProductName;
			dataRow["ProductItemID"] = txtProductCode.ProductItemID;
			dataRow["ProductCode"] = txtProductCode.ProductCode;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtDefaultMOQ.Text, string.Empty, TextCompare: false) != 0)
			{
				dataRow["MOQ"] = TxtDefaultMOQ.Text;
			}
			else
			{
				dataRow["MOQ"] = 0;
			}
			DataRow dataRow2 = new DALReports().ReturnDataRow("Select isnull(Technical_details,'') As technical_Detail  from tbldefproducts where product_id = " + Conversions.ToString(txtProductCode.ProductID) + "");
			dataRow["TechnicalDetail"] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
			dataRow["ConvrsionFactor"] = txtProductCode.ConFactor;
			dtProductHelp.Rows.InsertAt(dataRow, 0);
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dtProductHelp;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			dtProductHelp = null;
		}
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
			DataTable dataAgainstSupplier = objDAL.GetDataAgainstSupplier(Conversions.ToInteger(cboSupplierRecords.SelectedValue));
			grdAllRecords.DataSource = dataAgainstSupplier;
			dataAgainstSupplier = null;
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
		bool result = default(bool);
		return result;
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
			btnCancel.Enabled = false;
			btnDelete.Enabled = false;
			btnUpdate.Enabled = false;
			btnSave.Enabled = true;
			btnNew.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnFirst.Enabled = false;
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
			DataTable dt = (DataTable)grdAllRecords.DataSource;
			objDAL.Save(Conversions.ToInteger(cboSupplierRecords.SelectedValue), dt, ModUtlVariables.gObjUserInfo.UserID);
			GetAllRecords();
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

	private void frmMOQ_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ReSetControls();
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			btnCriteriaLoader.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCriteriaLoader.ImageKey = "OpenPopUP";
			btnExecute.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnExecute.ImageKey = "Eexecute";
			btnCancelSearch.ImageList = ModUtlVariables.gobjMyImageListForOperationBar;
			btnCancelSearch.ImageKey = "Exit";
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
			}
			else
			{
				GetProductHelp();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			throw ex2;
		}
	}

	private void frmMOQ_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				return;
			}
			DialogResult dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				Save();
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

	private void IsValidProduct(DataTable dt)
	{
		checked
		{
			try
			{
				int num = 0;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				int num2 = dt.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (dataTable != null)
					{
						if (dataTable.Rows.Count > 0)
						{
							DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", dt.Rows[num3][0]), "")));
							if (array.Length > 0)
							{
								num++;
							}
							else
							{
								DataRow dataRow = dataTable.NewRow();
								dataRow["ProductName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][2]);
								dataRow["ProductItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][0]);
								dataRow["ProductCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][1]);
								dataRow["TechnicalDetail"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][3]);
								dataRow["ConvrsionFactor"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][4]);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtDefaultMOQ.Text, string.Empty, TextCompare: false) != 0)
								{
									dataRow["MOQ"] = TxtDefaultMOQ.Text;
								}
								else
								{
									dataRow["MOQ"] = 0;
								}
								dataTable.Rows.Add(dataRow);
							}
						}
						else
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2["ProductName"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][2]);
							dataRow2["ProductItemID"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][0]);
							dataRow2["ProductCode"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][1]);
							dataRow2["TechnicalDetail"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][3]);
							dataRow2["ConvrsionFactor"] = RuntimeHelpers.GetObjectValue(dt.Rows[num3][4]);
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(TxtDefaultMOQ.Text, string.Empty, TextCompare: false) != 0)
							{
								dataRow2["MOQ"] = TxtDefaultMOQ.Text;
							}
							else
							{
								dataRow2["MOQ"] = 0;
							}
							dataTable.Rows.Add(dataRow2);
						}
					}
					num3++;
				}
				grdAllRecords.DataSource = null;
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				if (num > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Some of the products have not been loaded because they already exist in grid");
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

	private void btnExecute_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboSupplierRecords.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				return;
			}
			grpSearchLoader.Visible = false;
			Application.DoEvents();
			if (UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("Loading Products......", this);
			object waitCursor = Cursors.WaitCursor;
			Application.DoEvents();
			string strSql = "SELECT     tblProductItem.product_item_id as productItemId,case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as ProductCode,tblDefProducts.item_name as ProductName,isnull(Technical_details,'') As TechnicalDetail,case when (isnull(tbldefproducts.Pur_Con_factor,0) = 0) then 1 else tbldefproducts.Pur_Con_factor end As ConvrsionFactor,'' as [Delete]   FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id  INNER JOIN    dbo.tblDefCombinitions ON dbo.tblProductItem.Combinition_id = dbo.tblDefCombinitions.combinition_id INNER JOIN    dbo.tblDefSizes ON dbo.tblProductItem.Size_ID = dbo.tblDefSizes.size_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id  Where " + UiCtrlReportCriteria1.WhereString + " and tblDefProducts.status = 1 ";
			Application.DoEvents();
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			if (dataTable.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataFound"));
				return;
			}
			IsValidProduct(dataTable);
			UiCtrlGridBar1.txtGridTitle.Text = "";
			waitCursor = Cursors.Arrow;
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
		}
	}

	private void btnCancelSearch_Click(object sender, EventArgs e)
	{
		try
		{
			grpSearchLoader.Visible = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCriteriaLoader_Click(object sender, EventArgs e)
	{
		try
		{
			if (cboSupplierRecords.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
				return;
			}
			UiCtrlReportCriteria1.ConfigureControl();
			UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			grpSearchLoader.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UiCtrlGridBar1_Load(object sender, EventArgs e)
	{
	}

	private void GroupBox1_Enter(object sender, EventArgs e)
	{
	}

	private void TabPage1_Click(object sender, EventArgs e)
	{
	}

	private void TxtDefaultMOQ_TextChanged(object sender, EventArgs e)
	{
		try
		{
			if (!Versioned.IsNumeric(TxtDefaultMOQ.Text.Trim()))
			{
				TxtDefaultMOQ.Text = "";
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

	public void GetTextFileData()
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet == null)
			{
				return;
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			DataTable dataTable2 = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()];
			DataTable dataTable3 = dataSet.Tables["MyDataTable"];
			stringBuilder2.AppendLine("SELECT  tblDefProductPrice.product_Item_id, ");
			stringBuilder2.AppendLine("CASE WHEN IsNull(tbldefLineItems.IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code] ,");
			stringBuilder2.AppendLine(" tblDefProducts.item_name as [Name] ,isnull(Technical_details,'') As TechnicalDetail,case when (tbldefproducts.Pur_Con_factor = 0) then 1 else tbldefproducts.Pur_Con_factor end As ConvrsionFactor,'' as [Delete] ");
			stringBuilder2.AppendLine("FROM         tblDefProductPrice INNER JOIN");
			stringBuilder2.AppendLine("   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN");
			stringBuilder2.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN");
			stringBuilder2.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
			stringBuilder2.AppendLine("tbldefLineItems ON tbldefLineItems.Line_Item_ID = tbldefProducts.Line_Item_ID INNER JOIN");
			stringBuilder2.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
			stringBuilder2.AppendLine("Where tbldefProductPrice.end_date is null ");
			stringBuilder2.AppendLine(" Order by tblDefProductPrice.start_date ");
			dataTable2 = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
			foreach (DataRow row in dataTable3.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[Product code]='" + row[0].ToString().Trim() + "'");
				if (filterDataFromDataTable.Count > 0)
				{
					if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(row[1])))
					{
						if (row[1].ToString().Length < 11)
						{
							DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[ProductCode]='" + row[0].ToString().Trim() + "'");
							if (filterDataFromDataTable2.Count > 0)
							{
								stringBuilder.AppendLine(row[0].ToString() + "   Product already loaded in grid.");
								continue;
							}
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2[0] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Product_item_id"]);
							dataRow2[1] = filterDataFromDataTable[0]["Product Code"].ToString().Trim();
							dataRow2[2] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["Name"]);
							dataRow2[3] = RuntimeHelpers.GetObjectValue(row[1]);
							dataRow2[5] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["ConvrsionFactor"]);
							dataRow2[4] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable[0]["TechnicalDetail"]);
							dataRow2[6] = DBNull.Value;
							dataTable.Rows.Add(dataRow2);
						}
						else
						{
							stringBuilder.AppendLine(row[0].ToString() + "   Quantity can not be consist of more than 10 digits.");
						}
					}
					else
					{
						stringBuilder.AppendLine(row[0].ToString() + "   Quantity can only be consist of decimal values.");
					}
				}
				else
				{
					stringBuilder.AppendLine(row[0].ToString() + "   Invalid product code.");
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
			{
				StreamWriter streamWriter;
				if (!File.Exists(Application.StartupPath + "\\MOQ.txt"))
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\MOQ.txt");
				}
				else
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\MOQ.txt");
					streamWriter.Write("");
				}
				streamWriter.Write(stringBuilder.ToString());
				streamWriter.Flush();
				streamWriter.Close();
				MessageBox.Show("Some products are not loaded.You can see log of products in " + Application.StartupPath + " \\MOQ.txt");
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			ApplyGridSettings();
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
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		if (cboSupplierRecords.SelectedIndex == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSupplierValidation"));
			return;
		}
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading...");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please select text file.");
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
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gstrProductLoaderHelpMOQ"));
			Button button = btnHelp;
			string caption = stringBuilder.ToString();
			Point location = new Point(checked(btnHelp.Location.X + 150), 175);
			Help.ShowPopup(button, caption, location);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
