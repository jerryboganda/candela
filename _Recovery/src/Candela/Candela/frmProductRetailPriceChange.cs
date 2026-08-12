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
public class frmProductRetailPriceChange : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductPriceID,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		ProductDate,
		ProductPrice,
		ExistingPrice,
		CostPrice,
		NewPrice,
		RRP,
		Delete
	}

	public enum EnumCboActions
	{
		SelectVal,
		Per_Of_RetailPrice,
		Per_Of_CostPrice,
		Flate_Increament,
		Flate_Decreament
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPriceChange")]
	private TabControl _TabPriceChange;

	[AccessedThroughProperty("TabPgChangePrice")]
	private TabPage _TabPgChangePrice;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlReportCriteria1")]
	private uiCtrlReportCriteria _UiCtrlReportCriteria1;

	[AccessedThroughProperty("btnMoveNext")]
	private Button _btnMoveNext;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

	[AccessedThroughProperty("rdbUpdate")]
	private RadioButton _rdbUpdate;

	[AccessedThroughProperty("rdbNew")]
	private RadioButton _rdbNew;

	[AccessedThroughProperty("dtpDate")]
	private DateTimePicker _dtpDate;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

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

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("chkChangeRRP")]
	private CheckBox _chkChangeRRP;

	private NameValueCollection mobjControlList;

	private string strQry;

	private List<SetProductRetailPrice> mobjModel;

	private string strProductItemIDs;

	private bool chkRRP;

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
			EventHandler value2 = btnGenerateReport_Click;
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

	internal virtual RadioButton rdbUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbUpdate = value;
		}
	}

	internal virtual RadioButton rdbNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbNew = value;
		}
	}

	internal virtual DateTimePicker dtpDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDate = value;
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
			EventHandler value2 = txtValue_TextChanged;
			if (_txtValue != null)
			{
				_txtValue.TextChanged -= value2;
			}
			_txtValue = value;
			if (_txtValue != null)
			{
				_txtValue.TextChanged += value2;
			}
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
			_cboActions = value;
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
			KeyEventHandler value3 = grdAllRecords_KeyDown;
			EventHandler value4 = grdAllRecords_GotFocus;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.KeyDown -= value3;
				_grdAllRecords.GotFocus -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.KeyDown += value3;
				_grdAllRecords.GotFocus += value4;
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

	internal virtual CheckBox chkChangeRRP
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkChangeRRP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkChangeRRP = value;
		}
	}

	public frmProductRetailPriceChange()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmShopSalesReport_Load;
		base.FormClosing += frmProductRetailPriceChange_FormClosing;
		base.Activated += frmShopSalesReport_Activated;
		base.Resize += frmShopSalesReport_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		chkRRP = false;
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
		this.chkChangeRRP = new System.Windows.Forms.CheckBox();
		this.UiCtrlReportCriteria1 = new Candela.uiCtrlReportCriteria();
		this.TabPgChangePrice = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.dtpDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtProduct = new Candela.uiCtrlProductCode();
		this.rdbUpdate = new System.Windows.Forms.RadioButton();
		this.rdbNew = new System.Windows.Forms.RadioButton();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.btnGeneratePrice = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.cboActions = new System.Windows.Forms.ComboBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.lblActions = new System.Windows.Forms.Label();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPriceChange.Controls.Add(this.TabPgCriteria);
		this.TabPriceChange.Controls.Add(this.TabPgChangePrice);
		System.Windows.Forms.TabControl tabPriceChange = this.TabPriceChange;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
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
		System.Drawing.Size size = new System.Drawing.Size(1028, 557);
		tabPriceChange4.Size = size;
		this.TabPriceChange.TabIndex = 0;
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
		size = new System.Drawing.Size(1020, 531);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 1;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnMoveNext;
		location = new System.Drawing.Point(853, 498);
		button.Location = location;
		this.btnMoveNext.Name = "btnMoveNext";
		System.Windows.Forms.Button button2 = this.btnMoveNext;
		size = new System.Drawing.Size(156, 30);
		button2.Size = size;
		this.btnMoveNext.TabIndex = 1;
		this.btnMoveNext.Text = "Move Next >>>>>";
		this.btnMoveNext.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.chkChangeRRP);
		this.GroupBox3.Controls.Add(this.UiCtrlReportCriteria1);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(766, 491);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.chkChangeRRP.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkChangeRRP;
		location = new System.Drawing.Point(469, 15);
		checkBox.Location = location;
		this.chkChangeRRP.Name = "chkChangeRRP";
		System.Windows.Forms.CheckBox checkBox2 = this.chkChangeRRP;
		size = new System.Drawing.Size(89, 17);
		checkBox2.Size = size;
		this.chkChangeRRP.TabIndex = 8;
		this.chkChangeRRP.Text = "Change RRP";
		this.chkChangeRRP.UseVisualStyleBackColor = true;
		this.UiCtrlReportCriteria1.BackColor = System.Drawing.Color.Transparent;
		this.UiCtrlReportCriteria1.EnableSizeAndColor = true;
		this.UiCtrlReportCriteria1.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria2 = this.UiCtrlReportCriteria1;
		location = new System.Drawing.Point(6, 9);
		uiCtrlReportCriteria2.Location = location;
		this.UiCtrlReportCriteria1.Name = "UiCtrlReportCriteria1";
		this.UiCtrlReportCriteria1.SelectedProduct = "";
		Candela.uiCtrlReportCriteria uiCtrlReportCriteria3 = this.UiCtrlReportCriteria1;
		size = new System.Drawing.Size(757, 476);
		uiCtrlReportCriteria3.Size = size;
		this.UiCtrlReportCriteria1.TabIndex = 0;
		this.UiCtrlReportCriteria1.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgChangePrice.Controls.Add(this.GroupBox1);
		this.TabPgChangePrice.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgChangePrice = this.TabPgChangePrice;
		location = new System.Drawing.Point(4, 22);
		tabPgChangePrice.Location = location;
		System.Windows.Forms.TabPage tabPgChangePrice2 = this.TabPgChangePrice;
		margin = new System.Windows.Forms.Padding(0);
		tabPgChangePrice2.Margin = margin;
		this.TabPgChangePrice.Name = "TabPgChangePrice";
		System.Windows.Forms.TabPage tabPgChangePrice3 = this.TabPgChangePrice;
		size = new System.Drawing.Size(1020, 531);
		tabPgChangePrice3.Size = size;
		this.TabPgChangePrice.TabIndex = 0;
		this.TabPgChangePrice.Text = "Set Price";
		this.TabPgChangePrice.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.dtpDate);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.Controls.Add(this.rdbUpdate);
		this.GroupBox1.Controls.Add(this.rdbNew);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 66);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHoldProduct;
		location = new System.Drawing.Point(277, 39);
		checkBox3.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox4.Size = size;
		this.chkHoldProduct.TabIndex = 6;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.dtpDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDate;
		location = new System.Drawing.Point(514, 36);
		dateTimePicker.Location = location;
		this.dtpDate.Name = "dtpDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDate;
		size = new System.Drawing.Size(104, 20);
		dateTimePicker2.Size = size;
		this.dtpDate.TabIndex = 5;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(395, 40);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(109, 13);
		label2.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "Price Applicable From";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(12, 40);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(66, 13);
		label4.Size = size;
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
		location = new System.Drawing.Point(85, 37);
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
		this.txtProduct.TabIndex = 3;
		this.txtProduct.Tag = "";
		this.txtProduct.Unit = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.rdbUpdate.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbUpdate;
		location = new System.Drawing.Point(161, 14);
		radioButton.Location = location;
		this.rdbUpdate.Name = "rdbUpdate";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbUpdate;
		size = new System.Drawing.Size(60, 17);
		radioButton2.Size = size;
		this.rdbUpdate.TabIndex = 1;
		this.rdbUpdate.TabStop = true;
		this.rdbUpdate.Text = "Update";
		this.rdbUpdate.UseVisualStyleBackColor = true;
		this.rdbNew.AutoSize = true;
		this.rdbNew.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdbNew;
		location = new System.Drawing.Point(85, 14);
		radioButton3.Location = location;
		this.rdbNew.Name = "rdbNew";
		System.Windows.Forms.RadioButton radioButton4 = this.rdbNew;
		size = new System.Drawing.Size(47, 17);
		radioButton4.Size = size;
		this.rdbNew.TabIndex = 0;
		this.rdbNew.TabStop = true;
		this.rdbNew.Text = "New";
		this.rdbNew.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(9, 78);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(996, 444);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 83);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(987, 355);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 18;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.GroupBox4.Controls.Add(this.btnLoadFile);
		this.GroupBox4.Controls.Add(this.btnGeneratePrice);
		this.GroupBox4.Controls.Add(this.txtValue);
		this.GroupBox4.Controls.Add(this.cboActions);
		this.GroupBox4.Controls.Add(this.lblValue);
		this.GroupBox4.Controls.Add(this.lblActions);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(6, 9);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(983, 38);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Button button3 = this.btnLoadFile;
		location = new System.Drawing.Point(878, 11);
		button3.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button4 = this.btnLoadFile;
		size = new System.Drawing.Size(99, 23);
		button4.Size = size;
		this.btnLoadFile.TabIndex = 5;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnGeneratePrice;
		location = new System.Drawing.Point(546, 11);
		button5.Location = location;
		this.btnGeneratePrice.Name = "btnGeneratePrice";
		System.Windows.Forms.Button button6 = this.btnGeneratePrice;
		size = new System.Drawing.Size(99, 23);
		button6.Size = size;
		this.btnGeneratePrice.TabIndex = 4;
		this.btnGeneratePrice.Text = "Generate Price";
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
		this.cboActions.TabIndex = 1;
		this.cboActions.Tag = "";
		System.Windows.Forms.Label label5 = this.lblValue;
		location = new System.Drawing.Point(370, 15);
		label5.Location = location;
		this.lblValue.Name = "lblValue";
		System.Windows.Forms.Label label6 = this.lblValue;
		size = new System.Drawing.Size(43, 15);
		label6.Size = size;
		this.lblValue.TabIndex = 2;
		this.lblValue.Text = "Value";
		System.Windows.Forms.Label label7 = this.lblActions;
		location = new System.Drawing.Point(7, 15);
		label7.Location = location;
		this.lblActions.Name = "lblActions";
		System.Windows.Forms.Label label8 = this.lblActions;
		size = new System.Drawing.Size(55, 15);
		label8.Size = size;
		this.lblActions.TabIndex = 0;
		this.lblActions.Text = "Action";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 52);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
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
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPriceChange);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductRetailPriceChange";
		this.Text = "Set Product Retail Price";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPriceChange.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPgChangePrice.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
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

	public void FillCombos(string Condition = "")
	{
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "[Action Name] <> 'Latest GRN Net Purchase price'");
		cboActions.ValueMember = "Action ID";
		cboActions.DisplayMember = "Action Name";
		cboActions.DataSource = filterDataFromDataTable;
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = string.Empty;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = string.Empty;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			if (chkRRP)
			{
				grdAllRecords.RootTable.Columns[11].Visible = true;
				grdAllRecords.RootTable.Columns[8].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[11].Visible = false;
				grdAllRecords.RootTable.Columns[8].Visible = false;
			}
			grdAllRecords.RootTable.Columns[3].Width = 220;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[9].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			}
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				column.EditType = EditType.NoEdit;
			}
			grdAllRecords.RootTable.Columns[10].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[11].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[12].Selectable = true;
			grdAllRecords.RootTable.Columns[12].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[12].ButtonDisplayMode = CellButtonDisplayMode.Always;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.AutomaticSort = true;
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[4].Visible = true;
				grdAllRecords.RootTable.Columns[5].Visible = true;
			}
			grdAllRecords.RootTable.Columns[11].Caption = "New RRP";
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

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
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
			if (mobjControlList["UpdateRetailPrice"] != null)
			{
				rdbUpdate.Enabled = false;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		int num = 0;
		checked
		{
			try
			{
				grdAllRecords.UpdateData();
				if (grdAllRecords.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoValidRecInGridValidation"));
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[10], AggregateFunction.Sum), 0, TextCompare: false))
				{
					return false;
				}
				if ((chkRRP && chkChangeRRP.Checked && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[11], AggregateFunction.Sum), 0, TextCompare: false)) ? true : false)
				{
					return false;
				}
				FillModel();
				List<ProductItem> list = new List<ProductItem>();
				if (mobjModel.Count == 0)
				{
					return false;
				}
				frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
				try
				{
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Validating");
					frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
					frmProgressBar_Dynamic2.lblStatus.Text = "Validating";
					Application.DoEvents();
					foreach (DataRow row in dataTable.Rows)
					{
						if (row.RowState != DataRowState.Deleted && ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["New Price"])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row["New price"], 0, TextCompare: false)) ? true : false))
						{
							ProductPrice productPrice = new ProductPrice();
							productPrice.StartDate = dtpDate.Value;
							ProductItem productItem = new ProductItem();
							productItem.ProductItemID = Conversions.ToInteger(row["Product_item_id"]);
							list.Add(productItem);
							productPrice.ProductItems = list;
							new SetProduceRetailPriceDAL().IsValidNewPrice(Conversions.ToInteger(row["product_item_id"]), Conversions.ToString(Interaction.IIf(Mode == global::Utility.Utility.EnumDataMode.New, "Save", "Update")), dtpDate.Value);
							num++;
						}
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						Application.DoEvents();
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
				finally
				{
					frmProgressBar_Dynamic2.Close();
					frmProgressBar_Dynamic2.Dispose();
				}
				return true;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			finally
			{
			}
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			mobjModel = new List<SetProductRetailPrice>();
			strProductItemIDs = "";
			grdAllRecords.Update();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "Validating");
			frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
			frmProgressBar_Dynamic2.lblStatus.Text = "Validating";
			Application.DoEvents();
			DataTable changes = dataTable.GetChanges(DataRowState.Modified);
			DataTable changes2 = dataTable.GetChanges(DataRowState.Added);
			Application.DoEvents();
			if ((changes != null && changes.Rows.Count != 0) ? true : false)
			{
				FillDetail(changes);
			}
			if ((changes2 != null && changes2.Rows.Count != 0) ? true : false)
			{
				FillDetail(changes2);
			}
			Application.DoEvents();
			strProductItemIDs = strProductItemIDs.Substring(0, checked(strProductItemIDs.Length - 1));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			frmProgressBar_Dynamic2.Close();
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillDetail(DataTable dt)
	{
		try
		{
			foreach (DataRow row in dt.Rows)
			{
				if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["New Price"])) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row["New price"], 0, TextCompare: false)) ? true : false)
				{
					SetProductRetailPrice setProductRetailPrice = new SetProductRetailPrice();
					SetProductRetailPrice setProductRetailPrice2 = setProductRetailPrice;
					setProductRetailPrice.PriceID = Conversions.ToInteger(row[0]);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[10])))
					{
						Type typeFromHandle = typeof(Math);
						object[] array = new object[2];
						object[] array2 = array;
						DataRow dataRow2 = row;
						DataRow dataRow3 = dataRow2;
						EnumGrid columnIndex = EnumGrid.NewPrice;
						array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[(int)columnIndex]);
						array[1] = global::Utility.Utility.gintAmountRound;
						object[] array3 = array;
						object[] arguments = array3;
						bool[] array4 = new bool[2] { true, true };
						object value = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
						if (array4[0])
						{
							dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array3[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[1]), typeof(int));
						}
						setProductRetailPrice.Price = Conversions.ToDouble(value);
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[11])))
					{
						Type typeFromHandle2 = typeof(Math);
						object[] array3 = new object[2];
						object[] array5 = array3;
						DataRow dataRow2 = row;
						DataRow dataRow4 = dataRow2;
						EnumGrid columnIndex = EnumGrid.RRP;
						array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[(int)columnIndex]);
						array3[1] = global::Utility.Utility.gintAmountRound;
						object[] array = array3;
						object[] arguments2 = array;
						bool[] array4 = new bool[2] { true, true };
						object value2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
						if (array4[0])
						{
							dataRow2[(int)columnIndex] = RuntimeHelpers.GetObjectValue(array[0]);
						}
						if (array4[1])
						{
							global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
						}
						setProductRetailPrice.RRP = Conversions.ToDouble(value2);
					}
					setProductRetailPrice.ProductItemID = Conversions.ToInteger(row[1]);
					setProductRetailPrice.StartDate = dtpDate.Value;
					setProductRetailPrice.ProductCode = Conversions.ToString(row[2]);
					setProductRetailPrice.ActivityLog = new ActivityLog();
					setProductRetailPrice2.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					setProductRetailPrice2.ActivityLog.ScreenTitle = Text;
					setProductRetailPrice2.ActivityLog.LogGroup = "Utilities";
					setProductRetailPrice2.ActivityLog.Source = "Set Retail Price Util.";
					setProductRetailPrice2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					mobjModel.Add(setProductRetailPrice);
					strProductItemIDs = strProductItemIDs + Conversions.ToString(setProductRetailPrice.ProductItemID) + ",";
					setProductRetailPrice2 = null;
				}
				Application.DoEvents();
				Application.DoEvents();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
					Application.DoEvents();
					if (new SetProduceRetailPriceDAL().Add(mobjModel))
					{
						StringBuilder stringBuilder = new StringBuilder();
						Cursor = Cursors.WaitCursor;
						grdAllRecords.Update();
						Application.DoEvents();
						DataTable dataTable = new DataTable();
						Cursor = Cursors.WaitCursor;
						Application.DoEvents();
						dataTable = (DataTable)grdAllRecords.DataSource;
						DataRow[] array = dataTable.Select("isnull([New Price],0)<>0 ");
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							dataRow["Existing Price"] = RuntimeHelpers.GetObjectValue(dataRow["New Price"]);
							dataRow["New Price"] = 0;
							dataRow["New RRP"] = 0;
							dataRow["Price Date"] = dtpDate.Value;
						}
						dataTable.AcceptChanges();
						Cursor = Cursors.Default;
						Application.DoEvents();
						ApplyGridSettings();
						ReSetControls();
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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
					Application.DoEvents();
					Application.DoEvents();
					if (new SetProduceRetailPriceDAL().Update(mobjModel))
					{
						StringBuilder stringBuilder = new StringBuilder();
						Cursor = Cursors.WaitCursor;
						Application.DoEvents();
						grdAllRecords.UpdateData();
						DataTable dataTable = (DataTable)grdAllRecords.DataSource;
						DataRow[] array = dataTable.Select("isnull([New Price],0)<>0 ");
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							dataRow["Existing Price"] = RuntimeHelpers.GetObjectValue(dataRow["New Price"]);
							dataRow["New Price"] = 0;
							dataRow["New RRP"] = 0;
						}
						dataTable.AcceptChanges();
						grdAllRecords.DataSource = null;
						grdAllRecords.DataSource = dataTable;
						grdAllRecords.RetrieveStructure();
						Cursor = Cursors.Default;
						ApplyGridSettings();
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
		finally
		{
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			stringBuilder.AppendLine("SELECT  tblDefProductPrice.product_price_id,tblDefProductPrice.product_Item_id, ");
			stringBuilder.AppendLine("CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code] ,");
			stringBuilder.AppendLine(" tblDefProducts.item_name as [Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name As Color,tblDefProductPrice.start_date as [Price Date], tblDefProductPrice.product_price as [Existing Price] , tblDefProductPrice.RRP as [Existing RRP] , Isnull(tblProductItem.Avg_Cost_Price,0) as [Cost Price]");
			stringBuilder.AppendLine("FROM         tblDefProductPrice INNER JOIN");
			stringBuilder.AppendLine("   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN");
			stringBuilder.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN");
			stringBuilder.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
			stringBuilder.AppendLine("tbldefLineItems ON tbldefLineItems.Line_Item_ID = tbldefProducts.Line_Item_ID INNER JOIN");
			stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
			stringBuilder.AppendLine("Where tbldefProductPrice.end_date is null and tblDefProducts.status = 1 ");
			stringBuilder.AppendLine(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, " AND " + UiCtrlReportCriteria1.WhereString, "")));
			stringBuilder.AppendLine(" Order by tblDefProductPrice.start_date ");
			DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
			records.Columns.Add("New Price", typeof(double));
			records.Columns.Add("New RRP", typeof(double));
			records.Columns.Add("Delete");
			if (chkChangeRRP.Checked)
			{
				DataRow[] array = records.Select("isnull([Existing Price],0)<>0 ");
				DataRow[] array2 = array;
				foreach (DataRow dataRow in array2)
				{
					dataRow["New Price"] = RuntimeHelpers.GetObjectValue(dataRow["Existing Price"]);
				}
			}
			else
			{
				DataRow[] array3 = records.Select("isnull([Existing RRP],0)<>0 ");
				DataRow[] array4 = array3;
				foreach (DataRow dataRow2 in array4)
				{
					dataRow2["New RRP"] = RuntimeHelpers.GetObjectValue(dataRow2["Existing RRP"]);
				}
			}
			records.AcceptChanges();
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = records;
			grdAllRecords.RetrieveStructure();
			if (records != null)
			{
				if (records.Rows.Count > 0)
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

	private void ApplyPrice()
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			Application.DoEvents();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			Application.DoEvents();
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmProductRetailPriceChange", dataTable.Rows.Count, "Generating Price");
			frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
			frmProgressBar_Dynamic2.lblStatus.Text = "Generating Price";
			Application.DoEvents();
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("Product_price_id", typeof(int));
			dataTable2.Columns.Add("Product_item_id", typeof(int));
			dataTable2.Columns.Add("Product Code", typeof(string));
			dataTable2.Columns.Add("Name", typeof(string));
			dataTable2.Columns.Add("Size", typeof(string));
			dataTable2.Columns.Add("Color", typeof(string));
			dataTable2.Columns.Add("Price Date", typeof(DateTime));
			dataTable2.Columns.Add("Existing Price", typeof(double));
			dataTable2.Columns.Add("Existing RRP", typeof(double));
			dataTable2.Columns.Add("Cost Price", typeof(double));
			dataTable2.Columns.Add("New Price", typeof(double));
			dataTable2.Columns.Add("New RRP", typeof(double));
			dataTable2.Columns.Add("Delete", typeof(string));
			switch (cboActions.SelectedIndex)
			{
			case 1:
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow dataRow8 = dataTable2.NewRow();
					dataRow8["Product_price_id"] = RuntimeHelpers.GetObjectValue(row["Product_price_id"]);
					dataRow8["Product_item_id"] = RuntimeHelpers.GetObjectValue(row["Product_item_id"]);
					dataRow8["Product Code"] = RuntimeHelpers.GetObjectValue(row["Product Code"]);
					dataRow8["Name"] = RuntimeHelpers.GetObjectValue(row["Name"]);
					dataRow8["Size"] = RuntimeHelpers.GetObjectValue(row["Size"]);
					dataRow8["Color"] = RuntimeHelpers.GetObjectValue(row["Color"]);
					dataRow8["Price Date"] = RuntimeHelpers.GetObjectValue(row["Price Date"]);
					dataRow8["Existing Price"] = RuntimeHelpers.GetObjectValue(row["Existing Price"]);
					dataRow8["Existing RRP"] = RuntimeHelpers.GetObjectValue(row["Existing RRP"]);
					dataRow8["Cost Price"] = RuntimeHelpers.GetObjectValue(row["Cost Price"]);
					if (!chkChangeRRP.Checked)
					{
						double num5 = 0.0;
						num5 = (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Existing Price"])) ? 0.0 : Conversions.ToDouble(row["Existing Price"]));
						dataRow8["New Price"] = Math.Round(num5 * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
						dataRow8["New RRP"] = RuntimeHelpers.GetObjectValue(row["New RRP"]);
					}
					if (chkChangeRRP.Checked)
					{
						double num6 = 0.0;
						num6 = ((!(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Existing RRP"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Existing RRP"].ToString(), string.Empty, TextCompare: false) == 0))) ? Conversions.ToDouble(row["Existing RRP"]) : 0.0);
						dataRow8["New RRP"] = Math.Round(num6 * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
						dataRow8["New Price"] = RuntimeHelpers.GetObjectValue(row["New Price"]);
					}
					dataRow8["delete"] = RuntimeHelpers.GetObjectValue(row["Delete"]);
					dataTable2.Rows.Add(dataRow8);
					frmProgressBar_Dynamic2.PB.Value = 1;
				}
				break;
			case 2:
				foreach (DataRow row2 in dataTable.Rows)
				{
					DataRow dataRow6 = dataTable2.NewRow();
					dataRow6["Product_price_id"] = RuntimeHelpers.GetObjectValue(row2["Product_price_id"]);
					dataRow6["Product_item_id"] = RuntimeHelpers.GetObjectValue(row2["Product_item_id"]);
					dataRow6["Product Code"] = RuntimeHelpers.GetObjectValue(row2["Product Code"]);
					dataRow6["Name"] = RuntimeHelpers.GetObjectValue(row2["Name"]);
					dataRow6["Size"] = RuntimeHelpers.GetObjectValue(row2["Size"]);
					dataRow6["Color"] = RuntimeHelpers.GetObjectValue(row2["Color"]);
					dataRow6["Price Date"] = RuntimeHelpers.GetObjectValue(row2["Price Date"]);
					dataRow6["Existing Price"] = RuntimeHelpers.GetObjectValue(row2["Existing Price"]);
					dataRow6["Existing RRP"] = RuntimeHelpers.GetObjectValue(row2["Existing RRP"]);
					dataRow6["Cost Price"] = RuntimeHelpers.GetObjectValue(row2["Cost Price"]);
					if (!chkChangeRRP.Checked)
					{
						dataRow6["New Price"] = Math.Round(Conversions.ToDouble(row2["Cost Price"]) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
						dataRow6["New RRP"] = RuntimeHelpers.GetObjectValue(row2["New RRP"]);
					}
					else
					{
						dataRow6["New RRP"] = Math.Round(Conversions.ToDouble(row2["Cost Price"]) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
						dataRow6["New Price"] = RuntimeHelpers.GetObjectValue(row2["New Price"]);
					}
					dataRow6["delete"] = RuntimeHelpers.GetObjectValue(row2["Delete"]);
					dataTable2.Rows.Add(dataRow6);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			case 3:
				foreach (DataRow row3 in dataTable.Rows)
				{
					DataRow dataRow4 = dataTable2.NewRow();
					dataRow4["Product_price_id"] = RuntimeHelpers.GetObjectValue(row3["Product_price_id"]);
					dataRow4["Product_item_id"] = RuntimeHelpers.GetObjectValue(row3["Product_item_id"]);
					dataRow4["Product Code"] = RuntimeHelpers.GetObjectValue(row3["Product Code"]);
					dataRow4["Name"] = RuntimeHelpers.GetObjectValue(row3["Name"]);
					dataRow4["Size"] = RuntimeHelpers.GetObjectValue(row3["Size"]);
					dataRow4["Color"] = RuntimeHelpers.GetObjectValue(row3["Color"]);
					dataRow4["Price Date"] = RuntimeHelpers.GetObjectValue(row3["Price Date"]);
					dataRow4["Existing Price"] = RuntimeHelpers.GetObjectValue(row3["Existing Price"]);
					dataRow4["Existing RRP"] = RuntimeHelpers.GetObjectValue(row3["Existing RRP"]);
					dataRow4["Cost Price"] = RuntimeHelpers.GetObjectValue(row3["Cost Price"]);
					if (!chkChangeRRP.Checked)
					{
						double num3 = 0.0;
						num3 = ((!(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Existing Price"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Existing Price"].ToString(), string.Empty, TextCompare: false) == 0))) ? Conversions.ToDouble(row3["Existing Price"]) : 0.0);
						if (num3 != 0.0)
						{
							dataRow4["New Price"] = Math.Round(num3 + Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
						}
						else
						{
							dataRow4["New Price"] = Math.Round(Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
						}
						dataRow4["New RRP"] = RuntimeHelpers.GetObjectValue(row3["New RRP"]);
					}
					else
					{
						double num4 = 0.0;
						num4 = ((!(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Existing RRP"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row3["Existing RRP"].ToString(), string.Empty, TextCompare: false) == 0))) ? Conversions.ToDouble(row3["Existing RRP"]) : 0.0);
						if (num4 != 0.0)
						{
							dataRow4["New RRP"] = Math.Round(num4 + Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
						}
						dataRow4["New Price"] = RuntimeHelpers.GetObjectValue(row3["New Price"]);
					}
					dataRow4["delete"] = RuntimeHelpers.GetObjectValue(row3["Delete"]);
					dataTable2.Rows.Add(dataRow4);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			case 4:
				foreach (DataRow row4 in dataTable.Rows)
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["Product_price_id"] = RuntimeHelpers.GetObjectValue(row4["Product_price_id"]);
					dataRow2["Product_item_id"] = RuntimeHelpers.GetObjectValue(row4["Product_item_id"]);
					dataRow2["Product Code"] = RuntimeHelpers.GetObjectValue(row4["Product Code"]);
					dataRow2["Name"] = RuntimeHelpers.GetObjectValue(row4["Name"]);
					dataRow2["Size"] = RuntimeHelpers.GetObjectValue(row4["Size"]);
					dataRow2["Color"] = RuntimeHelpers.GetObjectValue(row4["Color"]);
					dataRow2["Price Date"] = RuntimeHelpers.GetObjectValue(row4["Price Date"]);
					dataRow2["Existing Price"] = RuntimeHelpers.GetObjectValue(row4["Existing Price"]);
					dataRow2["Existing RRP"] = RuntimeHelpers.GetObjectValue(row4["Existing RRP"]);
					dataRow2["Cost Price"] = RuntimeHelpers.GetObjectValue(row4["Cost Price"]);
					if (!chkChangeRRP.Checked)
					{
						double num = 0.0;
						num = ((!(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row4["Existing Price"])) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row4["Existing Price"].ToString(), string.Empty, TextCompare: false) == 0))) ? Conversions.ToDouble(row4["Existing Price"]) : 0.0);
						if (num != 0.0)
						{
							dataRow2["New Price"] = Math.Round(num - Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
						}
						dataRow2["New RRP"] = RuntimeHelpers.GetObjectValue(row4["New RRP"]);
					}
					else
					{
						double num2 = 0.0;
						num2 = ((!(Information.IsDBNull(row4["Existing RRP"].ToString()) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row4["Existing RRP"].ToString(), string.Empty, TextCompare: false) == 0))) ? Conversions.ToDouble(row4["Existing RRP"]) : 0.0);
						if (num2 != 0.0)
						{
							dataRow2["New RRP"] = Math.Round(num2 - Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
						}
						dataRow2["New Price"] = RuntimeHelpers.GetObjectValue(row4["New Price"]);
					}
					dataRow2["delete"] = RuntimeHelpers.GetObjectValue(row4["Delete"]);
					dataTable2.Rows.Add(dataRow2);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			default:
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
				cboActions.Focus();
				break;
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable2;
			grdAllRecords.RetrieveStructure();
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
			frmProgressBar_Dynamic2.Close();
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	private void frmProductRetailPriceChange_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmShopSalesReport_Load(object sender, EventArgs e)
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
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("RRP_Steve"), out chkRRP);
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
			if (chkRRP)
			{
				chkChangeRRP.Visible = true;
			}
			else
			{
				chkChangeRRP.Visible = false;
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmShopSalesReport_Activated(object sender, EventArgs e)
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
				if (rdbNew.Checked)
				{
					Save();
				}
				else
				{
					Update();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
				{
					Delete();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
				{
					Close();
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
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					if (rdbNew.Checked)
					{
						Save();
					}
					else
					{
						Update();
					}
				}
			}
			else if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Change Product Retail Price");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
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
			if (e.KeyCode == Keys.F9)
			{
				grdAllRecords.Focus();
				grdAllRecords.Col = 10;
				grdAllRecords.MoveLast();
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

	private void frmShopSalesReport_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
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

	private void txtProduct_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable.Constraints.Count == 0)
			{
				UniqueConstraint constraint = new UniqueConstraint("ItemID", dataTable.Columns[1], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
			}
			if (dataTable.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID)).Length > 0)
			{
				grdAllRecords.Row = grdAllRecords.GetRow(dataTable.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID))[0]).Position;
				return;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				stringBuilder.AppendLine(" SELECT  tblDefProductPrice.product_price_id,tblDefProductPrice.product_Item_id, ");
				stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS [Product Code] ", " tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code]"), " ,")));
				stringBuilder.AppendLine(" tblDefProducts.item_name as [Name],tblDefProductPrice.start_date as [Price Date], tblDefProductPrice.product_price as [Existing Price], Isnull(tblProductItem.Avg_Cost_Price,0) as [Cost Price]");
				stringBuilder.AppendLine(" FROM tblDefProductPrice INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder.AppendLine(" Where tbldefProductPrice.end_date is null ");
				stringBuilder.AppendLine(" AND tblProductItem.Product_Item_ID = " + Conversions.ToString(sender.ProductItemID) + " ");
				stringBuilder.AppendLine(" Order by tblDefProductPrice.start_date ");
				DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
				records.Columns.Add("New Price", typeof(double));
				records.Columns.Add("New RRP", typeof(double));
				DataRow dataRow = dataTable.NewRow();
				dataRow["product_price_id"] = records.Rows[0]["product_price_id"].ToString();
				dataRow["product_Item_id"] = records.Rows[0]["product_Item_id"].ToString();
				dataRow["Product Code"] = records.Rows[0]["Product Code"].ToString();
				dataRow["Name"] = records.Rows[0]["Name"].ToString();
				dataRow["Price Date"] = records.Rows[0]["Price Date"].ToString();
				dataRow["Existing Price"] = records.Rows[0]["Existing Price"].ToString();
				dataRow["Cost Price"] = records.Rows[0]["Cost Price"].ToString();
				dataRow["New Price"] = 0;
				dataRow["New RRP"] = 0;
				dataTable.Rows.Add(dataRow);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				Cursor = Cursors.Default;
				grdAllRecords.Row = dataTable.Rows.IndexOf(dataTable.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID))[0]);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void txtValue_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtValue.Text.Trim()))
		{
			txtValue.Text = "";
		}
	}

	private void btnGeneratePrice_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.DataSource != null)
			{
				if ((cboActions.SelectedIndex == 2 && !ModUtlVariables.gObjUserInfo.IsCostUser) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCostUser"));
					cboActions.Focus();
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), string.Empty, TextCompare: false) == 0))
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
		finally
		{
		}
	}

	private void TabPriceChange_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (grdAllRecords.RowCount == 0)
		{
			e.Cancel = true;
		}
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

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProduct.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_GotFocus(object sender, EventArgs e)
	{
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F9)
			{
				txtProduct.txtProductCode.Focus();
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
				stringBuilder2.AppendLine("SELECT  tblDefProductPrice.product_price_id,tblDefProductPrice.product_Item_id, ");
				stringBuilder2.AppendLine("CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN tblDefProducts.Product_number  else tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code end AS [Product Code] ,");
				stringBuilder2.AppendLine(" tblDefProducts.item_name as [Name],tblDefSizes.field_name AS Size,tblDefCombinitions.field_name As Color,tblDefProductPrice.start_date as [Price Date], tblDefProductPrice.product_price as [Existing Price], tblDefProductPrice.RRP as [Existing RRP], Isnull(tblProductItem.Avg_Cost_Price,0) as [Cost Price], 0.0 as [New Price] , 0.0 as [New RRP] ,'' as [Delete], CustomerSKUCode as [Customer SKU code],CustomerSKUCode2 as [Customer SKU code 2],CustomerSKUCode3 as [Customer SKU code 3],CustomerSKUCode4 as [Customer SKU code 4],CustomerSKUCode5 as [Customer SKU code 5] ");
				stringBuilder2.AppendLine("FROM         tblDefProductPrice INNER JOIN");
				stringBuilder2.AppendLine("   tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN");
				stringBuilder2.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN");
				stringBuilder2.AppendLine("tbldefLineItems ON tbldefLineItems.Line_Item_ID = tbldefProducts.Line_Item_ID INNER JOIN");
				stringBuilder2.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id");
				stringBuilder2.AppendLine("Where tbldefProductPrice.end_date is null AND tblDefProducts.status = 1");
				stringBuilder2.AppendLine(" Order by tblDefProductPrice.start_date ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				DataTable dataTable2 = dataTable.Clone();
				dataTable2.Columns.Remove("Customer SKU code");
				dataTable2.Columns.Remove("Customer SKU code 2");
				dataTable2.Columns.Remove("Customer SKU code 3");
				dataTable2.Columns.Remove("Customer SKU code 4");
				dataTable2.Columns.Remove("Customer SKU code 5");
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
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Product Code] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ", "[Product Code]");
						if (filterDataFromDataTable.Count > 0)
						{
							if (array2.Length > 1)
							{
								try
								{
									filterDataFromDataTable[0][10] = Conversion.Val(array2[1]);
									if (array2.Length > 2)
									{
										try
										{
											filterDataFromDataTable[0][11] = Conversion.Val(array2[2]);
										}
										catch (Exception ex)
										{
											ProjectData.SetProjectError(ex);
											Exception ex2 = ex;
											filterDataFromDataTable[0][11] = 0m;
											ProjectData.ClearProjectError();
										}
									}
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									filterDataFromDataTable[0][10] = 0m;
									ProjectData.ClearProjectError();
								}
							}
							DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_Item_id = ", filterDataFromDataTable[0][1])), "product_Item_id");
							if (filterDataFromDataTable2.Count == 0)
							{
								dataTable2.ImportRow(filterDataFromDataTable[0].Row);
							}
						}
						else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"), "True", TextCompare: false) == 0)
						{
							filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Customer SKU code] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ");
							if (filterDataFromDataTable.Count == 0)
							{
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Customer SKU code 2] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ");
							}
							if (filterDataFromDataTable.Count == 0)
							{
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Customer SKU code 3] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ");
							}
							if (filterDataFromDataTable.Count == 0)
							{
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Customer SKU code 4] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ");
							}
							if (filterDataFromDataTable.Count == 0)
							{
								filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Customer SKU code 5] = '" + Strings.Replace(array2[0].ToString(), "'", "''") + "'  ");
							}
							if (filterDataFromDataTable.Count > 0)
							{
								if (array2.Length > 1)
								{
									try
									{
										filterDataFromDataTable[0][10] = Conversion.Val(array2[1]);
										if (array2.Length > 2)
										{
											try
											{
												filterDataFromDataTable[0][11] = Conversion.Val(array2[2]);
											}
											catch (Exception ex5)
											{
												ProjectData.SetProjectError(ex5);
												Exception ex6 = ex5;
												filterDataFromDataTable[0][11] = 0m;
												ProjectData.ClearProjectError();
											}
										}
									}
									catch (Exception ex7)
									{
										ProjectData.SetProjectError(ex7);
										Exception ex8 = ex7;
										filterDataFromDataTable[0][10] = 0m;
										ProjectData.ClearProjectError();
									}
								}
								DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_Item_id = ", filterDataFromDataTable[0][1])), "product_Item_id");
								if (filterDataFromDataTable3.Count == 0)
								{
									dataTable2.ImportRow(filterDataFromDataTable[0].Row);
								}
							}
							else
							{
								stringBuilder.AppendLine(array2[0].ToString());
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
					if (!File.Exists(Application.StartupPath + "\\Products_Not_Defined_Product Retail Price Change.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Product Retail Price Change.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Product Retail Price Change.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
				}
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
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
}
