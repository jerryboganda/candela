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
public class frmChangeProductCostPrice : Form, IGeneral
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
		NRate,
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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("btnSetAllZero")]
	private Button _btnSetAllZero;

	private NameValueCollection mobjControlList;

	private ProductItem mobjModel;

	private List<ProductItem> lstProductItems;

	private string strProductItems;

	private int ZCount;

	private int intPkId;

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
			KeyPressEventHandler value2 = txtValue_KeyPress;
			if (_txtValue != null)
			{
				_txtValue.KeyPress -= value2;
			}
			_txtValue = value;
			if (_txtValue != null)
			{
				_txtValue.KeyPress += value2;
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

	[DebuggerNonUserCode]
	public frmChangeProductCostPrice()
	{
		base.Load += frmChangeProductCostPrice_Load;
		base.KeyDown += frmChangeProductCostPrice_KeyDown;
		base.Activated += frmChangeProductCostPrice_Activated;
		base.FormClosing += frmChangeProductCostPrice_FormClosing;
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel1.SuspendLayout();
		this.TabPriceChange.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgChangePrice.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(-4, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1029, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 2;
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
		this.TabPriceChange.Controls.Add(this.TabPgCriteria);
		this.TabPriceChange.Controls.Add(this.TabPgChangePrice);
		System.Windows.Forms.TabControl tabPriceChange = this.TabPriceChange;
		location = new System.Drawing.Point(1, -2);
		tabPriceChange.Location = location;
		System.Windows.Forms.TabControl tabPriceChange2 = this.TabPriceChange;
		margin = new System.Windows.Forms.Padding(0);
		tabPriceChange2.Margin = margin;
		this.TabPriceChange.Name = "TabPriceChange";
		System.Windows.Forms.TabControl tabPriceChange3 = this.TabPriceChange;
		location = new System.Drawing.Point(0, 0);
		tabPriceChange3.Padding = location;
		this.TabPriceChange.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPriceChange4 = this.TabPriceChange;
		size = new System.Drawing.Size(1028, 557);
		tabPriceChange4.Size = size;
		this.TabPriceChange.TabIndex = 1;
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
		System.Windows.Forms.Button button21 = this.btnMoveNext;
		location = new System.Drawing.Point(853, 498);
		button21.Location = location;
		this.btnMoveNext.Name = "btnMoveNext";
		System.Windows.Forms.Button button22 = this.btnMoveNext;
		size = new System.Drawing.Size(156, 30);
		button22.Size = size;
		this.btnMoveNext.TabIndex = 1;
		this.btnMoveNext.Text = "Move Next >>>>>";
		this.btnMoveNext.UseVisualStyleBackColor = true;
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
		size = new System.Drawing.Size(1020, 531);
		tabPgChangePrice3.Size = size;
		this.TabPgChangePrice.TabIndex = 0;
		this.TabPgChangePrice.Text = "Set Price";
		this.TabPgChangePrice.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 78);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(996, 444);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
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
		size = new System.Drawing.Size(983, 38);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Button button23 = this.btnSetAllZero;
		location = new System.Drawing.Point(773, 9);
		button23.Location = location;
		this.btnSetAllZero.Name = "btnSetAllZero";
		System.Windows.Forms.Button button24 = this.btnSetAllZero;
		size = new System.Drawing.Size(99, 23);
		button24.Size = size;
		this.btnSetAllZero.TabIndex = 7;
		this.btnSetAllZero.Text = "Set All Zero";
		this.btnSetAllZero.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnLoadFile;
		location = new System.Drawing.Point(878, 10);
		button25.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button26 = this.btnLoadFile;
		size = new System.Drawing.Size(99, 23);
		button26.Size = size;
		this.btnLoadFile.TabIndex = 6;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnGeneratePrice;
		location = new System.Drawing.Point(546, 10);
		button27.Location = location;
		this.btnGeneratePrice.Name = "btnGeneratePrice";
		System.Windows.Forms.Button button28 = this.btnGeneratePrice;
		size = new System.Drawing.Size(124, 23);
		button28.Size = size;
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
		size = new System.Drawing.Size(986, 354);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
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
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(996, 66);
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
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1020, 604);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPriceChange);
		this.KeyPreview = true;
		this.Name = "frmChangeProductCostPrice";
		this.Text = "Change Product Cost Price";
		this.Panel1.ResumeLayout(false);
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
		this.ResumeLayout(false);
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
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic("frmChangeProductCostPrice", dataTable.Rows.Count, "Generating Price");
			frmProgressBar_Dynamic2.PB.Maximum = dataTable.Rows.Count;
			frmProgressBar_Dynamic2.lblStatus.Text = "Generating Price";
			Application.DoEvents();
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("Product_item_id", typeof(int));
			dataTable2.Columns.Add("Product", typeof(string));
			dataTable2.Columns.Add("Name", typeof(string));
			dataTable2.Columns.Add("Sizes", typeof(string));
			dataTable2.Columns.Add("Color", typeof(string));
			dataTable2.Columns.Add("RPrice", typeof(double));
			dataTable2.Columns.Add("CPrice", typeof(double));
			dataTable2.Columns.Add("NPrice", typeof(double));
			dataTable2.Columns.Add("Delete", typeof(string));
			switch (cboActions.SelectedIndex)
			{
			case 1:
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow dataRow10 = dataTable2.NewRow();
					dataRow10["Product_item_id"] = RuntimeHelpers.GetObjectValue(row["Product_item_id"]);
					dataRow10["Product"] = RuntimeHelpers.GetObjectValue(row["Product"]);
					dataRow10["Name"] = RuntimeHelpers.GetObjectValue(row["Name"]);
					dataRow10["Sizes"] = RuntimeHelpers.GetObjectValue(row["Sizes"]);
					dataRow10["Color"] = RuntimeHelpers.GetObjectValue(row["Color"]);
					dataRow10["RPrice"] = RuntimeHelpers.GetObjectValue(row["RPrice"]);
					dataRow10["CPrice"] = RuntimeHelpers.GetObjectValue(row["CPrice"]);
					dataRow10["NPrice"] = Math.Round(Conversions.ToDouble(row["RPrice"]) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
					dataRow10["delete"] = RuntimeHelpers.GetObjectValue(row["Delete"]);
					dataTable2.Rows.Add(dataRow10);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			case 2:
				foreach (DataRow row2 in dataTable.Rows)
				{
					DataRow dataRow8 = dataTable2.NewRow();
					dataRow8["Product_item_id"] = RuntimeHelpers.GetObjectValue(row2["Product_item_id"]);
					dataRow8["Product"] = RuntimeHelpers.GetObjectValue(row2["Product"]);
					dataRow8["Name"] = RuntimeHelpers.GetObjectValue(row2["Name"]);
					dataRow8["Sizes"] = RuntimeHelpers.GetObjectValue(row2["Sizes"]);
					dataRow8["Color"] = RuntimeHelpers.GetObjectValue(row2["Color"]);
					dataRow8["RPrice"] = RuntimeHelpers.GetObjectValue(row2["RPrice"]);
					dataRow8["CPrice"] = RuntimeHelpers.GetObjectValue(row2["CPrice"]);
					dataRow8["NPrice"] = Math.Round(Conversions.ToDouble(row2["CPrice"]) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
					dataRow8["delete"] = RuntimeHelpers.GetObjectValue(row2["Delete"]);
					dataTable2.Rows.Add(dataRow8);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			case 3:
				foreach (DataRow row3 in dataTable.Rows)
				{
					DataRow dataRow6 = dataTable2.NewRow();
					dataRow6["Product_item_id"] = RuntimeHelpers.GetObjectValue(row3["Product_item_id"]);
					dataRow6["Product"] = RuntimeHelpers.GetObjectValue(row3["Product"]);
					dataRow6["Name"] = RuntimeHelpers.GetObjectValue(row3["Name"]);
					dataRow6["Sizes"] = RuntimeHelpers.GetObjectValue(row3["Sizes"]);
					dataRow6["Color"] = RuntimeHelpers.GetObjectValue(row3["Color"]);
					dataRow6["RPrice"] = RuntimeHelpers.GetObjectValue(row3["RPrice"]);
					dataRow6["CPrice"] = RuntimeHelpers.GetObjectValue(row3["CPrice"]);
					dataRow6["NPrice"] = Math.Round(Conversions.ToDouble(row3["CPrice"]) + Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
					dataRow6["delete"] = RuntimeHelpers.GetObjectValue(row3["Delete"]);
					dataTable2.Rows.Add(dataRow6);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			case 4:
				foreach (DataRow row4 in dataTable.Rows)
				{
					DataRow dataRow4 = dataTable2.NewRow();
					dataRow4["Product_item_id"] = RuntimeHelpers.GetObjectValue(row4["Product_item_id"]);
					dataRow4["Product"] = RuntimeHelpers.GetObjectValue(row4["Product"]);
					dataRow4["Name"] = RuntimeHelpers.GetObjectValue(row4["Name"]);
					dataRow4["Sizes"] = RuntimeHelpers.GetObjectValue(row4["Sizes"]);
					dataRow4["Color"] = RuntimeHelpers.GetObjectValue(row4["Color"]);
					dataRow4["RPrice"] = RuntimeHelpers.GetObjectValue(row4["RPrice"]);
					dataRow4["CPrice"] = RuntimeHelpers.GetObjectValue(row4["CPrice"]);
					dataRow4["NPrice"] = Math.Round(Conversions.ToDouble(row4["CPrice"]) - Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
					dataRow4["delete"] = RuntimeHelpers.GetObjectValue(row4["Delete"]);
					dataTable2.Rows.Add(dataRow4);
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 1;
					Application.DoEvents();
				}
				break;
			case 5:
				foreach (DataRow row5 in dataTable.Rows)
				{
					DataRow latestGRNCost = new ChangeProductCostPriceDAL().GetLatestGRNCost(Conversions.ToInteger(row5["Product_item_id"]));
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2["Product_item_id"] = RuntimeHelpers.GetObjectValue(row5["Product_item_id"]);
					dataRow2["Product"] = RuntimeHelpers.GetObjectValue(row5["Product"]);
					dataRow2["Name"] = RuntimeHelpers.GetObjectValue(row5["Name"]);
					dataRow2["Sizes"] = RuntimeHelpers.GetObjectValue(row5["Sizes"]);
					dataRow2["Color"] = RuntimeHelpers.GetObjectValue(row5["Color"]);
					dataRow2["RPrice"] = RuntimeHelpers.GetObjectValue(row5["RPrice"]);
					dataRow2["CPrice"] = RuntimeHelpers.GetObjectValue(row5["CPrice"]);
					if (latestGRNCost == null)
					{
						dataRow2["NPrice"] = 0;
					}
					else
					{
						dataRow2["NPrice"] = Math.Round(Conversions.ToDouble(latestGRNCost[1]), global::Utility.Utility.gintAmountRound);
					}
					dataRow2["delete"] = RuntimeHelpers.GetObjectValue(row5["Delete"]);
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
			ModUtlGlobalFunctions.EndProgressBar(this);
			frmProgressBar_Dynamic2.Close();
			frmProgressBar_Dynamic2.Dispose();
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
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
			grdAllRecords.RootTable.Columns[8].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[8].Selectable = true;
			grdAllRecords.RootTable.Columns[8].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[8].ButtonDisplayMode = CellButtonDisplayMode.Always;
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
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			strProductItems = "";
			lstProductItems = new List<ProductItem>();
			ZCount = 0;
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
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
			if (strProductItems.Length > 0)
			{
				strProductItems = strProductItems.Substring(0, checked(strProductItems.Length - 1));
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
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void FillDetail(DataTable dt)
	{
		checked
		{
			try
			{
				foreach (DataRow row in dt.Rows)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["NPrice"])))
					{
						ZCount++;
					}
					else if (Conversion.Val(RuntimeHelpers.GetObjectValue(row["NPrice"])) > 0.0)
					{
						ZCount++;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["NPrice"])))
					{
						mobjModel = new ProductItem();
						mobjModel.ProductItemID = Conversions.ToInteger(row["Product_Item_ID"]);
						mobjModel.AvgCostPrice = Math.Round(Conversions.ToDouble(row["NPrice"]), global::Utility.Utility.gintAmountRound);
						mobjModel.ProductCode = row[1].ToString();
						mobjModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						mobjModel.ActivityLog.ScreenTitle = "Change Product Cost Price";
						mobjModel.ActivityLog.LogGroup = "Utilities";
						mobjModel.ActivityLog.Source = "Set Cost Price Util.";
						mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
						strProductItems = strProductItems + Conversions.ToString(mobjModel.ProductItemID) + ",";
						lstProductItems.Add(mobjModel);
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
			if (grdAllRecords.RootTable == null)
			{
				result = false;
				return result;
			}
			FillModel();
			if (ZCount == 0)
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAllProductsZeroPrice"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes)
				{
					result = true;
					return result;
				}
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
			ProjectData.ClearProjectError();
		}
		finally
		{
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

	public bool Update1(string Condition = "")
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
					if (new ChangeProductCostPriceDAL().Update(lstProductItems))
					{
						grdAllRecords.Update();
						Application.DoEvents();
						DataTable dataTable = new DataTable();
						Cursor = Cursors.WaitCursor;
						dataTable = (DataTable)grdAllRecords.DataSource;
						DataRow[] array = dataTable.Select("NPrice is not null");
						DataRow[] array2 = array;
						foreach (DataRow dataRow in array2)
						{
							dataRow["CPrice"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow["NPrice"])), RuntimeHelpers.GetObjectValue(dataRow["CPrice"]), RuntimeHelpers.GetObjectValue(dataRow["NPrice"])));
							dataRow["NPrice"] = DBNull.Value;
						}
						Application.DoEvents();
						Application.DoEvents();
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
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

	private void ShowResult()
	{
		try
		{
			DataTable dataTable = new DataTable();
			Cursor = Cursors.WaitCursor;
			dataTable = new ChangeProductCostPriceDAL().GenerateReport(Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, " AND " + UiCtrlReportCriteria1.WhereString, "")), Conversions.ToString(Interaction.IIf(UiCtrlReportCriteria1.WhereString.Length > 0, " AND " + UiCtrlReportCriteria1.WhereString, "")));
			dataTable.Columns.Add("NPrice", typeof(double));
			dataTable.Columns.Add("Delete");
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
			dataTable2 = new ChangeProductCostPriceDAL().GenerateReport(" AND tblProductItem.Product_Item_ID = " + Conversions.ToString(sender.ProductItemID) + " ", Conversions.ToString(sender.ProductItemID));
			dataTable2.Columns.Add("NPrice", typeof(double));
			DataRow dataRow = dataTable.NewRow();
			dataRow["Product_Item_ID"] = dataTable2.Rows[0]["Product_Item_ID"].ToString();
			dataRow["Product"] = dataTable2.Rows[0]["Product"].ToString();
			dataRow["Name"] = dataTable2.Rows[0]["Name"].ToString();
			dataRow["Sizes"] = dataTable2.Rows[0]["Sizes"].ToString();
			dataRow["Color"] = dataTable2.Rows[0]["Color"].ToString();
			dataRow["RPrice"] = dataTable2.Rows[0]["RPrice"].ToString();
			dataRow["CPrice"] = dataTable2.Rows[0]["CPrice"].ToString();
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

	private void frmChangeProductCostPrice_Activated(object sender, EventArgs e)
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

	private void frmChangeProductCostPrice_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmChangeProductCostPrice_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
				}
			}
			else if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Change Product Cost Price");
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
				grdAllRecords.Col = 7;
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

	private void frmChangeProductCostPrice_Load(object sender, EventArgs e)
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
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
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void TabPriceChange_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (grdAllRecords.RowCount == 0)
		{
			e.Cancel = true;
		}
	}

	private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			string[] array = txtValue.Text.Split('.');
			if ((array.Length > 1) & (e.KeyChar == '.'))
			{
				e.Handled = true;
				return;
			}
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
			{
				e.Handled = false;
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
				stringBuilder2.AppendLine("  0) AS CPrice,0.0 as NPrice,'' as [Delete],CustomerSKUCode as [Customer SKU code],CustomerSKUCode2 as [Customer SKU code 2],CustomerSKUCode3 as [Customer SKU code 3],CustomerSKUCode4 as [Customer SKU code 4],CustomerSKUCode5 as [Customer SKU code 5] ");
				stringBuilder2.AppendLine(" FROM         tblDefProducts ");
				stringBuilder2.AppendLine("  INNER JOIN tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID ");
				stringBuilder2.AppendLine(" INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder2.AppendLine(" INNER JOIN tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id ");
				stringBuilder2.AppendLine("  INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id ");
				stringBuilder2.AppendLine("  inner join tbldeflineitems LI on LI.line_item_id=tbldefproducts.line_item_id ");
				stringBuilder2.AppendLine("  WHERE     (tblDefProducts.Cost_Type = 1 OR tblDefProducts.Cost_Type IS NULL) AND (tblDefProducts.status = 1) ");
				stringBuilder2.AppendLine("  and (dbo.tblDefProductPrice.end_date IS  NULL)  ");
				stringBuilder2.AppendLine("  ORDER BY tblDefProducts.Product_code, tblDefCombinitions.sort_order, Color DESC ");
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
										filterDataFromDataTable[0][7] = Conversion.Val(array2[1]);
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										filterDataFromDataTable[0][7] = 0m;
										ProjectData.ClearProjectError();
									}
								}
								DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_Item_id = ", filterDataFromDataTable[0][0])), "product_Item_id");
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
				grdAllRecords.DataSource = dataTable2;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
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

	private void btnSetAllZero_Click(object sender, EventArgs e)
	{
		try
		{
			grdAllRecords.UpdateData();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			foreach (DataRow row in dataTable.Rows)
			{
				row["NPrice"] = 0;
			}
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("AllRecords");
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
