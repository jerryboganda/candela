using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBatchManagement : Form, IGeneral, IReportsInterface
{
	private enum EnumAllRecords
	{
		ProductCode,
		Product,
		Batch,
		Expiry,
		PackQtySys,
		UnitQtySys,
		TotalQtySys,
		PackQtyPhy,
		UnitQtyPhy,
		TotalQtyPhy,
		Difference,
		productitemid,
		conversionfactor
	}

	public enum EnumGridLineItems
	{
		Selector,
		LineItemID,
		LineItemName,
		LineItemCode,
		ProductCode,
		SortOrder,
		Comments,
		IsReadOnly,
		GLAccountID,
		GLAccountCode,
		GLAccountTitle
	}

	public enum EnumTabs
	{
		TabBatchManagement,
		TabOPBatches
	}

	public enum EnumOPGrid
	{
		ID,
		Code,
		Name,
		Qty,
		ConvFactor,
		BatchNo,
		ExpiryDate,
		BatchDetail
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabBatchManagement")]
	private TabControl _TabBatchManagement;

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

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("GrpOpeningBatches")]
	private GroupBox _GrpOpeningBatches;

	[AccessedThroughProperty("btnLoadProducts")]
	private Button _btnLoadProducts;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("gridOPDetail")]
	private GridEX _gridOPDetail;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("cmbAttribute")]
	private ComboBox _cmbAttribute;

	[AccessedThroughProperty("cmbAttributeOpening")]
	private ComboBox _cmbAttributeOpening;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rdbAllItem")]
	private RadioButton _rdbAllItem;

	[AccessedThroughProperty("rdbDrugItem")]
	private RadioButton _rdbDrugItem;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	private NameValueCollection mobjControlList;

	private DataTable dtBatchDetail;

	private decimal product_item_id;

	private string product_code;

	private string product_name;

	internal virtual TabControl TabBatchManagement
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBatchManagement;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBatchManagement = value;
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
			_TabPage1 = value;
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

	internal virtual Button btnLoad
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoad_Click;
			if (_btnLoad != null)
			{
				_btnLoad.Click -= value2;
			}
			_btnLoad = value;
			if (_btnLoad != null)
			{
				_btnLoad.Click += value2;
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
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

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual GroupBox GrpOpeningBatches
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpOpeningBatches;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpOpeningBatches = value;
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

	internal virtual GridEX gridOPDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _gridOPDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = gridOPDetail_UpdatingCell;
			ColumnActionEventHandler value3 = gridOPDetail_ColumnButtonClick;
			if (_gridOPDetail != null)
			{
				_gridOPDetail.UpdatingCell -= value2;
				_gridOPDetail.ColumnButtonClick -= value3;
			}
			_gridOPDetail = value;
			if (_gridOPDetail != null)
			{
				_gridOPDetail.UpdatingCell += value2;
				_gridOPDetail.ColumnButtonClick += value3;
			}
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

	internal virtual TextBox txtProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtProduct_KeyDown;
			if (_txtProduct != null)
			{
				_txtProduct.KeyDown -= value2;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.KeyDown += value2;
			}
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

	internal virtual ComboBox cmbAttribute
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbAttribute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbAttribute = value;
		}
	}

	internal virtual ComboBox cmbAttributeOpening
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbAttributeOpening;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbAttributeOpening = value;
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

	internal virtual RadioButton rdbAllItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbAllItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbAllItem_CheckedChanged;
			if (_rdbAllItem != null)
			{
				_rdbAllItem.CheckedChanged -= value2;
			}
			_rdbAllItem = value;
			if (_rdbAllItem != null)
			{
				_rdbAllItem.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbDrugItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbDrugItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbDrugItem_CheckedChanged;
			if (_rdbDrugItem != null)
			{
				_rdbDrugItem.CheckedChanged -= value2;
			}
			_rdbDrugItem = value;
			if (_rdbDrugItem != null)
			{
				_rdbDrugItem.CheckedChanged += value2;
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
			uiCtrlProductCode.KeyDownEventHandler obj = txtProductCode_KeyDown;
			uiCtrlProductCode.Product obj2 = txtProductCode_GetProduct;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyDown -= obj;
				_txtProductCode.GetProduct -= obj2;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.KeyDown += obj;
				_txtProductCode.GetProduct += obj2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	public frmBatchManagement()
	{
		base.Load += frmBatchManagement_Load;
		base.KeyDown += frmBatchManagement_KeyDown;
		__ENCAddToList(this);
		dtBatchDetail = new DataTable();
		product_item_id = 0m;
		product_code = "";
		product_name = "";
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
		this.components = new System.ComponentModel.Container();
		Model.ProductControl productControl = new Model.ProductControl();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBatchManagement));
		this.TabBatchManagement = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rdbAllItem = new System.Windows.Forms.RadioButton();
		this.rdbDrugItem = new System.Windows.Forms.RadioButton();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cmbAttribute = new System.Windows.Forms.ComboBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnLoad = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbAttributeOpening = new System.Windows.Forms.ComboBox();
		this.btnLoadProducts = new System.Windows.Forms.Button();
		this.GrpOpeningBatches = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.gridOPDetail = new Janus.Windows.GridEX.GridEX();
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
		this.TabBatchManagement.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPage2.SuspendLayout();
		this.GrpOpeningBatches.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.gridOPDetail).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabBatchManagement.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabBatchManagement.Controls.Add(this.TabPage1);
		this.TabBatchManagement.Controls.Add(this.TabPage2);
		System.Windows.Forms.TabControl tabBatchManagement = this.TabBatchManagement;
		System.Drawing.Point location = new System.Drawing.Point(1, 1);
		tabBatchManagement.Location = location;
		this.TabBatchManagement.Name = "TabBatchManagement";
		this.TabBatchManagement.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBatchManagement2 = this.TabBatchManagement;
		System.Drawing.Size size = new System.Drawing.Size(887, 472);
		tabBatchManagement2.Size = size;
		this.TabBatchManagement.TabIndex = 2;
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(879, 446);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Batch Management";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.rdbAllItem);
		this.GroupBox1.Controls.Add(this.rdbDrugItem);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.Controls.Add(this.btnLoad);
		this.GroupBox1.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(10, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(861, 189);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 84;
		this.GroupBox1.TabStop = false;
		this.rdbAllItem.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbAllItem;
		location = new System.Drawing.Point(98, 12);
		radioButton.Location = location;
		this.rdbAllItem.Name = "rdbAllItem";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbAllItem;
		size = new System.Drawing.Size(64, 17);
		radioButton2.Size = size;
		this.rdbAllItem.TabIndex = 97;
		this.rdbAllItem.Text = "All Items";
		this.rdbAllItem.UseVisualStyleBackColor = true;
		this.rdbDrugItem.AutoSize = true;
		this.rdbDrugItem.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdbDrugItem;
		location = new System.Drawing.Point(6, 12);
		radioButton3.Location = location;
		this.rdbDrugItem.Name = "rdbDrugItem";
		System.Windows.Forms.RadioButton radioButton4 = this.rdbDrugItem;
		size = new System.Drawing.Size(76, 17);
		radioButton4.Size = size;
		this.rdbDrugItem.TabIndex = 96;
		this.rdbDrugItem.TabStop = true;
		this.rdbDrugItem.Text = "Drug Items";
		this.rdbDrugItem.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.cmbAttribute);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(197, 37);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(186, 45);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 95;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Controlled Drugs";
		this.cmbAttribute.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbAttribute;
		location = new System.Drawing.Point(8, 14);
		comboBox.Location = location;
		this.cmbAttribute.Name = "cmbAttribute";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbAttribute;
		size = new System.Drawing.Size(165, 21);
		comboBox2.Size = size;
		this.cmbAttribute.TabIndex = 91;
		this.GroupBox5.Controls.Add(this.txtProductCode);
		this.GroupBox5.Controls.Add(this.txtProduct);
		this.GroupBox5.Controls.Add(this.btnHelp);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox5;
		location = new System.Drawing.Point(6, 36);
		groupBox5.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox5;
		size = new System.Drawing.Size(184, 46);
		groupBox6.Size = size;
		this.GroupBox5.TabIndex = 90;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Product Code";
		this.txtProductCode.AllowHold = false;
		this.txtProductCode.AllowiWeightBarCodeScanning = false;
		this.txtProductCode.ApplyLineItemFilter = false;
		this.txtProductCode.BarcodeType = "";
		this.txtProductCode.batchNo = "";
		this.txtProductCode.ClearAfterSelection = false;
		this.txtProductCode.CombinitionCode = "";
		this.txtProductCode.CombinitionID = 0;
		this.txtProductCode.CombinitionName = "";
		this.txtProductCode.CompleteLengthWhenEmpty = true;
		this.txtProductCode.ConFactor = 1.0;
		this.txtProductCode.CostPrice = 0.0;
		this.txtProductCode.CustomerBarCodeEnabled = false;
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
		location = new System.Drawing.Point(6, 14);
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
		size = new System.Drawing.Size(175, 20);
		obj2.Size = size;
		this.txtProductCode.SizeCode = "";
		this.txtProductCode.SizeID = 0;
		this.txtProductCode.SizeName = "";
		this.txtProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.txtProductCode.Stock = 0.0;
		this.txtProductCode.SupplierID = "";
		this.txtProductCode.TabIndex = 98;
		this.txtProductCode.Tag = "";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.Visible = false;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.TextBox textBox = this.txtProduct;
		location = new System.Drawing.Point(5, 14);
		textBox.Location = location;
		this.txtProduct.Name = "txtProduct";
		System.Windows.Forms.TextBox textBox2 = this.txtProduct;
		size = new System.Drawing.Size(156, 20);
		textBox2.Size = size;
		this.txtProduct.TabIndex = 19;
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(160, 13);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 20;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		System.Windows.Forms.Button button3 = this.btnLoad;
		location = new System.Drawing.Point(387, 43);
		button3.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button4 = this.btnLoad;
		size = new System.Drawing.Size(121, 34);
		button4.Size = size;
		this.btnLoad.TabIndex = 88;
		this.btnLoad.Text = "Load";
		this.btnLoad.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		this.GroupBox4.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(6, 86);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(375, 95);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 83;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss tt";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(191, 20);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(178, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 91;
		this.dtpFromDate.CustomFormat = "dd-MMM-yyyy   hh:mm:ss tt";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 20);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(177, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 90;
		System.Windows.Forms.Button button5 = this.btnGenerateReport;
		location = new System.Drawing.Point(233, 46);
		button5.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button6 = this.btnGenerateReport;
		size = new System.Drawing.Size(137, 34);
		button6.Size = size;
		this.btnGenerateReport.TabIndex = 89;
		this.btnGenerateReport.Text = "Batch Wise Stock Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(10, 192);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(861, 248);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 83;
		this.GroupBox2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(849, 27);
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
		location = new System.Drawing.Point(6, 51);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(849, 191);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 22;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPage2.Controls.Add(this.Label1);
		this.TabPage2.Controls.Add(this.cmbAttributeOpening);
		this.TabPage2.Controls.Add(this.btnLoadProducts);
		this.TabPage2.Controls.Add(this.GrpOpeningBatches);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(879, 446);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "Batch Insertion for opening stock";
		this.TabPage2.UseVisualStyleBackColor = true;
		this.Label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(447, 419);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(88, 13);
		label2.Size = size;
		this.Label1.TabIndex = 93;
		this.Label1.Text = "Controlled Drugs:";
		this.cmbAttributeOpening.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmbAttributeOpening.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbAttributeOpening;
		location = new System.Drawing.Point(543, 414);
		comboBox3.Location = location;
		this.cmbAttributeOpening.Name = "cmbAttributeOpening";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbAttributeOpening;
		size = new System.Drawing.Size(165, 21);
		comboBox4.Size = size;
		this.cmbAttributeOpening.TabIndex = 92;
		this.btnLoadProducts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnLoadProducts;
		location = new System.Drawing.Point(729, 414);
		button7.Location = location;
		this.btnLoadProducts.Name = "btnLoadProducts";
		System.Windows.Forms.Button button8 = this.btnLoadProducts;
		size = new System.Drawing.Size(134, 23);
		button8.Size = size;
		this.btnLoadProducts.TabIndex = 1;
		this.btnLoadProducts.Text = "Load Products";
		this.btnLoadProducts.UseVisualStyleBackColor = true;
		this.GrpOpeningBatches.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GrpOpeningBatches.Controls.Add(this.UiCtrlGridBar2);
		this.GrpOpeningBatches.Controls.Add(this.gridOPDetail);
		System.Windows.Forms.GroupBox grpOpeningBatches = this.GrpOpeningBatches;
		location = new System.Drawing.Point(3, 6);
		grpOpeningBatches.Location = location;
		this.GrpOpeningBatches.Name = "GrpOpeningBatches";
		System.Windows.Forms.GroupBox grpOpeningBatches2 = this.GrpOpeningBatches;
		size = new System.Drawing.Size(871, 402);
		grpOpeningBatches2.Size = size;
		this.GrpOpeningBatches.TabIndex = 0;
		this.GrpOpeningBatches.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(5, 13);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.gridOPDetail;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(849, 27);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 25;
		this.UiCtrlGridBar2.TabStop = false;
		this.gridOPDetail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.gridOPDetail.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.gridOPDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.gridOPDetail.GroupByBoxVisible = false;
		this.gridOPDetail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.gridOPDetail;
		location = new System.Drawing.Point(11, 46);
		gridEX3.Location = location;
		this.gridOPDetail.Name = "gridOPDetail";
		this.gridOPDetail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.gridOPDetail.ShowEmptyFields = false;
		Janus.Windows.GridEX.GridEX gridEX4 = this.gridOPDetail;
		size = new System.Drawing.Size(849, 350);
		gridEX4.Size = size;
		this.gridOPDetail.TabIndex = 24;
		this.gridOPDetail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.gridOPDetail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		location = new System.Drawing.Point(0, 476);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(888, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(831, 4);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button10.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button11 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button12.Location = location;
		System.Windows.Forms.Button button13 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button13.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button14 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button15.Location = location;
		System.Windows.Forms.Button button16 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button16.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button17 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button18.Location = location;
		System.Windows.Forms.Button button19 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button19.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button20 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button22.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button23 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button24 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button25.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button26 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button28.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button29 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button29.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button30 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button30.Location = location;
		System.Windows.Forms.Button button31 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button31.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button32 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button33 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button33.Location = location;
		System.Windows.Forms.Button button34 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button34.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button35 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button35.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button36 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button36.Location = location;
		System.Windows.Forms.Button button37 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button37.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button38 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(888, 531);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabBatchManagement);
		this.KeyPreview = true;
		this.Name = "frmBatchManagement";
		this.Text = resources.GetString("$this.Text");
		this.TabBatchManagement.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		this.GrpOpeningBatches.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.gridOPDetail).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "OP", TextCompare: false) == 0)
			{
				gridOPDetail.RootTable.Columns[0].Visible = false;
				gridOPDetail.RootTable.Columns[2].Caption = "Product Name";
				gridOPDetail.RootTable.Columns[1].Caption = "Product Code";
				gridOPDetail.RootTable.Columns[5].Caption = "Batch No";
				gridOPDetail.RootTable.Columns[5].Width = 200;
				gridOPDetail.RootTable.Columns[6].Caption = "Expiry Date";
				gridOPDetail.RootTable.Columns[7].Caption = "Batch Detail";
				gridOPDetail.RootTable.Columns[3].Caption = "Quantity";
				gridOPDetail.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				gridOPDetail.RootTable.Columns[1].EditType = EditType.NoEdit;
				gridOPDetail.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				gridOPDetail.RootTable.Columns[2].EditType = EditType.NoEdit;
				gridOPDetail.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				gridOPDetail.RootTable.Columns[2].Width = 300;
				gridOPDetail.RootTable.Columns[3].EditType = EditType.NoEdit;
				gridOPDetail.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
				gridOPDetail.RootTable.Columns[7].EditType = EditType.NoEdit;
				gridOPDetail.RootTable.Columns[7].ButtonDisplayMode = CellButtonDisplayMode.Always;
				gridOPDetail.RootTable.Columns[7].Selectable = true;
				gridOPDetail.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
				gridOPDetail.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				gridOPDetail.RootTable.Columns[7].ButtonStyle = ButtonStyle.ButtonCell;
				gridOPDetail.RootTable.Columns[4].Visible = false;
				gridOPDetail.RootTable.Columns[6].FormatString = "dd/MMM/yyyy";
				return;
			}
			grdAllRecords.RootTable.Columns[1].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[2].Caption = "Batch";
			grdAllRecords.RootTable.Columns[0].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[3].Caption = "Expiry Date";
			grdAllRecords.RootTable.Columns[4].Caption = "Pack Qty (Sys)";
			grdAllRecords.RootTable.Columns[5].Caption = "Unit Qty (Sys)";
			grdAllRecords.RootTable.Columns[6].Caption = "Total Qty (Sys)";
			grdAllRecords.RootTable.Columns[7].Caption = "Pack Qty (Phy)";
			grdAllRecords.RootTable.Columns[8].Caption = "Unit Qty (Phy)";
			grdAllRecords.RootTable.Columns[9].Caption = "Total Qty (Phy)";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "dd-MMM-yyyy";
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[10].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = "";
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[10].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[6].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[10].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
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
			string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) != 0)
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
				{
					btnSave.Enabled = false;
				}
				else if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
			}
			else if (mobjControlList["btnSave"] == null)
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
		DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()]).Copy();
		cmbAttribute.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name";
		cmbAttribute.ValueMember = "ProductVariable3 ID";
		cmbAttribute.DataSource = dataSource;
		DataTable dataSource2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductVariable3List.ToString()]).Copy();
		cmbAttributeOpening.DisplayMember = global::Utility.Utility.GetSystemConfigurationValue("Life Type") + " Name";
		cmbAttributeOpening.ValueMember = "ProductVariable3 ID";
		cmbAttributeOpening.DataSource = dataSource2;
		dataSource = null;
		dataSource2 = null;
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
			dtBatchDetail = new DataTable();
			if (dtBatchDetail.Columns.Count == 0)
			{
				DataColumn column = new DataColumn("BatchNo", typeof(string));
				dtBatchDetail.Columns.Add(column);
				DataColumn column2 = new DataColumn("ExpiryDate", typeof(DateTime));
				dtBatchDetail.Columns.Add(column2);
				DataColumn column3 = new DataColumn("Quantity", typeof(double));
				dtBatchDetail.Columns.Add(column3);
				DataColumn column4 = new DataColumn("ProductItemID", typeof(int));
				dtBatchDetail.Columns.Add(column4);
			}
			DataTable dataTable = (DataTable)gridOPDetail.DataSource;
			foreach (DataRow row in MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Rows)
			{
				DataRow dataRow2 = dtBatchDetail.NewRow();
				dataRow2["BatchNo"] = row["BatchNo"].ToString();
				dataRow2["ExpiryDate"] = RuntimeHelpers.GetObjectValue(row["ExpiryDate"]);
				dataRow2["Quantity"] = RuntimeHelpers.GetObjectValue(row["Quantity"]);
				dataRow2["ProductItemID"] = RuntimeHelpers.GetObjectValue(row["ProductItemID"]);
				dtBatchDetail.Rows.Add(dataRow2);
			}
			foreach (DataRow row2 in dataTable.Rows)
			{
				DataRow[] array = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select("ProductItemID=" + row2[0].ToString());
				if (array.Length == 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[5].ToString(), string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[6].ToString(), string.Empty, TextCompare: false) != 0) ? true : false))
				{
					DataRow dataRow4 = dtBatchDetail.NewRow();
					dataRow4["BatchNo"] = row2[5].ToString();
					dataRow4["ExpiryDate"] = RuntimeHelpers.GetObjectValue(row2[6]);
					dataRow4["Quantity"] = RuntimeHelpers.GetObjectValue(row2[3]);
					dataRow4["ProductItemID"] = RuntimeHelpers.GetObjectValue(row2[0]);
					dtBatchDetail.Rows.Add(dataRow4);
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			StringBuilder stringBuilder = new StringBuilder();
			string text = " tblDefProductPrice.end_date is null";
			if (cmbAttributeOpening.SelectedIndex > 0)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " And tbldefproducts.product_life_type = ", cmbAttributeOpening.SelectedValue));
			}
			SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "sp_stock";
			sqlCommand.Connection = connection;
			sqlCommand.CommandTimeout = 2000;
			sqlCommand.Parameters.Add("@todate", SqlDbType.DateTime);
			sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int);
			sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, 4000);
			sqlCommand.Parameters["@todate"].Value = Conversions.ToString(DateTime.Now.Date) + " 23:59:59";
			sqlCommand.Parameters["@ShopId"].Value = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			sqlCommand.Parameters["@StrCriteria"].Value = text;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataTable dataTable = new DataTable("GetRecords");
			sqlDataAdapter.Fill(dataTable);
			sqlCommand.Dispose();
			sqlCommand = null;
			DataTable dataTable2 = new DataTable();
			string[] columnNames = new string[5] { "Product_item_id", "ProductCode", "item_name", "closingstock", "Pur_con_Factor" };
			dataTable2 = dataTable.DefaultView.ToTable("dd", distinct: false, columnNames);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "closingstock>0");
			DataTable dataTable3 = filterDataFromDataTable.ToTable();
			DataColumn column = new DataColumn("BatchNo", typeof(string));
			dataTable3.Columns.Add(column);
			DataColumn column2 = new DataColumn("ExpiryDate", typeof(DateTime));
			dataTable3.Columns.Add(column2);
			DataColumn column3 = new DataColumn("BatchDetail", typeof(string));
			dataTable3.Columns.Add(column3);
			dataTable3.Columns[7].Expression = "'Batch Detail'";
			DataView dataView = new DataView(dataTable3);
			dataView.Sort = "ProductCode ASC";
			DataTable dataSource = dataView.ToTable();
			gridOPDetail.DataSource = dataSource;
			gridOPDetail.RetrieveStructure();
			ApplyGridSettings("OP");
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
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
		checked
		{
			try
			{
				DataTable dataTable = (DataTable)gridOPDetail.DataSource;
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
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][5].ToString(), string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][6].ToString(), string.Empty, TextCompare: false) == 0) ? true : false)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdExpryDateReq"));
						gridOPDetail.MoveLast();
						gridOPDetail.Focus();
						gridOPDetail.Col = 6;
						return false;
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][6].ToString(), string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num2][5].ToString(), string.Empty, TextCompare: false) == 0) ? true : false)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdBatchNoReq"));
						gridOPDetail.MoveLast();
						gridOPDetail.Focus();
						gridOPDetail.Col = 5;
						return false;
					}
					num2++;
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
			MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = null;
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

	private void frmBatchManagement_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ReSetControls();
			try
			{
				int result = 0;
				int.TryParse(Convert.ToString(global::Utility.Utility.GetSystemConfigurationValue("DataViewLimitation")), out result);
				if (result > 0)
				{
					NameValueCollection formSecurityControls = ModUtlGlobalFunctions.GetFormSecurityControls("frmDefSecurityUser");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			dtpFromDate.Value = Conversions.ToDate(dtpFromDate.Value.ToString("yyyy-MM-dd 00:00:01"));
			dtpToDate.Value = Conversions.ToDate(dtpToDate.Value.ToString("yyyy-MM-dd 23:59:59"));
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void txtProductFrom_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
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

	private void frmBatchManagement_KeyDown(object sender, KeyEventArgs e)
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

	private void btnLoad_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "select a.Product_code,a.item_name, a.batchno,a.expirydate, sum(convert(int,(a.Quantity/case when (a.conversionfactor=0 or a.conversionfactor is null)  then 1 else a.conversionfactor end))) as PackQuantity,sum(convert(int,(a.Quantity%case when (a.conversionfactor=0 or a.conversionfactor is null)   then 1 else a.conversionfactor end))) as UnitQuantity,sum(a.Quantity) as TotalQty, null as PhyPack, null as PhyUnit,  0 as PhyTotal, 0 as Difference, a.productitemid,isnull(a.conversionfactor,0) as conversionfactor from  (select p.Product_code,p.item_name,batchno,expirydate, sum(Quantity) as Quantity, TransactionType, productitemid , p.pur_con_factor as ConversionFactor  from tblbatchdetail bd inner join tblproductitem pit on bd.productitemid = pit.product_item_id  inner join tbldefproducts p on p.product_id = pit.product_id ";
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProduct.Text.Trim(), string.Empty, TextCompare: false) != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductCode.txtProductCode.Text, string.Empty, TextCompare: false) != 0))
			{
				string[] array = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProduct.Text, string.Empty, TextCompare: false) == 0) ? txtProductCode.txtProductCode.Text.Trim().Split('-') : txtProduct.Text.Trim().Split('='));
				text = text + " AND  p.Product_number =  '" + array[0].ToString().Trim() + "'";
			}
			if (cmbAttribute.SelectedIndex > 0)
			{
				text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " Where p.product_life_type = ", cmbAttribute.SelectedValue));
			}
			text += " group by Product_code,TransactionType,batchno, expirydate,productitemid,p.item_name, p.pur_con_factor) a ";
			text += " group by a.productItemID, a.product_code,a.item_name,a.batchNo,a.expiryDate,a.conversionfactor ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.AllowEdit = InheritableBoolean.True;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		checked
		{
			if (TabBatchManagement.SelectedIndex == 0)
			{
				if (grdAllRecords.RowCount != 0)
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					if (dialogResult != DialogResult.Yes)
					{
						return;
					}
					try
					{
						DataTable objDataTable = (DataTable)grdAllRecords.DataSource;
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "Difference <> 0");
						int num = filterDataFromDataTable.ToTable().Rows.Count - 1;
						int num2 = 0;
						string right = default(string);
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							string text = "";
							double num5 = Conversion.Val(filterDataFromDataTable.ToTable().Rows[num2][10].ToString() + "");
							if (Conversion.Val(filterDataFromDataTable.ToTable().Rows[num2][10].ToString() + "") != 0.0)
							{
								int shopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
								string left = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f");
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
								{
									DataRow dataRow = new DALReports().ReturnDataRow("select top 1 doctorname from tblBatchDetail where ExpiryDate < '" + DateTime.Now.Date.AddDays(-10.0).Date.ToString("yyyy-MM-dd") + "' and TransactionType='Sales' and doctorName is not null ");
									right = ((dataRow == null) ? "Dummy" : Conversions.ToString(dataRow[0]));
								}
								if (num5 > 0.0)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
									{
										text = "select isnull(MAX(CAST(Replace(REPLACE(REPLACE(TransactionRefNo, 'R', ''), '', ''),'D','') as int)),0) + 1 from tblBatchDetail where TransactionType = '" + global::Utility.Utility.EnumBatchType.SalesReturn.ToString() + "'";
										int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblBatchDetail (TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,ConversionFactor, TimeStamp,TransactionDetailID,doctorName)   Values ( '" + global::Utility.Utility.EnumBatchType.SalesReturn, "',"), filterDataFromDataTable.ToTable().Rows[num2]["ProductItemID"]), ",'"), filterDataFromDataTable.ToTable().Rows[num2]["BatchNo"]), "','"), Conversions.ToDate(filterDataFromDataTable.ToTable().Rows[num2]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), num5), " , "), shopID), ",'"), num6), "R',"), filterDataFromDataTable.ToTable().Rows[num2]["conversionfactor"]), ", getdate(),0,'"), right), "')  "));
									}
									else
									{
										text = "select isnull(MAX(CAST(Replace(REPLACE(REPLACE(TransactionRefNo, 'R', ''), '', ''),'D','') as int)),0) + 1 from tblBatchDetail where TransactionType = '" + global::Utility.Utility.EnumBatchType.STRRecv.ToString() + "'";
										int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblBatchDetail (TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,ConversionFactor, TimeStamp,TransactionDetailID)   Values ( '" + global::Utility.Utility.EnumBatchType.STRRecv, "',"), filterDataFromDataTable.ToTable().Rows[num2]["ProductItemID"]), ",'"), filterDataFromDataTable.ToTable().Rows[num2]["BatchNo"]), "','"), Conversions.ToDate(filterDataFromDataTable.ToTable().Rows[num2]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), num5), " , "), shopID), ",'"), num6), "R',"), filterDataFromDataTable.ToTable().Rows[num2]["conversionfactor"]), ", getdate(),0)  "));
									}
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
								}
								else if (num5 < 0.0)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "1", TextCompare: false) == 0)
									{
										text = "select isnull(MAX(CAST(Replace(REPLACE(REPLACE(TransactionRefNo, 'D', ''), '', ''),'R','') as int)),0) + 1 from tblBatchDetail where TransactionType = '" + global::Utility.Utility.EnumBatchType.Sales.ToString() + "'";
										int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblBatchDetail (TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,ConversionFactor, TimeStamp,TransactionDetailID,DoctorName)   Values ( '" + global::Utility.Utility.EnumBatchType.Sales, "',"), filterDataFromDataTable.ToTable().Rows[num2]["ProductItemID"]), ",'"), filterDataFromDataTable.ToTable().Rows[num2]["BatchNo"]), "','"), Conversions.ToDate(filterDataFromDataTable.ToTable().Rows[num2]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), num5), " , "), shopID), ",'"), num6), "R',"), filterDataFromDataTable.ToTable().Rows[num2]["conversionfactor"]), ", getdate(),0,'"), right), "')  "));
									}
									else
									{
										text = "select isnull(MAX(CAST(Replace(REPLACE(REPLACE(TransactionRefNo, 'D', ''), '', ''),'R','') as int)),0) + 1 from tblBatchDetail where TransactionType = '" + global::Utility.Utility.EnumBatchType.STRDisp.ToString() + "'";
										int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text, null));
										text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblBatchDetail (TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,ConversionFactor, TimeStamp, TransactionDetailID)   Values ('" + global::Utility.Utility.EnumBatchType.STRDisp, "',"), filterDataFromDataTable.ToTable().Rows[num2]["ProductItemID"]), ",'"), filterDataFromDataTable.ToTable().Rows[num2]["BatchNo"]), "','"), Conversions.ToDate(filterDataFromDataTable.ToTable().Rows[num2]["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), num5), " , "), shopID), ",'"), num6), "D',"), filterDataFromDataTable.ToTable().Rows[num2]["conversionfactor"]), ", getdate(),0)  "));
									}
									SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text, null);
								}
							}
							num2++;
						}
						ModUtlGlobalFunctions.ExportToCSV(CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh-mm-ss tt"), "SaveBatchAudit", grdAllRecords);
						grdAllRecords.DataSource = null;
						ModUtlGlobalFunctions.ShowInformationMessage("Record has been saved successfully.");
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
				ModUtlGlobalFunctions.ShowErrorMessage("There must be at least one record to save");
			}
			else
			{
				if (gridOPDetail.RowCount != 0)
				{
					if (!IsValidate(global::Utility.Utility.EnumDataMode.New))
					{
						return;
					}
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					if (dialogResult2 != DialogResult.Yes)
					{
						return;
					}
					try
					{
						FillModel();
						foreach (DataRow row in dtBatchDetail.Rows)
						{
							string text2 = "";
							int shopID2 = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
							text2 = "select isnull(MAX(CAST(REPLACE(TransactionRefNo, 'OP', '') as int)),0) + 1 from tblBatchDetail where TransactionType = '" + global::Utility.Utility.EnumBatchType.GRN.ToString() + "'";
							int num7 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, text2, null));
							text2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Insert into tblBatchDetail (TransactionType,ProductItemID,BatchNo,ExpiryDate,Quantity,ShopID,TransactionRefNo,ConversionFactor, TimeStamp, TransactionDetailID)   Values ('" + global::Utility.Utility.EnumBatchType.GRN, "',"), row["ProductItemID"]), ",'"), row["BatchNo"].ToString().Replace("'", "''")), "','"), Conversions.ToDate(row["ExpiryDate"]).ToString("yyyy-MM-dd")), "', "), " "), row["Quantity"]), " , "), shopID2), ",'"), num7), "OP',1, getdate(),0)  "));
							SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, text2, null);
						}
						gridOPDetail.DataSource = null;
						ModUtlGlobalFunctions.ShowInformationMessage("Record has been saved successfully.");
						return;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
						return;
					}
				}
				ModUtlGlobalFunctions.ShowErrorMessage("There must be at least one record to save");
			}
		}
	}

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		if ((e.Column.Index == 8) | (e.Column.Index == 7))
		{
			grdAllRecords.SetValue(9, Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(grdAllRecords.GetValue(7).ToString() + ""), Interaction.IIf(Conversion.Val(grdAllRecords.GetValue(12).ToString() + "") == 0.0, 1, Conversion.Val(grdAllRecords.GetValue(12).ToString() + ""))), Conversion.Val(grdAllRecords.GetValue(8).ToString() + "")));
			grdAllRecords.SetValue(10, Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Conversion.Val(grdAllRecords.GetValue(7).ToString() + ""), Interaction.IIf(Conversion.Val(grdAllRecords.GetValue(12).ToString() + "") == 0.0, 1, Conversion.Val(grdAllRecords.GetValue(12).ToString() + ""))), Conversion.Val(grdAllRecords.GetValue(8).ToString() + "")), Conversion.Val(grdAllRecords.GetValue(6).ToString() + "")));
		}
		if (e.Column.Index == 9)
		{
			if (Conversion.Val(grdAllRecords.GetValue(12).ToString() + "") > 1.0)
			{
				grdAllRecords.SetValue(8, Conversion.Val(grdAllRecords.GetValue(9).ToString() + "") % Conversion.Val(grdAllRecords.GetValue(12).ToString() + ""));
				grdAllRecords.SetValue(7, Microsoft.VisualBasic.CompilerServices.Operators.IntDivideObject(Conversion.Val(grdAllRecords.GetValue(9).ToString() + ""), Interaction.IIf(Conversion.Val(grdAllRecords.GetValue(12).ToString() + "") == 0.0, 1, Conversion.Val(grdAllRecords.GetValue(12).ToString() + ""))));
				grdAllRecords.SetValue(10, Conversion.Val(grdAllRecords.GetValue(7).ToString() + "") * Conversion.Val(grdAllRecords.GetValue(12).ToString() + "") + Conversion.Val(grdAllRecords.GetValue(8).ToString() + "") - Conversion.Val(grdAllRecords.GetValue(6).ToString() + ""));
			}
			else
			{
				grdAllRecords.SetValue(8, Conversion.Val(grdAllRecords.GetValue(9).ToString() + ""));
				grdAllRecords.SetValue(7, 0);
				grdAllRecords.SetValue(10, Conversion.Val(grdAllRecords.GetValue(7).ToString() + "") * Conversion.Val(grdAllRecords.GetValue(12).ToString() + "") + Conversion.Val(grdAllRecords.GetValue(8).ToString() + "") - Conversion.Val(grdAllRecords.GetValue(6).ToString() + ""));
			}
		}
	}

	private void btnAllLineItems_Click(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnInvertLineItems_Click(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadProducts_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = new DataTable();
			if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Count == 0)
			{
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "ProductItemId";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "BatchNo";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(DateTime);
				dataColumn3.ColumnName = "ExpiryDate";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				dataColumn4.ColumnName = "Pack Qty";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn5.ColumnName = "Factor";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(double);
				dataColumn6.ColumnName = "Unit Qty";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(double);
				dataColumn7.ColumnName = "Available Qty";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(double);
				dataColumn8.ColumnName = "Quantity";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn8);
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(string);
				dataColumn9.ColumnName = "Delete";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn9);
				DataColumn dataColumn10 = new DataColumn();
				dataColumn10.DataType = typeof(int);
				dataColumn10.ColumnName = "TransactionDetailID";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn10);
			}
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

	private void gridOPDetail_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e == null || e.Column.Index != 7)
			{
				return;
			}
			if (MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null)
			{
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail = new DataTable();
				DataColumn dataColumn = new DataColumn();
				dataColumn.DataType = typeof(int);
				dataColumn.ColumnName = "ProductItemId";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn);
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(string);
				dataColumn2.ColumnName = "BatchNo";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn2);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(DateTime);
				dataColumn3.ColumnName = "ExpiryDate";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn3);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				dataColumn4.ColumnName = "Pack Qty";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn4);
				DataColumn dataColumn5 = new DataColumn();
				dataColumn5.DataType = typeof(double);
				dataColumn5.ColumnName = "Factor";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn5);
				DataColumn dataColumn6 = new DataColumn();
				dataColumn6.DataType = typeof(double);
				dataColumn6.ColumnName = "Unit Qty";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn6);
				DataColumn dataColumn7 = new DataColumn();
				dataColumn7.DataType = typeof(double);
				dataColumn7.ColumnName = "Available Qty";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn7);
				DataColumn dataColumn8 = new DataColumn();
				dataColumn8.DataType = typeof(double);
				dataColumn8.ColumnName = "Quantity";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn8);
				DataColumn dataColumn9 = new DataColumn();
				dataColumn9.DataType = typeof(string);
				dataColumn9.ColumnName = "Delete";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn9);
				DataColumn dataColumn10 = new DataColumn();
				dataColumn10.DataType = typeof(int);
				dataColumn10.ColumnName = "TransactionDetailID";
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Columns.Add(dataColumn10);
			}
			DataRow[] array = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemId=", gridOPDetail.GetValue(0))));
			if (array.Length == 0)
			{
				DataRow dataRow = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.NewRow();
				dataRow["ProductItemId"] = Convert.ToInt32(RuntimeHelpers.GetObjectValue(gridOPDetail.GetValue(0)));
				dataRow["BatchNo"] = gridOPDetail.GetValue(5).ToString();
				dataRow["Available Qty"] = 0;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridOPDetail.GetValue(6).ToString(), string.Empty, TextCompare: false) != 0)
				{
					dataRow["ExpiryDate"] = RuntimeHelpers.GetObjectValue(gridOPDetail.GetValue(6));
				}
				dataRow["Pack Qty"] = 0;
				dataRow["Quantity"] = RuntimeHelpers.GetObjectValue(gridOPDetail.GetValue(3));
				dataRow["Unit Qty"] = RuntimeHelpers.GetObjectValue(gridOPDetail.GetValue(3));
				dataRow["Factor"] = RuntimeHelpers.GetObjectValue(gridOPDetail.GetValue(4));
				dataRow["TransactionDetailID"] = 0;
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Rows.Add(dataRow);
				MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.AcceptChanges();
			}
			BatchProductDetail batchProductDetail = new BatchProductDetail();
			batchProductDetail.productItemId = Convert.ToInt32(gridOPDetail.GetValue(0).ToString());
			batchProductDetail.productName = gridOPDetail.GetValue(2).ToString();
			batchProductDetail.productCode = gridOPDetail.GetValue(1).ToString();
			batchProductDetail.factor = Conversions.ToInteger(Interaction.IIf(Conversions.ToDouble(gridOPDetail.GetValue(4).ToString()) == 0.0, 1, gridOPDetail.GetValue(4).ToString()));
			batchProductDetail.unitQty = Conversions.ToDouble(gridOPDetail.GetValue(3).ToString());
			batchProductDetail.packQty = 0.0;
			batchProductDetail.totalQty = (double)batchProductDetail.factor * batchProductDetail.unitQty;
			batchProductDetail.isPack = false;
			batchProductDetail.transactionRefId = 0;
			batchProductDetail.transactionType = global::Utility.Utility.EnumBatchType.GRN.ToString();
			frmBatchDetailGRR frmBatchDetailGRR2 = new frmBatchDetailGRR(batchProductDetail);
			frmBatchDetailGRR2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmBatchDetailGRR2, frmBatchDetailGRR2.Name);
			frmBatchDetailGRR2.ShowDialog();
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmBatchDetailGRR2.BatchNo, string.Empty, TextCompare: false) != 0 && DateTime.Compare(frmBatchDetailGRR2.ExpiryDate, DateTime.MinValue) != 0) ? true : false)
			{
				gridOPDetail.CurrentRow.Cells[5].Value = frmBatchDetailGRR2.BatchNo;
				gridOPDetail.CurrentRow.Cells[6].Value = frmBatchDetailGRR2.ExpiryDate;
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

	private void gridOPDetail_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (!((e.Column.Index == 5) | (e.Column.Index == 6)) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), e.InitialValue.ToString(), TextCompare: false) == 0 || MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail == null)
			{
				return;
			}
			DataRow[] array = MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("ProductItemID=", gridOPDetail.CurrentRow.Cells[0].Value), "")));
			if (array.Length > 1)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				return;
			}
			DataRow[] array2 = array;
			foreach (DataRow dataRow in array2)
			{
				dataRow.Delete();
			}
			MyProject.Forms.frmPurchaseReturn.dtProductBatchDetail.AcceptChanges();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProduct_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				MyProject.Forms.frmHelp.ShowDialog();
				if ((decimal.Compare(rptControlDrugReport.product_item_id, 0m) != 0 || Strings.Len(txtProduct.Text) <= 0) && 0 == 0)
				{
					product_item_id = rptControlDrugReport.product_item_id;
					product_code = rptControlDrugReport.product_code;
					product_name = rptControlDrugReport.product_name;
					txtProduct.Text = product_code;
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.frmHelp.ShowDialog();
			if ((decimal.Compare(rptControlDrugReport.product_item_id, 0m) != 0 || Strings.Len(txtProduct.Text) <= 0) && 0 == 0)
			{
				product_item_id = rptControlDrugReport.product_item_id;
				product_code = rptControlDrugReport.product_code;
				product_name = rptControlDrugReport.product_name;
				txtProduct.Text = product_code;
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
			FunAddReportPramaters();
			rptViewer rptViewer2 = new rptViewer();
			rptViewer2.Text = Text;
			rptViewer2.Show();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
			hashtable.Add("ReportPath", "\\Audit Reports\\rptBatchManagement.rpt");
			hashtable.Add("@FromDate", dtpFromDate.Value.ToString("yyyy-MM-dd hh:mm:ss tt"));
			hashtable.Add("@ToDate", dtpToDate.Value.ToString("yyyy-MM-dd hh:mm:ss tt"));
			hashtable.Add("@QtyRound", global::Utility.Utility.gintQtyRound);
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void rdbDrugItem_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!rdbDrugItem.Checked)
			{
				rdbAllItem.Checked = true;
				txtProductCode.Visible = true;
				txtProduct.Visible = false;
				btnHelp.Visible = false;
				txtProduct.Text = string.Empty;
			}
			else
			{
				txtProductCode.Visible = false;
				txtProduct.Visible = true;
				btnHelp.Visible = true;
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

	private void rdbAllItem_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (!rdbAllItem.Checked)
			{
				rdbDrugItem.Checked = true;
				txtProductCode.txtProductCode.Text = string.Empty;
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

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetDetailRecords();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F1)
			{
				txtProductCode.Focus();
				txtProductCode.txtProductCode.SelectAll();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void GetDetailRecords(string Condition = "")
	{
		try
		{
			product_item_id = new decimal(txtProductCode.ProductItemID);
			product_code = txtProductCode.ProductCode;
			product_name = txtProductCode.ProductName;
			txtProductCode.txtProductCode.Text = product_code;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
