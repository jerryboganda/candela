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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmManageVendorCost : Form, IGeneral
{
	public enum EnumGridChangeProductCostPrice
	{
		ProductItemId,
		ProductCode,
		ProductName,
		Sizes,
		Combinations,
		RRate,
		CRate,
		VendorCost,
		DiscPercentage,
		Disc,
		PurchaseQty,
		FOC,
		NetCost,
		IsExists,
		Delete
	}

	public enum EnumGridLineItems
	{
		Selector,
		LineItemId,
		LineItemCode
	}

	public enum EnumGridProductInfo
	{
		Selector,
		ProductItemId,
		ProductCode
	}

	public enum EnumCboActions
	{
		SelectVal,
		Per_Of_RetailPrice,
		Per_Of_CostPrice,
		Flate_Increament,
		Flate_Decreament,
		Latest_GRN_Net_Purchase_price
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPriceChange")]
	private TabControl _TabPriceChange;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnMoveNext")]
	private Button _btnMoveNext;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("TabPgChangePrice")]
	private TabPage _TabPgChangePrice;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnSetAllZero")]
	private Button _btnSetAllZero;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("btnGeneratePrice")]
	private Button _btnGeneratePrice;

	[AccessedThroughProperty("txtValue")]
	private TextBox _txtValue;

	[AccessedThroughProperty("cboActions")]
	private ComboBox _cboActions;

	[AccessedThroughProperty("lblValue")]
	private Label _lblValue;

	[AccessedThroughProperty("lblActions")]
	private Label _lblActions;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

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

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private NameValueCollection mobjControlList;

	private ProductItem mobjModel;

	private List<ProductItem> lstProductItems;

	private string strProductItems;

	private int ZCount;

	private int intPkId;

	private bool SaveAllData;

	internal virtual TabControl TabPriceChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPriceChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabPriceChange_Selecting;
			if (_TabPriceChange != null)
			{
				_TabPriceChange.Selecting -= value2;
			}
			_TabPriceChange = value;
			if (_TabPriceChange != null)
			{
				_TabPriceChange.Selecting += value2;
			}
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

	internal virtual Button btnMoveNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMoveNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMoveNext_Click;
			if (_btnMoveNext != null)
			{
				_btnMoveNext.Click -= value2;
			}
			_btnMoveNext = value;
			if (_btnMoveNext != null)
			{
				_btnMoveNext.Click += value2;
			}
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

	internal virtual TabPage TabPgChangePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgChangePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgChangePrice = value;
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

	internal virtual Button btnSetAllZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSetAllZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSetAllZero_Click;
			if (_btnSetAllZero != null)
			{
				_btnSetAllZero.Click -= value2;
			}
			_btnSetAllZero = value;
			if (_btnSetAllZero != null)
			{
				_btnSetAllZero.Click += value2;
			}
		}
	}

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
		}
	}

	internal virtual Button btnGeneratePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratePrice_Click;
			if (_btnGeneratePrice != null)
			{
				_btnGeneratePrice.Click -= value2;
			}
			_btnGeneratePrice = value;
			if (_btnGeneratePrice != null)
			{
				_btnGeneratePrice.Click += value2;
			}
		}
	}

	internal virtual TextBox txtValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtValue = value;
		}
	}

	internal virtual ComboBox cboActions
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboActions_SelectedIndexChanged;
			if (_cboActions != null)
			{
				_cboActions.SelectedIndexChanged -= value2;
			}
			_cboActions = value;
			if (_cboActions != null)
			{
				_cboActions.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblValue = value;
		}
	}

	internal virtual Label lblActions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblActions = value;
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
			UpdatingCellEventHandler value3 = grdAllRecords_UpdatingCell;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.UpdatingCell -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.UpdatingCell += value3;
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
			_chkHoldProduct = value;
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

	internal virtual uiCtrlProductCode txtProduct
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
			uiCtrlProductCode.Product obj = txtProduct_GetProduct;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct -= obj;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct += obj;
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

	public frmManageVendorCost()
	{
		base.Load += frmManageVendorCost_Load;
		base.KeyDown += frmManageVendorCost_KeyDown;
		__ENCAddToList(this);
		SaveAllData = false;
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
		this.TabPriceChange = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnMoveNext = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.TabPgChangePrice = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnSetAllZero = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.btnGeneratePrice = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.cboActions = new System.Windows.Forms.ComboBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.lblActions = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtProduct = new Candela.uiCtrlProductCode();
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
		this.TabPriceChange.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgChangePrice.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPriceChange.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPriceChange.Controls.Add(this.TabPgCriteria);
		this.TabPriceChange.Controls.Add(this.TabPgChangePrice);
		System.Windows.Forms.TabControl tabPriceChange = this.TabPriceChange;
		System.Drawing.Point location = new System.Drawing.Point(2, 1);
		tabPriceChange.Location = location;
		System.Windows.Forms.TabControl tabPriceChange2 = this.TabPriceChange;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPriceChange2.Margin = margin;
		this.TabPriceChange.Name = "TabPriceChange";
		System.Windows.Forms.TabControl tabPriceChange3 = this.TabPriceChange;
		location = new System.Drawing.Point(0, 0);
		tabPriceChange3.Padding = location;
		this.TabPriceChange.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPriceChange4 = this.TabPriceChange;
		System.Drawing.Size size = new System.Drawing.Size(977, 563);
		tabPriceChange4.Size = size;
		this.TabPriceChange.TabIndex = 2;
		this.TabPgCriteria.Controls.Add(this.btnMoveNext);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(3);
		tabPgCriteria2.Padding = margin;
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(969, 537);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 1;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.btnMoveNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnMoveNext;
		location = new System.Drawing.Point(797, 502);
		button.Location = location;
		this.btnMoveNext.Name = "btnMoveNext";
		System.Windows.Forms.Button button2 = this.btnMoveNext;
		size = new System.Drawing.Size(156, 30);
		button2.Size = size;
		this.btnMoveNext.TabIndex = 1;
		this.btnMoveNext.Text = "Move Next >>>>>";
		this.btnMoveNext.UseVisualStyleBackColor = true;
		this.GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox3.Controls.Add(this.UiCtrlReportCriteria1);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(785, 497);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.UiCtrlReportCriteria1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 9);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(773, 482);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgChangePrice.Controls.Add(this.GroupBox2);
		this.TabPgChangePrice.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgChangePrice = this.TabPgChangePrice;
		location = new System.Drawing.Point(4, 22);
		tabPgChangePrice.Location = location;
		System.Windows.Forms.TabPage tabPgChangePrice2 = this.TabPgChangePrice;
		margin = new System.Windows.Forms.Padding(0);
		tabPgChangePrice2.Margin = margin;
		this.TabPgChangePrice.Name = "TabPgChangePrice";
		System.Windows.Forms.TabPage tabPgChangePrice3 = this.TabPgChangePrice;
		size = new System.Drawing.Size(969, 537);
		tabPgChangePrice3.Size = size;
		this.TabPgChangePrice.TabIndex = 0;
		this.TabPgChangePrice.Text = "Set Cost";
		this.TabPgChangePrice.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 78);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(952, 450);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.btnSetAllZero);
		this.GroupBox4.Controls.Add(this.btnLoadFile);
		this.GroupBox4.Controls.Add(this.btnGeneratePrice);
		this.GroupBox4.Controls.Add(this.txtValue);
		this.GroupBox4.Controls.Add(this.cboActions);
		this.GroupBox4.Controls.Add(this.lblValue);
		this.GroupBox4.Controls.Add(this.lblActions);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(6, 9);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(934, 38);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnSetAllZero;
		location = new System.Drawing.Point(708, 9);
		button3.Location = location;
		this.btnSetAllZero.Name = "btnSetAllZero";
		System.Windows.Forms.Button button4 = this.btnSetAllZero;
		size = new System.Drawing.Size(99, 23);
		button4.Size = size;
		this.btnSetAllZero.TabIndex = 7;
		this.btnSetAllZero.Text = "Set All Zero";
		this.btnSetAllZero.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLoadFile;
		location = new System.Drawing.Point(820, 10);
		button5.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button6 = this.btnLoadFile;
		size = new System.Drawing.Size(99, 23);
		button6.Size = size;
		this.btnLoadFile.TabIndex = 6;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnGeneratePrice;
		location = new System.Drawing.Point(546, 10);
		button7.Location = location;
		this.btnGeneratePrice.Name = "btnGeneratePrice";
		System.Windows.Forms.Button button8 = this.btnGeneratePrice;
		size = new System.Drawing.Size(124, 23);
		button8.Size = size;
		this.btnGeneratePrice.TabIndex = 4;
		this.btnGeneratePrice.Text = "Generate Cost";
		this.btnGeneratePrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtValue;
		location = new System.Drawing.Point(412, 12);
		textBox.Location = location;
		this.txtValue.MaxLength = 15;
		this.txtValue.Name = "txtValue";
		System.Windows.Forms.TextBox textBox2 = this.txtValue;
		size = new System.Drawing.Size(101, 20);
		textBox2.Size = size;
		this.txtValue.TabIndex = 3;
		this.txtValue.Tag = "";
		this.cboActions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboActions.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboActions;
		location = new System.Drawing.Point(66, 12);
		comboBox.Location = location;
		this.cboActions.Name = "cboActions";
		System.Windows.Forms.ComboBox comboBox2 = this.cboActions;
		size = new System.Drawing.Size(278, 21);
		comboBox2.Size = size;
		this.cboActions.TabIndex = 2;
		this.cboActions.Tag = "";
		System.Windows.Forms.Label label = this.lblValue;
		location = new System.Drawing.Point(370, 15);
		label.Location = location;
		this.lblValue.Name = "lblValue";
		System.Windows.Forms.Label label2 = this.lblValue;
		size = new System.Drawing.Size(43, 15);
		label2.Size = size;
		this.lblValue.TabIndex = 2;
		this.lblValue.Text = "Value";
		System.Windows.Forms.Label label3 = this.lblActions;
		location = new System.Drawing.Point(7, 15);
		label3.Location = location;
		this.lblActions.Name = "lblActions";
		System.Windows.Forms.Label label4 = this.lblActions;
		size = new System.Drawing.Size(55, 15);
		label4.Size = size;
		this.lblActions.TabIndex = 0;
		this.lblActions.Text = "Action";
		this.grdAllRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 83);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RecordNavigator = true;
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(937, 360);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 52);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(936, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(952, 66);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(286, 22);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 3;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(12, 22);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(66, 13);
		label6.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Add Product";
		this.txtProduct.AllowHold = false;
		this.txtProduct.AllowiWeightBarCodeScanning = false;
		this.txtProduct.ApplyLineItemFilter = false;
		this.txtProduct.BarcodeType = "";
		this.txtProduct.batchNo = "";
		this.txtProduct.ClearAfterSelection = true;
		this.txtProduct.CombinitionCode = "";
		this.txtProduct.CombinitionID = 0;
		this.txtProduct.CombinitionName = "";
		this.txtProduct.CompleteLengthWhenEmpty = true;
		this.txtProduct.ConFactor = 1.0;
		this.txtProduct.CostPrice = 0.0;
		this.txtProduct.CustomerBarCodeEnabled = false;
		this.txtProduct.EditMask = "";
		this.txtProduct.EnableMissedSale = false;
		this.txtProduct.EnableProductCodeSecurity = false;
		this.txtProduct.FilterByLineItemCombo = null;
		this.txtProduct.HSCode = "";
		this.txtProduct.IsLoyaltyClubItem = false;
		this.txtProduct.IsNestedBarcode = false;
		this.txtProduct.IsNewRecord = false;
		this.txtProduct.IsOneLoadLineItem = false;
		this.txtProduct.IsWeightedBarcode = false;
		this.txtProduct.KeepFocus = true;
		this.txtProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProduct.LastSelectedLineItem = null;
		this.txtProduct.LineItemID = 0;
		this.txtProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtProduct;
		location = new System.Drawing.Point(85, 19);
		obj.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.NestedBarcodeID = 0L;
		this.txtProduct.NestedBarcodePackQty = 0.0;
		this.txtProduct.NewMode = false;
		this.txtProduct.Price = 0.0;
		this.txtProduct.ProdControl = null;
		this.txtProduct.ProductCode = "";
		this.txtProduct.ProductCombinitionID = 0;
		this.txtProduct.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductID = 0;
		this.txtProduct.ProductItemID = 0;
		this.txtProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProduct.Remarks = "";
		this.txtProduct.RFIDProduct = false;
		this.txtProduct.RFIDScanned = true;
		this.txtProduct.RFIDWhere = false;
		this.txtProduct.RRP = 0.0;
		this.txtProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtProduct;
		size = new System.Drawing.Size(186, 20);
		obj2.Size = size;
		this.txtProduct.SizeCode = "";
		this.txtProduct.SizeID = 0;
		this.txtProduct.SizeName = "";
		this.txtProduct.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProduct.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProduct.Stock = 0.0;
		this.txtProduct.SupplierID = "";
		this.txtProduct.TabIndex = 1;
		this.txtProduct.Tag = "";
		this.txtProduct.Unit = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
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
		location = new System.Drawing.Point(0, 564);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(979, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(922, 4);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button10.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button13.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button16.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button19.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button22.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button25.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button28.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button31.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button34.Margin = margin;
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
		margin = new System.Windows.Forms.Padding(2);
		button37.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button38 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button38.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(979, 619);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPriceChange);
		this.KeyPreview = true;
		this.Name = "frmManageVendorCost";
		this.Text = "Manage Vendor Cost";
		this.TabPriceChange.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabPgChangePrice.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[3].Visible = true;
				grdAllRecords.RootTable.Columns[4].Visible = true;
			}
			grdAllRecords.RootTable.Columns[14].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[14].Selectable = true;
			grdAllRecords.RootTable.Columns[14].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[14].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,###." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[12].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].HeaderAlignment = TextAlignment.Far;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.AutomaticSort = true;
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowEdit = InheritableBoolean.True;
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnSave.Enabled = false;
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
				grdAllRecords.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "");
			cboActions.ValueMember = "Action ID";
			cboActions.DisplayMember = "Action Name";
			cboActions.DataSource = filterDataFromDataTable;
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

	private void frmManageVendorCost_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			UiCtrlReportCriteria1.ConfigureControl();
			cboActions.SelectedIndex = 0;
			txtValue.Text = string.Empty;
			grdAllRecords.AutomaticSort = false;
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
	}

	private void ShowResult()
	{
		try
		{
			DataTable dataTable = new DataTable();
			Cursor = Cursors.WaitCursor;
			dataTable = new ChangeProductCostPriceDAL().GenerateReportForVendorCost(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, " AND " + UiCtrlReportCriteria1.WhereString, "")), Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, " AND " + UiCtrlReportCriteria1.WhereString, "")));
			dataTable.Columns.Add("Delete");
			dataTable.Columns["NetCost"].Expression = "((VendorCost - (VendorCost * (DiscountPercentage/100)) - Discount) * PurchasQty)/iif((PurchasQty + FOC) > 0,(PurchasQty + FOC),1)";
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabPriceChange.SelectTab(TabPgChangePrice);
					Cursor = Cursors.Default;
					ApplyGridSettings();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					Cursor = Cursors.Default;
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

	private void btnMoveNext_Click(object sender, EventArgs e)
	{
		try
		{
			cboActions.SelectedIndex = 0;
			txtValue.Text = string.Empty;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(UiCtrlReportCriteria1.lstLineItems.SelectedIDs, string.Empty, TextCompare: false) == 0)
			{
				UiCtrlReportCriteria1.lstLineItems.ListItem.SelectedIndex = 0;
			}
			ShowResult();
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable == null)
			{
				return;
			}
			DataTable dataTable2 = new DataTable();
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			if (!SaveAllData)
			{
				dataTable2 = dataTable.GetChanges(DataRowState.Modified);
				if (dataTable2 == null)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("There is nothing to save.");
					return;
				}
				if (dataTable2.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("There is nothing to save.");
					return;
				}
				Application.DoEvents();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmManageVendorCost", dataTable.Rows.Count, "Saving Cost");
				frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
				frmProgressBar_Dynamic2.lblStatus.Text = "Saving Cost";
				Application.DoEvents();
				DataRow[] array = dataTable2.Select("NetCost < 0 ");
				if (array.Length > 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Net cost can not be negative.");
					return;
				}
			}
			else
			{
				dataTable2 = dataTable;
			}
			ChangeProductCostPriceDAL changeProductCostPriceDAL = new ChangeProductCostPriceDAL();
			changeProductCostPriceDAL.SaveVendorCost(dataTable2);
			if (frmProgressBar_Dynamic2 != null)
			{
				frmProgressBar_Dynamic2.Close();
				frmProgressBar_Dynamic2.Dispose();
			}
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
			SaveAllData = false;
			TabPriceChange.SelectTab(TabPgCriteria);
			grdAllRecords.DataSource = null;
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
				if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				if (grdAllRecords.RecordCount > 0)
				{
					DialogResult dialogResult = DialogResult.No;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageDeleteProducts"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.No)
					{
						return;
					}
				}
				string[] array = File.ReadAllLines(OpenFileDialog1.FileName);
				if (array.Length == 0)
				{
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine(" SELECT     tblProductItem.Product_Item_ID, case when isassortmentenabled=1 then tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else  tblDefProducts.Product_number end AS Product,  ");
				stringBuilder2.AppendLine(" tblDefProducts.item_name AS Name, tblDefSizes.field_name AS Sizes, tblDefCombinitions.field_code AS Color,isnull(tblDefProductPrice.product_price,0) as RPrice, ISNULL(tblProductItem.Avg_Cost_Price, ");
				stringBuilder2.AppendLine("  0) AS CPrice,isnull(tblVendorCost.VendorCost,0) As VendorCost,isnull(tblVendorCost.DiscountPercentage,0) As DiscountPercentage,isnull(tblVendorCost.Discount,0) As Discount,isnull(tblVendorCost.PurchasQty,0) As PurchasQty, isnull(tblVendorCost.FOC,0) As FOC, 0 As NetCost,case when isnull(tblVendorCost.ProductItemId,0) = 0 then 0 else 1 End as IsExists ,'' as [Delete]");
				stringBuilder2.AppendLine(" FROM         tblDefProducts ");
				stringBuilder2.AppendLine("  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID ");
				stringBuilder2.AppendLine(" INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder2.AppendLine(" INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ");
				stringBuilder2.AppendLine("  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ");
				stringBuilder2.AppendLine("  inner join tbldeflineitems LI on LI.line_item_id=tbldefproducts.line_item_id ");
				stringBuilder2.AppendLine("  left outer join tblVendorCost on tblProductItem.Product_Item_ID = tblVendorCost.ProductItemId  ");
				stringBuilder2.AppendLine("  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) AND (tblDefProducts.status = 1) ");
				stringBuilder2.AppendLine("  and (dbo.tblDefProductPrice.end_date IS  NULL)  ");
				stringBuilder2.AppendLine("  ORDER BY tblDefProducts.Product_code, tblDefCombinitions.sort_order, Color DESC ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				DataTable dataTable2 = dataTable.Clone();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, array.Length - 1, "Loading Products....");
				frmProgressBar_Dynamic2.PB.Maximum = array.Length;
				int num = array.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value++;
					frmProgressBar_Dynamic2.lblStatus.Text = "Loading Products " + Conversions.ToString(num2) + " of " + Conversions.ToString(array.Length) + "...";
					Application.DoEvents();
					string[] array2 = array[num2].Split(',');
					if (array2[0].Length > 0)
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ", "[Product]");
						if (filterDataFromDataTable.Count > 0)
						{
							if (array2.Length > 1)
							{
								try
								{
									filterDataFromDataTable[0][7] = Conversion.Val(array2[1]);
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									filterDataFromDataTable[0][7] = 0m;
									ProjectData.ClearProjectError();
								}
							}
							DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_Item_id = ", filterDataFromDataTable[0][0])), "product_Item_id");
							if (filterDataFromDataTable2.Count == 0)
							{
								dataTable2.ImportRow(filterDataFromDataTable[0].Row);
							}
						}
						else
						{
							stringBuilder.AppendLine(array2[0].ToString());
						}
					}
					num2++;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\Products_Not_Defined_Product Cost Price Change.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Product Cost Price Change.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Product Cost Price Change.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				dataTable2.Columns["NetCost"].Expression = "((VendorCost - (VendorCost * (DiscountPercentage/100)) - Discount) * PurchasQty)/iif((PurchasQty + FOC) > 0,(PurchasQty + FOC),1)";
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (frmProgressBar_Dynamic2 != null)
				{
					frmProgressBar_Dynamic2.Close();
					frmProgressBar_Dynamic2.Dispose();
				}
			}
		}
	}

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), "", TextCompare: false) == 0)
			{
				e.Value = 0;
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

	private void ApplyPrice()
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			Application.DoEvents();
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			Application.DoEvents();
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmManageVendorCost", dataTable.Rows.Count, "Generating Cost");
			frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
			frmProgressBar_Dynamic2.lblStatus.Text = "Generating Cost";
			Application.DoEvents();
			switch (cboActions.SelectedIndex)
			{
			case 1:
				foreach (DataRow row in dataTable.Rows)
				{
					row["VendorCost"] = Math.Round(Conversions.ToDouble(row["RPrice"]) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
				}
				break;
			case 2:
				foreach (DataRow row2 in dataTable.Rows)
				{
					row2["VendorCost"] = Math.Round(Conversions.ToDouble(row2["CPrice"]) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
				}
				break;
			case 3:
				foreach (DataRow row3 in dataTable.Rows)
				{
					row3["VendorCost"] = Math.Round(Conversions.ToDouble(row3["CPrice"]) + Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
				}
				break;
			case 4:
				foreach (DataRow row4 in dataTable.Rows)
				{
					row4["VendorCost"] = Math.Round(Conversions.ToDouble(row4["CPrice"]) - Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
				}
				break;
			case 5:
				foreach (DataRow row5 in dataTable.Rows)
				{
					DataRow latestGRNCost = new ChangeProductCostPriceDAL().GetLatestGRNCost(Conversions.ToInteger(row5["Product_item_id"]));
					if (latestGRNCost == null)
					{
						row5["VendorCost"] = 0;
					}
					else
					{
						row5["VendorCost"] = Math.Round(Conversions.ToDouble(latestGRNCost[1]), global::Utility.Utility.gintAmountRound);
					}
				}
				break;
			default:
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
				cboActions.Focus();
				break;
			}
			dataTable.AcceptChanges();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			SaveAllData = true;
			ApplyGridSettings("AllRecords");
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
			frmProgressBar_Dynamic2.Close();
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	private void txtProduct_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			if (dataTable.Constraints.Count == 0)
			{
				UniqueConstraint constraint = new UniqueConstraint("Item_ID", dataTable.Columns[0], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
			}
			if (dataTable.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID)).Length > 0)
			{
				grdAllRecords.Row = grdAllRecords.GetRow(dataTable.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID))[0]).Position;
				return;
			}
			DataTable dataTable2 = new DataTable();
			Cursor = Cursors.WaitCursor;
			dataTable2 = new ChangeProductCostPriceDAL().GenerateReportForVendorCost(" AND tblProductItem.Product_Item_ID = " + Conversions.ToString(sender.ProductItemID) + " ", Conversions.ToString(sender.ProductItemID));
			DataRow dataRow = dataTable.NewRow();
			dataRow["Product_Item_ID"] = dataTable2.Rows[0]["Product_Item_ID"].ToString();
			dataRow["Product"] = dataTable2.Rows[0]["Product"].ToString();
			dataRow["Name"] = dataTable2.Rows[0]["Name"].ToString();
			dataRow["Sizes"] = dataTable2.Rows[0]["Sizes"].ToString();
			dataRow["Color"] = dataTable2.Rows[0]["Color"].ToString();
			dataRow["RPrice"] = dataTable2.Rows[0]["RPrice"].ToString();
			dataRow["CPrice"] = dataTable2.Rows[0]["CPrice"].ToString();
			dataRow["VendorCost"] = dataTable2.Rows[0]["VendorCost"].ToString();
			dataRow["DiscountPercentage"] = dataTable2.Rows[0]["DiscountPercentage"].ToString();
			dataRow["Discount"] = dataTable2.Rows[0]["Discount"].ToString();
			dataRow["PurchasQty"] = dataTable2.Rows[0]["PurchasQty"].ToString();
			dataRow["FOC"] = dataTable2.Rows[0]["FOC"].ToString();
			dataRow["NetCost"] = dataTable2.Rows[0]["NetCost"].ToString();
			dataRow["IsExists"] = dataTable2.Rows[0]["IsExists"].ToString();
			dataTable.Rows.Add(dataRow);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			Cursor = Cursors.Default;
			grdAllRecords.Row = dataTable.Rows.IndexOf(dataTable.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID))[0]);
			SaveAllData = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGeneratePrice_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.DataSource != null)
			{
				if (cboActions.SelectedIndex != 5 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), string.Empty, TextCompare: false) == 0)))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtValue.Focus();
				}
				else if (cboActions.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
					cboActions.Focus();
				}
				else
				{
					ApplyPrice();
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

	private void btnSetAllZero_Click(object sender, EventArgs e)
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			Application.DoEvents();
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmManageVendorCost", dataTable.Rows.Count, "Generating Cost");
			frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
			frmProgressBar_Dynamic2.lblStatus.Text = "Generating Cost";
			Application.DoEvents();
			foreach (DataRow row in dataTable.Rows)
			{
				row["VendorCost"] = 0;
				row["DiscountPercentage"] = 0;
				row["Discount"] = 0;
				row["PurchasQty"] = 0;
				row["FOC"] = 0;
			}
			dataTable.AcceptChanges();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("AllRecords");
			SaveAllData = true;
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
			frmProgressBar_Dynamic2.Close();
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	private void TabPriceChange_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (grdAllRecords.RowCount == 0)
		{
			e.Cancel = true;
		}
	}

	private void frmManageVendorCost_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.Control & (e.KeyCode == Keys.S)) && btnSave.Enabled)
			{
				btnSave.PerformClick();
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

	private void cboActions_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cboActions.SelectedIndex == 5)
			{
				txtValue.Enabled = false;
			}
			else
			{
				txtValue.Enabled = true;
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
