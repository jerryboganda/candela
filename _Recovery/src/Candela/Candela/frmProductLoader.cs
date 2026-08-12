using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductLoader : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductNumber,
		ProductName,
		Category,
		SubCategory,
		ProductGroup,
		AgeGroup,
		ProductGender,
		PackagingType,
		LifeType,
		ValueAddtionType,
		CalSeason,
		AcquireType,
		PurchaseType,
		Supplier,
		SupplierOpening,
		Comments,
		Price,
		CostPrice,
		BarCode,
		PurConFactor,
		CreationDate,
		ProductID,
		ManufactureType,
		BarCode2,
		BarCode3,
		BarCode4,
		BarCode5,
		VenderCode,
		HSCode,
		PurchaseTax,
		SalesTax,
		TaxatRetailPrice,
		VATType,
		TechnicalDetails,
		InternalComments
	}

	private enum EnumGridWithSizeColor
	{
		ProductNumber,
		ProductName,
		Category,
		SubCategory,
		ProductGroup,
		AgeGroup,
		ProductGender,
		PackagingType,
		LifeType,
		ValueAddtionType,
		CalSeason,
		AcquireType,
		PurchaseType,
		Supplier,
		SupplierOpening,
		Comments,
		Price,
		CostPrice,
		BarCode,
		PurConFactor,
		CreationDate,
		ProductID,
		ManufactureType,
		BarCode2,
		BarCode3,
		BarCode4,
		BarCode5,
		VenderCode,
		HSCode,
		PurchaseTax,
		SalesTax,
		TaxatRetailPrice,
		VATType,
		TechnicalDetails,
		InternalComments,
		SizeName,
		SizeCode,
		ColorName,
		ColorCode
	}

	private enum EnumGridUpdate
	{
		ProductNumber,
		ProductName,
		Category,
		SubCategory,
		ProductGroup,
		AgeGroup,
		PackagingType,
		LifeType,
		ProductGender,
		ValueAddtionType,
		CalSeason,
		AcquireType,
		PurchaseType,
		ManufactureType,
		Supplier,
		TechnicalDetails,
		IsUserDefine,
		OtherCode,
		PurchaseUnit,
		PurConFactor,
		PurchaseTax,
		TaxatRetailPrice,
		SalesTaxCodeID,
		SalesTax,
		VATType,
		FloatingPrice,
		Currency,
		BelowCostSale,
		AllowPriceChange,
		WebItem,
		RFIDProduct,
		HSCode,
		InternalComments
	}

	private enum EnumGridWithSizeColorUpdate
	{
		ProductNumber,
		ProductName,
		Category,
		SubCategory,
		ProductGroup,
		AgeGroup,
		PackagingType,
		LifeType,
		ProductGender,
		ValueAddtionType,
		CalSeason,
		AcquireType,
		PurchaseType,
		ManufactureType,
		Supplier,
		TechnicalDetails,
		IsUserDefine,
		OtherCode,
		PurchaseUnit,
		PurConFactor,
		PurchaseTax,
		TaxatRetailPrice,
		SalesTaxCodeID,
		SalesTax,
		VATType,
		FloatingPrice,
		Currency,
		BelowCostSale,
		AllowPriceChange,
		WebItem,
		RFIDProduct,
		SizeName,
		SizeCode,
		ColorName,
		ColorCode
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cmbLineItem")]
	private ComboBox _cmbLineItem;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnSaveProducts")]
	private Button _btnSaveProducts;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("chkalreadyexists")]
	private CheckBox _chkalreadyexists;

	[AccessedThroughProperty("btnHelpUpdate")]
	private Button _btnHelpUpdate;

	[AccessedThroughProperty("btnFileLoadUpdate")]
	private Button _btnFileLoadUpdate;

	[AccessedThroughProperty("btnUpdateProduct")]
	private Button _btnUpdateProduct;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("chkEnhancedFun")]
	private CheckBox _chkEnhancedFun;

	private NameValueCollection mobjControlList;

	private bool blnWithSizeColor;

	private frmProgressBar_Dynamic frmProgBar;

	private global::Utility.Utility.EnumDataMode mode;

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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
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

	internal virtual ComboBox cmbLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbLineItem_SelectedIndexChanged;
			if (_cmbLineItem != null)
			{
				_cmbLineItem.SelectedIndexChanged -= value2;
			}
			_cmbLineItem = value;
			if (_cmbLineItem != null)
			{
				_cmbLineItem.SelectedIndexChanged += value2;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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
			_grdAllRecords = value;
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

	internal virtual Button btnSaveProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btnSaveProducts != null)
			{
				_btnSaveProducts.Click -= value2;
			}
			_btnSaveProducts = value;
			if (_btnSaveProducts != null)
			{
				_btnSaveProducts.Click += value2;
			}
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
			EventHandler value2 = Button1_Click_1;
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

	internal virtual CheckBox chkalreadyexists
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkalreadyexists;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkalreadyexists = value;
		}
	}

	internal virtual Button btnHelpUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpUpdate_Click;
			if (_btnHelpUpdate != null)
			{
				_btnHelpUpdate.Click -= value2;
			}
			_btnHelpUpdate = value;
			if (_btnHelpUpdate != null)
			{
				_btnHelpUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnFileLoadUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFileLoadUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFileLoadUpdate_Click;
			if (_btnFileLoadUpdate != null)
			{
				_btnFileLoadUpdate.Click -= value2;
			}
			_btnFileLoadUpdate = value;
			if (_btnFileLoadUpdate != null)
			{
				_btnFileLoadUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdateProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateProduct_Click;
			if (_btnUpdateProduct != null)
			{
				_btnUpdateProduct.Click -= value2;
			}
			_btnUpdateProduct = value;
			if (_btnUpdateProduct != null)
			{
				_btnUpdateProduct.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual CheckBox chkEnhancedFun
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnhancedFun;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnhancedFun = value;
		}
	}

	public frmProductLoader()
	{
		base.FormClosing += frmProductLoader_FormClosing;
		base.Resize += frmDefCombinitions_Resize;
		base.Load += frmDefCombinitions_Load;
		base.Activated += frmDefCombinitions_Activated;
		base.KeyDown += frmDefCombinitions_KeyDown;
		__ENCAddToList(this);
		blnWithSizeColor = false;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbLineItem = new System.Windows.Forms.ComboBox();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkEnhancedFun = new System.Windows.Forms.CheckBox();
		this.btnHelpUpdate = new System.Windows.Forms.Button();
		this.btnFileLoadUpdate = new System.Windows.Forms.Button();
		this.chkalreadyexists = new System.Windows.Forms.CheckBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnUpdateProduct = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSaveProducts = new System.Windows.Forms.Button();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.Label2.AccessibleDescription = "Title";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(2, 0);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(153, 24);
		label2.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Tag = "";
		this.Label2.Text = "Product Loader";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		this.Panel2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 72);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(1008, 482);
		panel2.Size = size;
		this.Panel2.TabIndex = 19;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 31);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(996, 442);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 12);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Line Item";
		this.cmbLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbLineItem;
		location = new System.Drawing.Point(81, 9);
		comboBox.Location = location;
		this.cmbLineItem.Name = "cmbLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbLineItem;
		size = new System.Drawing.Size(232, 21);
		comboBox2.Size = size;
		this.cmbLineItem.TabIndex = 1;
		System.Windows.Forms.Button button = this.btnLoadFile;
		location = new System.Drawing.Point(333, 7);
		button.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button2 = this.btnLoadFile;
		size = new System.Drawing.Size(80, 23);
		button2.Size = size;
		this.btnLoadFile.TabIndex = 2;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.chkEnhancedFun);
		this.Panel1.Controls.Add(this.btnHelpUpdate);
		this.Panel1.Controls.Add(this.btnFileLoadUpdate);
		this.Panel1.Controls.Add(this.chkalreadyexists);
		this.Panel1.Controls.Add(this.btnHelp);
		this.Panel1.Controls.Add(this.btnLoadFile);
		this.Panel1.Controls.Add(this.cmbLineItem);
		this.Panel1.Controls.Add(this.Label1);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(6, 27);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(1008, 39);
		panel4.Size = size;
		this.Panel1.TabIndex = 18;
		this.chkEnhancedFun.Checked = true;
		this.chkEnhancedFun.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkEnhancedFun;
		location = new System.Drawing.Point(799, 10);
		checkBox.Location = location;
		this.chkEnhancedFun.Name = "chkEnhancedFun";
		System.Windows.Forms.CheckBox checkBox2 = this.chkEnhancedFun;
		size = new System.Drawing.Size(126, 18);
		checkBox2.Size = size;
		this.chkEnhancedFun.TabIndex = 7;
		this.chkEnhancedFun.Text = "Enhanced Loader ";
		this.chkEnhancedFun.UseVisualStyleBackColor = true;
		this.btnHelpUpdate.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelpUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button3 = this.btnHelpUpdate;
		location = new System.Drawing.Point(573, 7);
		button3.Location = location;
		this.btnHelpUpdate.Name = "btnHelpUpdate";
		System.Windows.Forms.Button button4 = this.btnHelpUpdate;
		size = new System.Drawing.Size(27, 23);
		button4.Size = size;
		this.btnHelpUpdate.TabIndex = 5;
		this.ToolTip1.SetToolTip(this.btnHelpUpdate, "Help");
		this.btnHelpUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFileLoadUpdate;
		location = new System.Drawing.Point(448, 7);
		button5.Location = location;
		this.btnFileLoadUpdate.Name = "btnFileLoadUpdate";
		System.Windows.Forms.Button button6 = this.btnFileLoadUpdate;
		size = new System.Drawing.Size(120, 23);
		button6.Size = size;
		this.btnFileLoadUpdate.TabIndex = 4;
		this.btnFileLoadUpdate.Text = "Load File for Update";
		this.ToolTip1.SetToolTip(this.btnFileLoadUpdate, "Load File for Update");
		this.btnFileLoadUpdate.UseVisualStyleBackColor = true;
		this.chkalreadyexists.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkalreadyexists;
		location = new System.Drawing.Point(605, 11);
		checkBox3.Location = location;
		this.chkalreadyexists.Name = "chkalreadyexists";
		System.Windows.Forms.CheckBox checkBox4 = this.chkalreadyexists;
		size = new System.Drawing.Size(194, 17);
		checkBox4.Size = size;
		this.chkalreadyexists.TabIndex = 6;
		this.chkalreadyexists.Text = "Check if any attribute does not exist";
		this.chkalreadyexists.UseVisualStyleBackColor = true;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button7 = this.btnHelp;
		location = new System.Drawing.Point(416, 7);
		button7.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button8 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button8.Size = size;
		this.btnHelp.TabIndex = 3;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnUpdateProduct);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveProducts);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(6, 556);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(5);
		panel6.Padding = padding;
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1008, 44);
		panel7.Size = size;
		this.Panel3.TabIndex = 19;
		System.Windows.Forms.Button button9 = this.btnUpdateProduct;
		location = new System.Drawing.Point(662, 1);
		button9.Location = location;
		this.btnUpdateProduct.Name = "btnUpdateProduct";
		System.Windows.Forms.Button button10 = this.btnUpdateProduct;
		size = new System.Drawing.Size(140, 40);
		button10.Size = size;
		this.btnUpdateProduct.TabIndex = 8;
		this.btnUpdateProduct.Text = "Update Product >>>";
		this.ToolTip1.SetToolTip(this.btnUpdateProduct, "Update Product >>>");
		this.btnUpdateProduct.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(953, 1);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 41);
		button12.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnSaveProducts;
		location = new System.Drawing.Point(807, 1);
		button13.Location = location;
		this.btnSaveProducts.Name = "btnSaveProducts";
		System.Windows.Forms.Button button14 = this.btnSaveProducts;
		size = new System.Drawing.Size(140, 40);
		button14.Size = size;
		this.btnSaveProducts.TabIndex = 7;
		this.btnSaveProducts.Text = "Save Product >>>";
		this.btnSaveProducts.UseVisualStyleBackColor = true;
		this.AccessibleDescription = "Reports";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1018, 637);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label2);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductLoader";
		this.Text = "Product Loader";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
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
		try
		{
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable.Rows[0]["Product Code"] = string.Empty;
			dataTable.Columns.Add("Name", typeof(string), "'(' + [Product Code] + ')   ' + [Line Item Name]");
			cmbLineItem.DisplayMember = "Name";
			cmbLineItem.ValueMember = "Line Item ID";
			cmbLineItem.DataSource = dataTable;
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
			grdAllRecords.RootTable.SortKeys.Clear();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			if (!(grdAllRecords.DataSource is DataTable))
			{
				return;
			}
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			foreach (DataColumn column in dataTable.Columns)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.ColumnName, "CreationDate", TextCompare: false) == 0)
				{
					grdAllRecords.RootTable.Columns[20].FormatString = "dd/MM/yyyy";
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyGridSettingsUpdate(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.SortKeys.Clear();
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
				btnLoadFile.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				if (mobjControlList["btnSave"] == null)
				{
					btnLoadFile.Enabled = false;
				}
				else
				{
					btnLoadFile.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) != 0)
			{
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
			if (Screen.PrimaryScreen.Bounds.Width > 1024)
			{
				Button button;
				Point location;
				checked
				{
					Panel1.Width = (int)Math.Round((double)Screen.PrimaryScreen.Bounds.Width * 0.985);
					Panel2.Width = (int)Math.Round((double)Screen.PrimaryScreen.Bounds.Width * 0.985);
					Panel2.Height = (int)Math.Round((double)ClientSize.Height * 0.8);
					Panel3.Width = (int)Math.Round((double)Screen.PrimaryScreen.Bounds.Width * 0.985);
					Panel panel = Panel3;
					location = new Point(6, ClientSize.Height - Panel3.Height - 10);
					panel.Location = location;
					button = btnExit;
				}
				location = new Point(checked(Panel3.Width - btnExit.Width - 10), checked(Panel3.Height - btnExit.Height) / 2);
				button.Location = location;
				btnExit.Anchor = AnchorStyles.Right;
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
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		checked
		{
			bool result;
			try
			{
				if (grdAllRecords.RootTable == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
					result = false;
				}
				else if (cmbLineItem.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
					cmbLineItem.Focus();
					result = false;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(grdAllRecords.RootTable.Columns.Count, Interaction.IIf(!blnWithSizeColor, Enum.GetValues(typeof(EnumGrid)).Length, Enum.GetValues(typeof(EnumGridWithSizeColor)).Length), TextCompare: false) && !chkEnhancedFun.Checked) ? true : false)
				{
					if (!blnWithSizeColor)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidNoOfColumns") + "(Product Template Columns: " + Conversions.ToString(grdAllRecords.RootTable.Columns.Count) + ", Excel File Columns: " + Conversions.ToString(Enum.GetValues(typeof(EnumGrid)).Length) + ")");
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidNoOfColumns") + "(Product Template Columns: " + Conversions.ToString(grdAllRecords.RootTable.Columns.Count) + ", Excel File Columns: " + Conversions.ToString(Enum.GetValues(typeof(EnumGridWithSizeColor)).Length) + ")");
					}
					result = false;
				}
				else
				{
					int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
					bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"));
					mdiProgressBar.Minimum = 0;
					mdiProgressBar.Maximum = grdAllRecords.RecordCount;
					bool flag2 = true;
					foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
						{
							flag2 = false;
							break;
						}
					}
					int num2 = (flag2 ? 1 : 0);
					int num3 = grdAllRecords.RecordCount - 1;
					int num4 = num2;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 <= num6)
						{
							mdiProgressBar.PerformStep();
							if (funIsSpecialcharacter(Strings.Trim(grdAllRecords.GetRow(num2).Cells[0].Text.Trim())))
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSpChrFound") + "[  " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ]");
								result = false;
								break;
							}
							if (Strings.Len(grdAllRecords.GetRow(num2).Cells[0].Text.Trim()) != num && !flag)
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCodeLength") + " [  " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ]");
								result = false;
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num2).Cells[20].Text.Trim(), string.Empty, TextCompare: false) != 0)
							{
								try
								{
									string s = grdAllRecords.GetRow(num2).Cells[20].Text.ToString().Trim();
									string[] formats = new string[21]
									{
										"yyyy-MM-dd", "MM/dd/yyyy", "dd-MM-yyyy", "dd/MMM/yyyy", "MM-dd-yyyy", "yyyyMMdd", "ddMMyyyy", "dd/MM/yyyy", "MMM dd, yyyy", "dd MMM yyyy",
										"yyyy/MM/dd", "d-M-yyyy", "d/MM/yyyy", "d MMM yyyy", "yyyy.MM.dd", "dd.MM.yyyy", "dd MMM, yyyy", "MM.dd.yyyy", "MMMM dd, yyyy", "dd-MM-yyyy HH:mm:ss",
										"yyyy/MM/dd HH:mm:ss"
									};
									if (!DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _))
									{
										throw new FormatException("The date format is not recognized.");
									}
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidDateFormate") + " ' " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ' ");
									result = false;
									ProjectData.ClearProjectError();
									break;
								}
							}
							if (grdAllRecords.GetRow(num2).Cells[0].Text.Trim().Contains(" "))
							{
								ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateProductCode") + "[ " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ]");
								result = false;
								break;
							}
							if (Mode != global::Utility.Utility.EnumDataMode.Edit)
							{
								if (grdAllRecords.GetRow(num2).Cells[18].Text.Trim().Contains(" "))
								{
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode1") + "[ " + grdAllRecords.GetRow(num2).Cells[18].Text.Trim() + " ]");
									result = false;
									break;
								}
								if (grdAllRecords.GetRow(num2).Cells[23].Text.Trim().Contains(" "))
								{
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode2") + "[ " + grdAllRecords.GetRow(num2).Cells[23].Text.Trim() + " ]");
									result = false;
									break;
								}
								if (grdAllRecords.GetRow(num2).Cells[24].Text.Trim().Contains(" "))
								{
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode3") + "[ " + grdAllRecords.GetRow(num2).Cells[24].Text.Trim() + " ]");
									result = false;
									break;
								}
								if (grdAllRecords.GetRow(num2).Cells[25].Text.Trim().Contains(" "))
								{
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode4") + "[ " + grdAllRecords.GetRow(num2).Cells[25].Text.Trim() + " ]");
									result = false;
									break;
								}
								if (grdAllRecords.GetRow(num2).Cells[26].Text.Trim().Contains(" "))
								{
									ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateBarcode5") + "[ " + grdAllRecords.GetRow(num2).Cells[26].Text.Trim() + " ]");
									result = false;
									break;
								}
							}
							num4++;
							continue;
						}
						mdiProgressBar.Value = 0;
						result = true;
						break;
					}
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
			finally
			{
				mdiProgressBar.Value = 0;
			}
			return result;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public bool IsValidateForUpdate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		checked
		{
			try
			{
				if (grdAllRecords.RootTable == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
					return false;
				}
				if (cmbLineItem.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLineItemValidation"));
					cmbLineItem.Focus();
					return false;
				}
				if ((grdAllRecords.RootTable.Columns.Count != Enum.GetValues(typeof(EnumGridUpdate)).Length && !chkEnhancedFun.Checked) ? true : false)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidNoOfColumns") + "(Product Template Columns: " + Conversions.ToString(grdAllRecords.RootTable.Columns.Count) + ", Excel File Columns: " + Conversions.ToString(Enum.GetValues(typeof(EnumGridUpdate)).Length) + ")");
					return false;
				}
				int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"));
				mdiProgressBar.Minimum = 0;
				mdiProgressBar.Maximum = grdAllRecords.RecordCount;
				bool flag2 = true;
				foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
					{
						flag2 = false;
						break;
					}
				}
				int num2 = (flag2 ? 1 : 0);
				int num3 = grdAllRecords.RecordCount - 1;
				int num4 = num2;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					mdiProgressBar.PerformStep();
					if (funIsSpecialcharacter(Strings.Trim(grdAllRecords.GetRow(num2).Cells[0].Text.Trim())))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSpChrFound") + "[  " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ]");
						return false;
					}
					if (Strings.Len(grdAllRecords.GetRow(num2).Cells[0].Text.Trim()) != num && !flag)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCodeLength") + " [  " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ]");
						return false;
					}
					if (grdAllRecords.GetRow(num2).Cells[0].Text.Trim().Contains(" "))
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateProductCode") + "[ " + grdAllRecords.GetRow(num2).Cells[0].Text.Trim() + " ]");
						return false;
					}
					num4++;
				}
				mdiProgressBar.Value = 0;
				return true;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				mdiProgressBar.Value = 0;
			}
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

	public bool Save(string Condition = "")
	{
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName"));
		bool flag5 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueOtherCode"));
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		frmDefProduct frmDefProduct2 = new frmDefProduct();
		DataView mendatoryFieldList = frmDefProduct2.GetMendatoryFieldList();
		checked
		{
			bool result2 = default(bool);
			try
			{
				Cursor = Cursors.WaitCursor;
				if (IsValidate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						ActivityLog activityLog = new ActivityLog();
						grdAllRecords.RootTable.Groups.Clear();
						long num = 0L;
						string empty = string.Empty;
						mdiProgressBar.Minimum = 0;
						mdiProgressBar.Maximum = grdAllRecords.RecordCount + 1;
						int num2 = Conversions.ToInteger(cmbLineItem.SelectedValue);
						string commandText = " INSERT INTO tblDefProducts (line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor,number_of_pieces,Manufacture_type, other_code, EnteredBy, EnteredDate,HSCode,Sale_Tax,vat,Tax_At_Retail_Price, vat_type,InternalComments , Technical_details) VALUES     (@LineItemID, @ProductNumber, @ProductCode, @ProductName,  @CategoryID, @ProductGroupID, @AgeGroupID, @GenderID, @PackagingCodeID , @ProductLifeID, @ValueAdditionID, @CalendarSeasonID, @AcquireTypeID, @PurchaseTypeID, @SupplierID, 1, 1 , @CreationDate, 1 , @AverageCost, @SubCategoryID, 0 , @Pur_Con_factor,@number_of_pieces,@ManufacturetypeID, @OtherCode, @EnteredBy, @EnteredDate, @HSCode, @PurchaseTax, @SalesTax, @TaxatRetailPrice, @VATType, @InternalComments, @TechnicalDetails) select ident_current('tblDefProducts')";
						SqlParameter[] array = new SqlParameter[31]
						{
							SQLHelper.CreateParameter("@LineItemID", SqlDbType.Int, RuntimeHelpers.GetObjectValue(cmbLineItem.SelectedValue)),
							SQLHelper.CreateParameter("@ProductNumber", SqlDbType.VarChar, null),
							SQLHelper.CreateParameter("@ProductCode", SqlDbType.VarChar, null),
							SQLHelper.CreateParameter("@ProductName", SqlDbType.NVarChar, null),
							SQLHelper.CreateParameter("@CategoryID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@ProductGroupID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@AgeGroupID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@GenderID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@PackagingCodeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@ProductLifeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@ValueAdditionID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@CalendarSeasonID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@AcquireTypeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@PurchaseTypeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@SupplierID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@TechnicalDetails", SqlDbType.NVarChar, null),
							SQLHelper.CreateParameter("@AverageCost", SqlDbType.Float, null),
							SQLHelper.CreateParameter("@SubCategoryID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@Pur_Con_factor", SqlDbType.Decimal, null),
							SQLHelper.CreateParameter("@CreationDate", SqlDbType.DateTime, null),
							SQLHelper.CreateParameter("@number_of_pieces", SqlDbType.NVarChar, null),
							SQLHelper.CreateParameter("@ManufacturetypeID", SqlDbType.Int, null),
							SQLHelper.CreateParameter("@OtherCode", SqlDbType.NVarChar, null),
							SQLHelper.CreateParameter("@EnteredBy", SqlDbType.Int, null),
							null,
							null,
							null,
							null,
							null,
							null,
							null
						};
						array[23].Value = ModUtlVariables.gObjUserInfo.UserID;
						array[24] = SQLHelper.CreateParameter("@EnteredDate", SqlDbType.DateTime, null);
						array[24].Value = CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt");
						array[25] = SQLHelper.CreateParameter("@HSCode", SqlDbType.NVarChar, null);
						array[26] = SQLHelper.CreateParameter("@PurchaseTax", SqlDbType.Decimal, null);
						array[27] = SQLHelper.CreateParameter("@SalesTax", SqlDbType.Decimal, null);
						array[28] = SQLHelper.CreateParameter("@TaxatRetailPrice", SqlDbType.Int, null);
						array[29] = SQLHelper.CreateParameter("@VATType", SqlDbType.Int, null);
						array[30] = SQLHelper.CreateParameter("@InternalComments", SqlDbType.NVarChar, null);
						DataRow dataRow = null;
						StringBuilder stringBuilder = new StringBuilder();
						int num3 = 0;
						if (!blnWithSizeColor)
						{
							stringBuilder.AppendLine("Record Number        Product Code        Reason");
							bool flag6 = true;
							foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
								{
									flag6 = false;
									break;
								}
							}
							int num4 = (flag6 ? 1 : 0);
							int num5 = grdAllRecords.RecordCount - 1;
							int num6 = num4;
							while (true)
							{
								int num7 = num6;
								int num8 = num5;
								if (num7 <= num8)
								{
									flag = false;
									flag2 = false;
									flag3 = false;
									Application.DoEvents();
									Application.DoEvents();
									Application.DoEvents();
									Application.DoEvents();
									Application.DoEvents();
									Application.DoEvents();
									Application.DoEvents();
									mdiProgressBar.Increment(1);
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										num3++;
										stringBuilder.Append(num6 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Code not Given");
										stringBuilder.AppendLine();
										goto IL_851a;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[1].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										num3++;
										stringBuilder.Append(num6 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Name not Given");
										stringBuilder.AppendLine();
										goto IL_851a;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[2].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlcategory'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgMendCategory"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[3].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlsubcategory'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgSubCategory"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[4].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductGroup'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgProductGroup"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[5].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable1'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Variable1 is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[25].Value = grdAllRecords.GetRow(num6).Cells[28].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[28].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtHSCode'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product HSCode is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[26].Value = grdAllRecords.GetRow(num6).Cells[29].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[29].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtsalestax'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Purchase Tax is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[27].Value = grdAllRecords.GetRow(num6).Cells[30].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[30].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtVAT'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Sales Tax is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[28].Value = grdAllRecords.GetRow(num6).Cells[31].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[31].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'Tax_At_Retail_Price'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Tax at Retail Price is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[29].Value = grdAllRecords.GetRow(num6).Cells[32].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[32].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'vat_type'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product VAT type is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[30].Value = grdAllRecords.GetRow(num6).Cells[34].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[34].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtInternalComments'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product InternalComments type is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									array[15].Value = grdAllRecords.GetRow(num6).Cells[33].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[33].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtTechnicalDetail'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product TechnicalDetails type is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if ((((array[26].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[26].Value = 0;
									}
									else
									{
										array[26].Value = grdAllRecords.GetRow(num6).Cells[29].Text.Trim();
									}
									if ((((array[27].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[27].Value = 0;
									}
									else
									{
										array[27].Value = grdAllRecords.GetRow(num6).Cells[30].Text.Trim();
									}
									if ((((array[28].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[28].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[28].Value, 0, TextCompare: false), "0")))
									{
										array[28].Value = 0;
									}
									else
									{
										array[28].Value = 1;
									}
									if ((((array[29].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[29].Value = 0;
									}
									else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[29].Value)))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "Percentage", TextCompare: false))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "PERCENTAGE", TextCompare: false))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "percentage", TextCompare: false))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "value", TextCompare: false))
									{
										array[29].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "Value", TextCompare: false))
									{
										array[29].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "VALUE", TextCompare: false))
									{
										array[29].Value = 1;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[29].Value, 0, TextCompare: false), "0")))
									{
										array[29].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[29].Value, 1, TextCompare: false), "1")))
									{
										array[29].Value = 1;
									}
									else
									{
										array[29].Value = 0;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[7].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable2'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Variable2 is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[10].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlcalSeason'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgCalSeason"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[6].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable4'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Variable4 is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[9].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable5'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Variable5 is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[8].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable3'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Variable3 is required.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[13].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlSupplier'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgSupplier"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[11].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlAcquireType'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgAcquireType"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[12].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlPurchaseType'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgPurchaseType"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[22].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlManufacture'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgManufacturing"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[19].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtPurconFactor'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgPurConvFactr"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[17].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[17].Text.Trim(), "0", TextCompare: false) == 0))
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtAvgCost'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gMsgAvgCost"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[16].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[16].Text.Trim(), "0", TextCompare: false) == 0))
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtPrice'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gMsgPrice"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtVendorCode'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gMsgVendorCode"));
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text, string.Empty, TextCompare: false) != 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[18].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[23].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[24].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[26].Text.ToUpper(), TextCompare: false) == 0)))
									{
										num3++;
										stringBuilder.Append(num6 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product code should not be equal to the alternate barcode(s).");
										stringBuilder.AppendLine();
										goto IL_851a;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text, string.Empty, TextCompare: false) != 0)
									{
										bool flag7 = false;
										if (ValidateBarcode(grdAllRecords.GetRow(num6).Cells[0].Text.Trim(), sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product code already exists.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[18].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[23].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[24].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[26].Text.ToUpper(), TextCompare: false) == 0))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product alternate barcode should not be equal to the other alternate barcode's.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
										bool flag8 = false;
										if (ValidateBarcode(grdAllRecords.GetRow(num6).Cells[18].Text, sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Alternate barcode already exists.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[23].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[23].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[24].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[23].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[23].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[26].Text.ToUpper(), TextCompare: false) == 0))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product alternate barcode should not be equal to the other alternate barcode's.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
										bool flag9 = false;
										if (ValidateBarcode(grdAllRecords.GetRow(num6).Cells[23].Text, sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Alternate barcode already exists.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[24].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[24].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[24].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[26].Text.ToUpper(), TextCompare: false) == 0))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product alternate barcode should not be equal to the other alternate barcode's.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
										bool flag10 = false;
										if (ValidateBarcode(grdAllRecords.GetRow(num6).Cells[24].Text, sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Alternate barcode already exists.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[25].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[25].Text.ToUpper(), grdAllRecords.GetRow(num6).Cells[26].Text.ToUpper(), TextCompare: false) == 0)
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product alternate barcode should not be equal to the other alternate barcode's.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
										bool flag11 = false;
										if (ValidateBarcode(grdAllRecords.GetRow(num6).Cells[25].Text, sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Alternate barcode already exists.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[26].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										bool flag12 = false;
										if (ValidateBarcode(grdAllRecords.GetRow(num6).Cells[26].Text, sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Alternate barcode already exists.");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
									}
									empty = "Select Product_Code From tblDefProducts Where Product_Code ='" + grdAllRecords.GetRow(num6).Cells[0].Text + "'";
									dataRow = ReturnDataRow(empty, sqlTransaction);
									if (dataRow != null)
									{
										flag3 = true;
									}
									if (dataRow == null)
									{
										if (flag4)
										{
											empty = "SELECT item_name FROM tblDefProducts  WHERE item_name = N'" + grdAllRecords.GetRow(num6).Cells[1].Text.Replace("'", "''") + "'";
											dataRow = ReturnDataRow(empty, sqlTransaction);
											if (dataRow != null)
											{
												flag = true;
											}
										}
										if (dataRow == null && flag5 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											empty = "SELECT other_Code FROM tblDefProducts  WHERE other_code = '" + grdAllRecords.GetRow(num6).Cells[27].Text.Replace("'", "''") + "'";
											dataRow = ReturnDataRow(empty, sqlTransaction);
											if (dataRow != null)
											{
												flag2 = true;
											}
										}
									}
									if (dataRow != null)
									{
										num3++;
										stringBuilder.Append(num6 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text);
										if (flag3)
										{
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Product Code already exist");
										}
										else if (flag)
										{
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Product name already exist");
										}
										else if (flag2)
										{
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Vendor Code already exist");
										}
										stringBuilder.AppendLine();
										goto IL_851a;
									}
									array[1].Value = grdAllRecords.GetRow(num6).Cells[0].Text.Trim();
									array[2].Value = grdAllRecords.GetRow(num6).Cells[0].Text.Trim();
									string[] array2 = grdAllRecords.GetRow(num6).Cells[1].Text.Split(' ');
									string text = string.Empty;
									if (array2.Length > 1)
									{
										string[] array3 = array2;
										foreach (string text2 in array3)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
											{
												text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? (text + " " + text2.Trim()) : text2.Trim());
											}
										}
										array[3].Value = text;
									}
									else
									{
										array[3].Value = grdAllRecords.GetRow(num6).Cells[1].Text.Trim();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[2].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select category_id From tblDefCategory Where field_name = N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[4].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select [defect_id] From [tblDefDefects] Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''"), "'  and line_item_id ="), dataRow[0]), ""));
												dataRow = ReturnDataRow(empty, sqlTransaction);
												if (dataRow == null)
												{
													if (chkalreadyexists.Checked)
													{
														num3++;
														stringBuilder.Append(num6 + 2);
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[3].Text.Trim() + " ) not defined");
														stringBuilder.AppendLine();
														goto IL_851a;
													}
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[4].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
													array[17].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Loader";
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
													activityLog.TableName = "tblDefDefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												}
												else
												{
													array[17].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
												}
											}
											else
											{
												array[17].Value = DBNull.Value;
											}
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[2].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[2].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "' , N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
											array[4].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''")), "' , N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''")), "' ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcategory (category_id,  line_item_id, field_name, field_code,candela_client_id)  values (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "\\'")), "' , N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												if (chkalreadyexists.Checked)
												{
													num3++;
													stringBuilder.Append(num6 + 2);
													stringBuilder.Append("\t");
													stringBuilder.Append("\t");
													stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[3].Text.Trim() + " ) not defined");
													stringBuilder.AppendLine();
													goto IL_851a;
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[4].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
												array[17].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Loader";
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											}
											else
											{
												array[17].Value = DBNull.Value;
											}
										}
									}
									else
									{
										array[4].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[4].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[5].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[4].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[4].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
											array[5].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (", array[5].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductgroups (product_group_id, line_item_id, field_name, field_code,candela_client_id) values (", array[5].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[5].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[5].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[6].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[5].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[5].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
											array[6].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefagegroups (age_group_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[6].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[6].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[7].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[6].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[6].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
											array[7].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (", array[7].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductgender ( product_gender_id, field_name, field_code,candela_client_id)  values (", array[7].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ")"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[7].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[7].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[8].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[7].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[7].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
											array[8].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (", array[8].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefpackagingcodes (packaging_code_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[8].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[8].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[8].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[9].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[8].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[8].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
											array[9].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductlifetype (product_life_type_id, field_name, field_code,candela_client_id)  values (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[9].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[9].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[10].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[9].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[9].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
											array[10].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (", array[10].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductvalueadditionby ( value_addition_by_id, field_name, field_code,candela_client_id)  values (", array[10].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[10].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[10].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[11].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[10].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[10].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
											array[11].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (", array[11].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcalendarseasons (calendar_season_id,  field_name,field_code ,candela_client_id) values (", array[11].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[11].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[11].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num6).Cells[11].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[12].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[11].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[11].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "DECLARE  @cboid INT SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'CboProductAcquireType'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',@cboid, N'" + grdAllRecords.GetRow(num6).Cells[11].Text.Trim().Replace("'", "''") + "') Select @cboid";
											array[12].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',", array[12].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[11].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[12].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[12].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num6).Cells[12].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[13].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[12].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[12].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductPurchaseType'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',@cboid, N'" + grdAllRecords.GetRow(num6).Cells[12].Text.Trim().Replace("'", "''") + "') Select @cboid ";
											array[13].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',", array[13].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[12].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[13].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[13].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[14].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[13].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[13].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_851a;
											}
											empty = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
											array[14].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (", array[14].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" insert into tbldefsuppliers(supplier_id, field_name,field_code,candela_client_id) values (", array[14].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[14].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												double num9 = 0.0;
												try
												{
													num9 = double.Parse(grdAllRecords.GetRow(num6).Cells[14].Text.Trim());
												}
												catch (Exception ex)
												{
													ProjectData.SetProjectError(ex);
													Exception ex2 = ex;
													num9 = 0.0;
													ProjectData.ClearProjectError();
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,  comments,user_id ) values ('", array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "',"), num9), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "') "), " Select Ident_current('tblSupplierClosingBalance')"));
												long num10 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblSupplierClosingBalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ) values (" + Conversions.ToString(num10), " , '"), array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "',"), num9), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "') "));
												activityLog.TableName = "tblSupplierClosingBalance";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Loader";
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblsupplierclosingbalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ,candela_client_id) values (" + Conversions.ToString(num10), " , '"), array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "',"), num9), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "',"), global::Utility.Utility.gintWebStoreID), ") "));
												activityLog.TableName = "tblSupplierClosingBalance";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '", array[14].Value), "')"));
												if (new DAL.DALReports().GetDataTable(empty, sqlTransaction).Rows.Count == 1)
												{
													empty = "select distinct max(batch_no) from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID);
													dataRow = new DAL.DALReports().ReturnDataRow(empty, sqlTransaction);
													int num11 = 0;
													num11 = ((dataRow == null) ? 1 : ((int)Math.Round(Conversion.Val(dataRow[0].ToString()) + 1.0)));
													long num12 = new DAL.DALReports().GetMaxID("tblSupplierInvoice", "invoice_id", global::Utility.Utility.gintFirstWareHouseShopID, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSupplierInvoice (invoice_id,invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount)  values (" + Conversions.ToString(num12), ",'ClosingInv','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID)), "','"), array[14].Value), "',"), num9), ",'Credit','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','DummBill','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), num11), "','0') "));
													string commandText2 = empty;
													long RecrodAffected = 0L;
													SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
													activityLog.TableName = "tblSupplierInvoice";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Loader";
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblsupplierinvoice (invoice_id,invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,candela_client_id)  values (" + Conversions.ToString(num12), ",'ClosingInv','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "','"), Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID)), "','"), array[14].Value), "',"), num9), ",'Credit','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "','DummBill','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "','"), num11), "','0',"), global::Utility.Utility.gintWebStoreID), ") "));
													activityLog.TableName = "tblSupplierInvoice";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												}
											}
										}
									}
									else
									{
										array[14].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[17].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[16].Value = Conversion.Val(grdAllRecords.GetRow(num6).Cells[17].Text.Trim());
									}
									else
									{
										array[16].Value = 0;
									}
									try
									{
										array[18].Value = Conversion.Val(grdAllRecords.GetRow(num6).Cells[19].Text.Trim());
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										array[18].Value = 0;
										ProjectData.ClearProjectError();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[20].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										try
										{
											string s = grdAllRecords.GetRow(num6).Cells[20].Text.Trim();
											string[] formats = new string[15]
											{
												"dd/MMM/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yyyy", "MMM dd, yyyy", "dd MMM yyyy", "MM-dd-yyyy", "yyyy/MM/dd", "yyyyMMdd",
												"dd.MM.yyyy", "d-M-yyyy", "d/MM/yyyy", "d MMM yyyy", "yyyy.MM.dd"
											};
											if (DateTime.TryParseExact(s, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
											{
												array[19].Value = Strings.Format(result, "yyyy-MM-dd");
												goto IL_742c;
											}
											ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidDateFormate") + "[ " + grdAllRecords.GetRow(num6).Cells[0].Text.Trim() + " ]");
											result2 = false;
										}
										catch (Exception ex5)
										{
											ProjectData.SetProjectError(ex5);
											Exception ex6 = ex5;
											ModUtlGlobalFunctions.ShowValidationMessage("An unexpected error occurred: " + ex6.Message);
											result2 = false;
											ProjectData.ClearProjectError();
										}
										break;
									}
									array[19].Value = Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd");
									goto IL_742c;
								}
								sqlTransaction.Commit();
								ModUtlGlobalFunctions.AddSupplierListToHashTable();
								ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
								ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
								ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
								ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
								ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
								ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
								ModUtlGlobalFunctions.AddCategoryListToHashTable();
								ModUtlGlobalFunctions.AddProductGroupListToHashTable();
								ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
								ModUtlGlobalFunctions.AddProductAcquireTypeListToHashTable();
								ModUtlGlobalFunctions.AddProductManufacturerListToHashTable();
								ModUtlGlobalFunctions.AddProductPurchaseTypeListToHashTable();
								ModUtlGlobalFunctions.AddProductListToHashTable();
								ModUtlGlobalFunctions.AddSKUListToHashTable();
								mdiProgressBar.Value = 0;
								ModUtlGlobalFunctions.ShowInformationMessage("Loader file processed successfully");
								StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "/../Product Loader Log File.txt");
								try
								{
									string fullPath = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Product Loader Log File.txt");
									string gstrReportPath = ModUtlVariables.gstrReportPath;
									string[] array4 = gstrReportPath.Split('\\');
									streamWriter.Write(stringBuilder.ToString());
									streamWriter.Flush();
									streamWriter.Close();
									if (num3 > 0)
									{
										ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num3) + " products are not saved.\r\nYou can check log file " + fullPath + " in Candela installation folder");
									}
								}
								catch (Exception ex7)
								{
									ProjectData.SetProjectError(ex7);
									Exception ex8 = ex7;
									streamWriter.Close();
									ProjectData.ClearProjectError();
								}
								break;
								IL_742c:
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[21].Text.Trim(), string.Empty, TextCompare: false) != 0)
								{
									array[20].Value = grdAllRecords.GetRow(num6).Cells[21].Text.Trim();
								}
								else
								{
									array[20].Value = DBNull.Value;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[22].Text.Trim(), string.Empty, TextCompare: false) != 0)
								{
									empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num6).Cells[22].Text.Trim().Replace("'", "''") + "'";
									dataRow = ReturnDataRow(empty, sqlTransaction);
									if (dataRow != null)
									{
										array[21].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
									}
									else
									{
										if (chkalreadyexists.Checked)
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[22].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[22].Text.Trim() + " ) not defined");
											stringBuilder.AppendLine();
											goto IL_851a;
										}
										empty = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductManufacturedBy'";
										empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',@cboid, N'" + grdAllRecords.GetRow(num6).Cells[22].Text.Trim().Replace("'", "''") + "') Select @cboid ";
										array[21].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',", array[21].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[22].Text.Trim().Replace("'", "''")), "')"));
										activityLog.TableName = "cboTableCollection";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = empty;
										activityLog.Source = "Product Loader";
										UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									}
								}
								else
								{
									array[21].Value = DBNull.Value;
								}
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim(), string.Empty, TextCompare: false) != 0)
								{
									array[22].Value = grdAllRecords.GetRow(num6).Cells[27].Text.Trim();
								}
								else
								{
									array[22].Value = DBNull.Value;
								}
								int num13 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, array)));
								string sQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO tblDefProducts (Product_id, line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Technical_details, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor,number_of_pieces,Manufacture_type , Other_Code, EnteredBy, EnteredDate, HSCode, Sale_Tax, vat, Tax_At_Retail_Price, vat_type ) VALUES     (" + Conversions.ToString(num13), " ,"), array[0].Value), " ,'"), array[1].Value), "','"), array[2].Value), "',"), " N'"), array[3].Value.ToString().Replace("'", "''")), "',"), Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","), Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","), Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), " , "), Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), " ,"), Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","), Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ", "), Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), " ,"), Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), " ,"), Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ", "), Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), " ,"), Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","), Interaction.IIf(array[15].Value == DBNull.Value, "NULL", " N'" + array[15].Value.ToString().Replace("'", "''") + "'")), ", "), " 1, 1 ,'"), array[19].Value), "', 1 ,"), Interaction.IIf(array[16].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[16].Value))), ","), Interaction.IIf(array[17].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[17].Value))), " , "), " 0 , "), Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ","), Interaction.IIf(array[20].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[20].Value))), ","), Interaction.IIf(array[21].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[21].Value))), ","), Interaction.IIf(array[22].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("N'", array[22].Value), "'"))), ", "), array[23].Value), ", '"), array[24].Value), "', '"), array[25].Value), "', "), array[26].Value), ", "), array[27].Value), ", "), array[28].Value), ", "), array[29].Value), ")"));
								activityLog.TableName = "tblDefProducts";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = sQL;
								activityLog.Source = "Product Loader";
								UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
								sQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tbldefproducts (product_id, line_item_id, product_number, product_code, item_name, category_id, product_group_id, age_groups_id, gender, packaging_code_id, product_life_type, value_addition_by_id, calendar_season_id, acquire_type, purchase_type, supplier_id, technical_details, cost_type, basic_designed,creation_date,status,average_cost, subcategory_id, sort_order, pur_con_factor,number_of_pieces,manufacture_type , other_code, EnteredBy, EnteredDate, candela_client_id, HSCode, Sale_Tax, vat ) values  (" + Conversions.ToString(num13), " ,"), array[0].Value), " ,'"), array[1].Value), "','"), array[2].Value), "',"), " N'"), array[3].Value.ToString().Replace("'", "\\'")), "',"), Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","), Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","), Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), " , "), Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), " ,"), Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","), Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ", "), Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), " ,"), Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), " ,"), Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ", "), Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), " ,"), Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","), Interaction.IIf(array[15].Value == DBNull.Value, "NULL", " N'" + array[15].Value.ToString().Replace("'", "''") + "'")), ", "), " 1, 1 ,'"), array[19].Value), "', 1 ,"), Interaction.IIf(array[16].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[16].Value))), ","), Interaction.IIf(array[17].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[17].Value))), " , "), " 0 , "), Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ","), Interaction.IIf(array[20].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[20].Value))), ","), Interaction.IIf(array[21].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[21].Value))), ","), Interaction.IIf(array[22].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("N'", array[22].Value), "'"))), ", "), array[23].Value), ", '"), array[24].Value), "', '"), array[25].Value), "', "), array[26].Value), ", "), array[27].Value), ", "), array[28].Value), ", "), array[29].Value), ")"));
								activityLog.TableName = "tblDefProducts";
								activityLog.SQLType = "INSERT";
								activityLog.ShopID = 0;
								activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
								activityLog.SQL = sQL;
								UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
								proDefineDefaultSizeColor(num13, sqlTransaction, Conversion.Val(grdAllRecords.GetRow(num6).Cells[16].Text.ToString().Trim()), grdAllRecords.GetRow(num6).Cells[18].Text.Trim(), grdAllRecords.GetRow(num6).Cells[23].Text.Trim(), grdAllRecords.GetRow(num6).Cells[24].Text.Trim(), grdAllRecords.GetRow(num6).Cells[25].Text.Trim(), grdAllRecords.GetRow(num6).Cells[26].Text.Trim());
								goto IL_851a;
								IL_851a:
								num6++;
							}
						}
						else
						{
							stringBuilder.AppendLine("Record Number        Product Code        Reason");
							bool flag13 = true;
							foreach (GridEXCell item2 in (IEnumerable)grdAllRecords.GetRow(0).Cells)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item2.Value.ToString(), "", TextCompare: false) != 0)
								{
									flag13 = false;
									break;
								}
							}
							int num14 = (flag13 ? 1 : 0);
							int num15 = grdAllRecords.RecordCount - 1;
							int num16 = num14;
							while (true)
							{
								int num17 = num16;
								int num8 = num15;
								if (num17 > num8)
								{
									break;
								}
								int num18 = 0;
								int num19 = 0;
								int num20 = 0;
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								mdiProgressBar.Increment(1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text.Trim(), string.Empty, TextCompare: false) == 0)
								{
									num3++;
									stringBuilder.Append(num16 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append("Product code not given");
									stringBuilder.AppendLine();
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[1].Text.Trim(), string.Empty, TextCompare: false) == 0)
								{
									num3++;
									stringBuilder.Append(num16 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append("Product Name not given");
									stringBuilder.AppendLine();
								}
								else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[35].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[36].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[37].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[38].Text.Trim(), string.Empty, TextCompare: false) == 0))
								{
									num3++;
									stringBuilder.Append(num16 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append("Size or color information not complete");
									stringBuilder.AppendLine();
								}
								else
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[2].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlcategory'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgMendCategory"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[3].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlsubcategory'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgSubCategory"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[4].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductGroup'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgProductGroup"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[5].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable1'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Variable1 is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[7].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable2'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Variable2 is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[10].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlcalSeason'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgCalSeason"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[6].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable4'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Variable4 is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[9].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable5'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Variable5 is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[8].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlProductVariable3'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Variable3 is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[13].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlSupplier'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgSupplier"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[11].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlAcquireType'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgAcquireType"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[12].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlPurchaseType'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgPurchaseType"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[22].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'ddlManufacture'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgManufacturing"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[19].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtPurconFactor'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gmsgPurConvFactr"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[17].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[17].Text.Trim(), "0", TextCompare: false) == 0))
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtAvgCost'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gMsgAvgCost"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[16].Text.Trim(), string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[16].Text.Trim(), "0", TextCompare: false) == 0))
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtPrice'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gMsgPrice"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[27].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtVendorCode'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   " + ModUtlGlobalFunctions.GetMessageString("gMsgVendorCode"));
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[25].Value = grdAllRecords.GetRow(num16).Cells[28].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[28].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtHSCode'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product HSCode is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[26].Value = grdAllRecords.GetRow(num16).Cells[29].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[29].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtsalestax'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Purchase Tax is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[27].Value = grdAllRecords.GetRow(num16).Cells[30].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[30].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtVAT'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Sales Tax is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[28].Value = grdAllRecords.GetRow(num16).Cells[31].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[31].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'Tax_At_Retail_Price'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product Tax at Retail Price is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[29].Value = grdAllRecords.GetRow(num16).Cells[32].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[32].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'vat_type'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product VAT type is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[30].Value = grdAllRecords.GetRow(num16).Cells[34].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[34].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtInternalComments'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product InternalComments type is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									array[15].Value = grdAllRecords.GetRow(num16).Cells[33].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[33].Text.Trim(), string.Empty, TextCompare: false) == 0)
									{
										mendatoryFieldList.RowFilter = "form_name_new ='frmDefProduct' and ControlName = 'txtTechnicalDetail'";
										if (mendatoryFieldList.Count != 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(mendatoryFieldList[0][2], "True", TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text + "   Product TechnicalDetails type is required.");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
									}
									if ((((array[26].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[26].Value = 0;
									}
									else
									{
										array[26].Value = grdAllRecords.GetRow(num16).Cells[29].Text.Trim();
									}
									if ((((array[27].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[27].Value = 0;
									}
									else
									{
										array[27].Value = grdAllRecords.GetRow(num16).Cells[30].Text.Trim();
									}
									if ((((array[28].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[28].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[28].Value, 0, TextCompare: false), "0")))
									{
										array[28].Value = 0;
									}
									else
									{
										array[28].Value = 1;
									}
									if ((((array[29].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[29].Value = 0;
									}
									else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[29].Value)))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "Percentage", TextCompare: false))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "PERCENTAGE", TextCompare: false))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "percentage", TextCompare: false))
									{
										array[29].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "value", TextCompare: false))
									{
										array[29].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "Value", TextCompare: false))
									{
										array[29].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[29].Value, "VALUE", TextCompare: false))
									{
										array[29].Value = 1;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[29].Value, 0, TextCompare: false), "0")))
									{
										array[29].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[29].Value, 1, TextCompare: false), "1")))
									{
										array[29].Value = 1;
									}
									else
									{
										array[29].Value = 0;
									}
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" select * from tblDefSizes where field_name = N'" + grdAllRecords.GetRow(num16).Cells[35].Text.Trim(), "' and line_item_id = "), cmbLineItem.SelectedValue));
									DataRow dataRow2 = ReturnDataRow(empty, sqlTransaction);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" select * from tblDefSizes where field_code = N'" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim().PadLeft(3, '0'), "' and line_item_id = "), cmbLineItem.SelectedValue));
									DataRow dataRow3 = ReturnDataRow(empty, sqlTransaction);
									if ((((!chkEnhancedFun.Checked) ? 1u : 0u) | unchecked((uint)((chkEnhancedFun.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[35].Text.Trim(), string.Empty, TextCompare: false) != 0) ? 1 : 0))) != 0)
									{
										if ((dataRow2 != null && dataRow3 == null) ? true : false)
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Size name is not defined with given size code");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
										if ((dataRow2 == null && dataRow3 != null) ? true : false)
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Size code is not defined with give size name");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
										if ((dataRow2 != null && dataRow3 != null) ? true : false)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow2[0], dataRow3[0], TextCompare: false))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append("Size name and code in different tupples");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											num18 = Conversions.ToInteger(dataRow2[0]);
										}
										else if ((dataRow2 == null && dataRow3 == null) ? true : false)
										{
											num18 = 0;
										}
									}
									else if (dataRow3 != null)
									{
										num18 = Conversions.ToInteger(dataRow3[0]);
									}
									else
									{
										grdAllRecords.GetRow(num16).Cells[35].Text = grdAllRecords.GetRow(num16).Cells[36].Text;
									}
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" select * from tblDefCombinitions where field_name = N'" + grdAllRecords.GetRow(num16).Cells[37].Text.Trim(), "'and line_item_id = "), cmbLineItem.SelectedValue));
									DataRow dataRow4 = ReturnDataRow(empty, sqlTransaction);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" select * from tblDefCombinitions where field_code = N'" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim().PadLeft(3, '0'), "'and line_item_id = "), cmbLineItem.SelectedValue));
									DataRow dataRow5 = ReturnDataRow(empty, sqlTransaction);
									if ((((!chkEnhancedFun.Checked) ? 1u : 0u) | unchecked((uint)((chkEnhancedFun.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[37].Text.Trim(), string.Empty, TextCompare: false) != 0) ? 1 : 0))) != 0)
									{
										if ((dataRow4 != null && dataRow5 == null) ? true : false)
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Color name is not defined with give color code");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
										if ((dataRow4 == null && dataRow5 != null) ? true : false)
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Color code is not defined with given color name");
											stringBuilder.AppendLine();
											goto IL_12656;
										}
										if ((dataRow4 != null && dataRow5 != null) ? true : false)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow4[0], dataRow5[0], TextCompare: false))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append("Color name and code in different tupples");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											num19 = Conversions.ToInteger(dataRow4[0]);
										}
										else if ((dataRow4 == null && dataRow5 == null) ? true : false)
										{
											num19 = 0;
										}
									}
									else if (dataRow5 != null)
									{
										num19 = Conversions.ToInteger(dataRow5[0]);
									}
									else
									{
										grdAllRecords.GetRow(num16).Cells[37].Text = grdAllRecords.GetRow(num16).Cells[38].Text;
									}
									empty = " SELECT     tblDefProducts.Product_code, tblProductItem.Product_ID FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id AND tblDefProducts.line_item_id = tblDefSizes.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.Product_code = '" + grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "') AND (tblDefSizes.field_code = '" + grdAllRecords.GetRow(num16).Cells[36].Text + "' and tbldefcombinitions.field_code = '" + grdAllRecords.GetRow(num16).Cells[38].Text + "')";
									dataRow = ReturnDataRow(empty, sqlTransaction);
									if (dataRow != null)
									{
										num3++;
										stringBuilder.Append(num16 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim());
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append("Product code already exist");
										stringBuilder.AppendLine();
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text, string.Empty, TextCompare: false) != 0 && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[18].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[23].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[24].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[26].Text.ToUpper(), TextCompare: false) == 0)))
									{
										num3++;
										stringBuilder.Append(num16 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product code should not be equal to the alternate barcode(s).");
										stringBuilder.AppendLine();
									}
									else
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[0].Text, string.Empty, TextCompare: false) != 0)
										{
											bool flag14 = false;
											if (ValidateBarcode(grdAllRecords.GetRow(num16).Cells[0].Text.Trim(), sqlTransaction, grdAllRecords.GetRow(num16).Cells[36].Text, grdAllRecords.GetRow(num16).Cells[38].Text))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product code already exists.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[18].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[23].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[24].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[18].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[26].Text.ToUpper(), TextCompare: false) == 0))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product alternate barcode should not be equal to the other alternate barcodes.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											bool flag15 = false;
											if (ValidateBarcode(grdAllRecords.GetRow(num16).Cells[18].Text, sqlTransaction, grdAllRecords.GetRow(num16).Cells[36].Text, grdAllRecords.GetRow(num16).Cells[38].Text))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product Alternate barcode already exists.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[23].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[23].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[24].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[23].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[23].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[26].Text.ToUpper(), TextCompare: false) == 0))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product alternate barcode should not be equal to the other alternate barcodes.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											bool flag16 = false;
											if (ValidateBarcode(grdAllRecords.GetRow(num16).Cells[23].Text, sqlTransaction))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product Alternate barcode already exists.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[24].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[24].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[25].Text.ToUpper(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[24].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[26].Text.ToUpper(), TextCompare: false) == 0))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product alternate barcode should not be equal to the other alternate barcodes.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											bool flag17 = false;
											if (ValidateBarcode(grdAllRecords.GetRow(num16).Cells[24].Text, sqlTransaction))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product Alternate barcode already exists.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[25].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[25].Text.ToUpper(), grdAllRecords.GetRow(num16).Cells[26].Text.ToUpper(), TextCompare: false) == 0)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product alternate barcode should not be equal to the other alternate barcodes.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											bool flag18 = false;
											if (ValidateBarcode(grdAllRecords.GetRow(num16).Cells[25].Text, sqlTransaction))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product Alternate barcode already exists.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
										}
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[26].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											bool flag19 = false;
											if (ValidateBarcode(grdAllRecords.GetRow(num16).Cells[26].Text, sqlTransaction))
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product Alternate barcode already exists.");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
										}
										empty = "Select Product_ID,line_item_id From tblDefProducts Where Product_Code ='" + grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow["line_item_id"], cmbLineItem.SelectedValue, TextCompare: false))
										{
											num3++;
											stringBuilder.Append(num16 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Product code already exists.");
											stringBuilder.AppendLine();
										}
										else
										{
											if (dataRow != null)
											{
												if ((num18 != 0 && num19 != 0) ? true : false)
												{
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select * from tblproductitem where(Product_ID = ", dataRow[0]), " And Size_id = "), num18), " And Combinition_ID = "), num19), ")"));
													DataRow dataRow6 = ReturnDataRow(empty, sqlTransaction);
													if (dataRow6 != null)
													{
														num3++;
														stringBuilder.Append(num16 + 2);
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append("SKU already defined");
														stringBuilder.AppendLine();
														goto IL_12656;
													}
												}
												num20 = Conversions.ToInteger(dataRow[0]);
											}
											else
											{
												num20 = 0;
											}
											try
											{
												int num21 = 0;
												if (!flag4)
												{
													goto IL_c963;
												}
												empty = "Select Product_Code,item_name from tbldefproducts where item_name='" + grdAllRecords.GetRow(num16).Cells[1].Text.Replace("'", "''") + "'";
												DataTable dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
												if (dataTable == null)
												{
													goto IL_c963;
												}
												foreach (DataRow row in dataTable.Rows)
												{
													if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Product_code"].ToString().ToUpper(), grdAllRecords.GetRow(num16).Cells[0].Text.ToString().ToUpper(), TextCompare: false) != 0)
													{
														num21++;
														num3++;
														stringBuilder.Append(num16 + 2);
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append("Product name already exist");
														stringBuilder.AppendLine();
														break;
													}
												}
												if (num21 <= 0)
												{
													goto IL_c963;
												}
												goto end_IL_c732;
												IL_c963:
												num21 = 0;
												if (!flag5 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[27].Text, string.Empty, TextCompare: false) == 0)
												{
													goto IL_cbe5;
												}
												empty = "Select Product_Code,other_code from tbldefproducts where other_code='" + grdAllRecords.GetRow(num16).Cells[27].Text.Replace("'", "''") + "'";
												DataTable dataTable2 = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
												if (dataTable2 != null)
												{
													foreach (DataRow row2 in dataTable2.Rows)
													{
														if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Product_code"].ToString().ToUpper(), grdAllRecords.GetRow(num16).Cells[0].Text.ToString().ToUpper(), TextCompare: false) != 0)
														{
															num21++;
															num3++;
															stringBuilder.Append(num16 + 2);
															stringBuilder.Append("\t");
															stringBuilder.Append("\t");
															stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim());
															stringBuilder.Append("\t");
															stringBuilder.Append("\t");
															stringBuilder.Append("Vendor code already exist");
															stringBuilder.AppendLine();
															break;
														}
													}
												}
												if (num21 <= 0)
												{
													goto IL_cbe5;
												}
												end_IL_c732:;
											}
											catch (Exception ex9)
											{
												ProjectData.SetProjectError(ex9);
												Exception ex10 = ex9;
												throw ex10;
											}
										}
									}
								}
								goto IL_12656;
								IL_12656:
								num16++;
								continue;
								IL_cbe5:
								if (num20 == 0)
								{
									array[1].Value = grdAllRecords.GetRow(num16).Cells[0].Text.Trim();
									array[2].Value = grdAllRecords.GetRow(num16).Cells[0].Text.Trim();
									string[] array5 = grdAllRecords.GetRow(num16).Cells[1].Text.Split(' ');
									string text3 = string.Empty;
									if (array5.Length > 1)
									{
										string[] array6 = array5;
										foreach (string text4 in array6)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, string.Empty, TextCompare: false) != 0)
											{
												text3 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, string.Empty, TextCompare: false) != 0) ? (text3 + " " + text4.Trim()) : text4.Trim());
											}
										}
										array[3].Value = text3;
									}
									else
									{
										array[3].Value = grdAllRecords.GetRow(num16).Cells[1].Text.Trim();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[2].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select category_id From tblDefCategory Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[4].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select [defect_id] From [tblDefDefects] Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''"), "'  and line_item_id ="), dataRow[0]), ""));
												dataRow = ReturnDataRow(empty, sqlTransaction);
												if (dataRow == null)
												{
													if (chkalreadyexists.Checked)
													{
														num3++;
														stringBuilder.Append(num16 + 2);
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[3].Text.Trim() + " ) not defined");
														stringBuilder.AppendLine();
														goto IL_12656;
													}
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[4].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
													array[17].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Loader";
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												}
												else
												{
													array[17].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
												}
											}
											else
											{
												array[17].Value = DBNull.Value;
											}
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[2].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[2].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "''") + "' , N'" + grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
											array[4].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "''")), "' , N'"), grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "''")), "' ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcategory (category_id,  line_item_id, field_name, field_code,candela_client_id)  values (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "\\'")), "' , N'"), grdAllRecords.GetRow(num16).Cells[2].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												if (chkalreadyexists.Checked)
												{
													num3++;
													stringBuilder.Append(num16 + 2);
													stringBuilder.Append("\t");
													stringBuilder.Append("\t");
													stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[3].Text.Trim() + " ) not defined");
													stringBuilder.AppendLine();
													goto IL_12656;
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[4].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
												array[17].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Loader";
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[17].Value), ",  "), array[4].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											}
											else
											{
												array[17].Value = DBNull.Value;
											}
										}
									}
									else
									{
										array[4].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[4].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[5].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[4].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[4].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
											array[5].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (", array[5].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductgroups (product_group_id, line_item_id, field_name, field_code,candela_client_id) values (", array[5].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[4].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[5].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[5].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[6].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[5].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[5].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
											array[6].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefagegroups (age_group_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[5].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[6].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[6].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[7].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[6].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[6].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
											array[7].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (", array[7].Value), ", N'"), grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductgender ( product_gender_id, field_name, field_code,candela_client_id)  values (", array[7].Value), ", N'"), grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[6].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ")"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[7].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[7].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[8].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[7].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[7].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
											array[8].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (", array[8].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefpackagingcodes (packaging_code_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[8].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[7].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[8].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[8].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[9].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[8].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[8].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
											array[9].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductlifetype (product_life_type_id, field_name, field_code,candela_client_id)  values (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[8].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[9].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[9].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[10].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[9].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[9].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
											array[10].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (", array[10].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductvalueadditionby ( value_addition_by_id, field_name, field_code,candela_client_id)  values (", array[10].Value), ",  N'"), grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[9].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[10].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[10].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[11].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[10].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[10].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
											array[11].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (", array[11].Value), ", N'"), grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcalendarseasons(calendar_season_id,  field_name,field_code,candela_client_id) values (", array[11].Value), ", N'"), grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[10].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[11].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[11].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num16).Cells[11].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[12].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[12].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[12].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num16).Cells[12].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[13].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[13].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[13].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[14].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num16 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[13].Caption + " ( " + grdAllRecords.GetRow(num16).Cells[13].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_12656;
											}
											empty = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
											array[14].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (", array[14].Value), ", N'"), grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" insert into tbldefsuppliers(supplier_id, field_name,field_code,candela_client_id) values (", array[14].Value), ", N'"), grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[13].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[14].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												double num22 = 0.0;
												try
												{
													num22 = double.Parse(grdAllRecords.GetRow(num16).Cells[14].Text.Trim());
												}
												catch (Exception ex11)
												{
													ProjectData.SetProjectError(ex11);
													Exception ex12 = ex11;
													num22 = 0.0;
													ProjectData.ClearProjectError();
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tblSupplierClosingBalance (supplier_id, closing_date, closing_balance,  comments,user_id ) values ('", array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "',"), num22), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "') "), " Select Ident_current('tblSupplierClosingBalance')"));
												long num23 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblSupplierClosingBalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ) values (" + Conversions.ToString(num23), " , '"), array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "',"), num22), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "') "));
												activityLog.TableName = "tblSupplierClosingBalance";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Loader";
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("insert into tblsupplierclosingbalance (closing_id, supplier_id, closing_date, closing_balance,  comments,user_id ,candela_client_id) values (" + Conversions.ToString(num23), " , '"), array[14].Value), "','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "',"), num22), ",N'' ,'"), ModUtlVariables.gObjUserInfo.UserID), "',"), global::Utility.Utility.gintWebStoreID), ") "));
												activityLog.TableName = "tblSupplierClosingBalance";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT  closing_date From tblSupplierClosingBalance WHERE (supplier_id = '", array[14].Value), "')"));
												if (new DAL.DALReports().GetDataTable(empty, sqlTransaction).Rows.Count == 1)
												{
													empty = "select distinct max(batch_no) from tblProductionInventory  WHERE shop_id = " + Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID);
													dataRow = new DAL.DALReports().ReturnDataRow(empty, sqlTransaction);
													int num24 = 0;
													num24 = ((dataRow == null) ? 1 : ((int)Math.Round(Conversion.Val(dataRow[0].ToString()) + 1.0)));
													long num25 = new DAL.DALReports().GetMaxID("tblSupplierInvoice", "invoice_id", global::Utility.Utility.gintFirstWareHouseShopID, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblSupplierInvoice (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount)  values (" + Conversions.ToString(num25), ", 'ClosingInv','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID)), "','"), array[14].Value), "',"), num22), ",'Credit','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','DummBill','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd")), "','"), num24), "','0') "));
													string commandText3 = empty;
													long RecrodAffected = 0L;
													SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
													activityLog.TableName = "tblSupplierInvoice";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Loader";
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("insert into tblsupplierinvoice (invoice_id, invoice_no, invoice_date, shop_id,  supplier_id, invoice_amount, payment_mode , due_date, bill_no, bill_date, batch_no, adjustment_amount,candela_client_id)  values (" + Conversions.ToString(num25), ", 'ClosingInv','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "','"), Conversions.ToString(global::Utility.Utility.gintFirstWareHouseShopID)), "','"), array[14].Value), "',"), num22), ",'Credit','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "','DummBill','"), CBOCollectionDAL.GetServerDateTime().AddDays(-1.0).Date.ToString("yyyy-MM-dd HH:mm:ss")), "','"), num24), "','0',"), global::Utility.Utility.gintWebStoreID), ") "));
													activityLog.TableName = "tblSupplierInvoice";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												}
											}
										}
									}
									else
									{
										array[14].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[17].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[16].Value = Conversion.Val(grdAllRecords.GetRow(num16).Cells[17].Text.Trim());
									}
									else
									{
										array[16].Value = 0;
									}
									try
									{
										array[18].Value = Conversion.Val(grdAllRecords.GetRow(num16).Cells[19].Text.Trim());
									}
									catch (Exception ex13)
									{
										ProjectData.SetProjectError(ex13);
										Exception ex14 = ex13;
										array[18].Value = 0;
										ProjectData.ClearProjectError();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[20].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										string text5 = grdAllRecords.GetRow(num16).Cells[20].Text;
										string[] array7 = text5.Split('/');
										int day = Conversions.ToInteger(array7[0]);
										int month = Conversions.ToInteger(array7[1]);
										int year = Conversions.ToInteger(array7[2]);
										DateTime dateTime = new DateTime(year, month, day);
										array[19].Value = Strings.Format(dateTime, "yyyy-MM-dd");
									}
									else
									{
										array[19].Value = Strings.Format(CBOCollectionDAL.GetServerDateTime(), "yyyy-MM-dd");
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[21].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[20].Value = grdAllRecords.GetRow(num16).Cells[21].Text.Trim();
									}
									else
									{
										array[20].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[22].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num16).Cells[22].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[21].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[21].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num16).Cells[27].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[22].Value = grdAllRecords.GetRow(num16).Cells[27].Text.Trim();
									}
									else
									{
										array[22].Value = DBNull.Value;
									}
									if ((chkalreadyexists.Checked && ((num19 == 0) | (num18 == 0))) ? true : false)
									{
										num3++;
										stringBuilder.Append(num16 + 2);
										stringBuilder.Append("\t");
										stringBuilder.Append("\t");
										stringBuilder.Append(grdAllRecords.GetRow(num16).Cells[0].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[36].Text.Trim() + "-" + grdAllRecords.GetRow(num16).Cells[38].Text.Trim() + "   Size / Color not defined");
										stringBuilder.AppendLine();
										goto IL_12656;
									}
									num20 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, array)));
									string sQL2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO tblDefProducts (Product_id, line_item_id, Product_number, Product_code, item_name, category_id, Product_group_id, Age_groups_id, Gender, Packaging_code_id, product_life_type, Value_addition_by_ID, calendar_season_id, Acquire_type, Purchase_type, supplier_id, Technical_details, Cost_Type, Basic_designed,Creation_Date,status,Average_cost, SubCategory_ID, Sort_Order, Pur_Con_factor,number_of_pieces,Manufacture_type, other_code, EnteredBy, EnteredDate, HSCode, Sale_Tax, vat, Tax_At_Retail_Price, vat_type ) VALUES     (" + Conversions.ToString(num20), " ,"), array[0].Value), " ,'"), array[1].Value), "','"), array[2].Value), "',"), " N'"), array[3].Value.ToString().Replace("'", "''")), "',"), Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","), Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","), Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), " , "), Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), " ,"), Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","), Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ", "), Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), " ,"), Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), " ,"), Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ", "), Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), " ,"), Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","), Interaction.IIf(array[15].Value == DBNull.Value, "NULL", "N'" + array[15].Value.ToString().Replace("'", "''") + "'")), ", "), " 1, 1 ,'"), array[19].Value), "' , 1 ,"), Interaction.IIf(array[16].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[16].Value))), ","), Interaction.IIf(array[17].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[17].Value))), " , "), " 0 , "), Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ","), Interaction.IIf(array[20].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[20].Value))), ","), Interaction.IIf(array[21].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[21].Value))), ","), Interaction.IIf(array[22].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("N'", array[22].Value), "'"))), ", "), array[23].Value), ", '"), array[24].Value), "', '"), array[25].Value), "', "), array[26].Value), ", "), array[27].Value), ", "), array[28].Value), ", "), array[29].Value), ")"));
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = sQL2;
									activityLog.Source = "Product Loader";
									UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									sQL2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tbldefproducts (product_id, line_item_id, product_number, product_code, item_name, category_id, product_group_id, age_groups_id, gender, packaging_code_id, product_life_type, value_addition_by_id, calendar_season_id, acquire_type, purchase_type, supplier_id, technical_details, cost_type, basic_designed,creation_date,status,average_cost, subcategory_id, sort_order, pur_con_factor,number_of_pieces,manufacture_type, other_code, EnteredBy, EnteredDate, candela_client_id, HSCode, Sale_Tax, vat, Tax_At_Retail_Price, vat_type ) values     (" + Conversions.ToString(num20), " ,"), array[0].Value), " ,'"), array[1].Value), "','"), array[2].Value), "',"), " N'"), array[3].Value.ToString().Replace("'", "\\'")), "',"), Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","), Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","), Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), " , "), Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), " ,"), Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","), Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ", "), Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), " ,"), Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), " ,"), Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ", "), Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), " ,"), Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","), Interaction.IIf(array[15].Value == DBNull.Value, "NULL", "N'" + array[15].Value.ToString().Replace("'", "''") + "'")), ", "), " 1, 1 ,'"), array[19].Value), "' , 1 ,"), Interaction.IIf(array[16].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[16].Value))), ","), Interaction.IIf(array[17].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[17].Value))), " , "), " 0 , "), Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ","), Interaction.IIf(array[20].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[20].Value))), ","), Interaction.IIf(array[21].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[21].Value))), ","), Interaction.IIf(array[22].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("N'", array[22].Value), "'"))), ", "), array[23].Value), ", '"), array[24].Value), "', '"), array[25].Value), "', "), array[26].Value), ", "), array[27].Value), ", "), array[28].Value), ", "), array[29].Value), ")"));
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = sQL2;
									UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
								}
								if (num18 == 0)
								{
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [tblDefSizes] ([line_item_id],[field_name],[field_code]) VALUES ( ", cmbLineItem.SelectedValue), ", N'"), grdAllRecords.GetRow(num16).Cells[35].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[36].Text.Trim().Replace("'", "''").PadLeft(3, '0')), "') "), " Select Ident_Current('tblDefSizes')"));
									num18 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefSizes] (size_id, [line_item_id],[field_name],[field_code]) VALUES (" + Conversions.ToString(num18), " ,  "), cmbLineItem.SelectedValue), ", N'"), grdAllRecords.GetRow(num16).Cells[35].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[36].Text.Trim().Replace("'", "''").PadLeft(3, '0')), "') "));
									activityLog.TableName = "tblDefSizes";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = empty;
									activityLog.Source = "Product Loader";
									UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tbldefsizes (size_id, line_item_id,field_name,field_code,candela_client_id) values (" + Conversions.ToString(num18), " ,  "), cmbLineItem.SelectedValue), ", N'"), grdAllRecords.GetRow(num16).Cells[35].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[36].Text.Trim().Replace("'", "\\'").PadLeft(3, '0')), "',"), global::Utility.Utility.gintWebStoreID), ") "));
									activityLog.TableName = "tblDefSizes";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = empty;
									activityLog.Source = "Product Loader";
									UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
								}
								if (num19 == 0)
								{
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [tblDefCombinitions] ([line_item_id],[field_name],[field_code]) VALUES ( ", cmbLineItem.SelectedValue), ", N'"), grdAllRecords.GetRow(num16).Cells[37].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[38].Text.Trim().Replace("'", "''").PadLeft(3, '0')), "') "), " Select Ident_Current('[tblDefCombinitions]')"));
									num19 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" INSERT INTO [tblDefCombinitions] (combinition_ID, [line_item_id],[field_name],[field_code]) VALUES (" + Conversions.ToString(num19), " , "), cmbLineItem.SelectedValue), ", N'"), grdAllRecords.GetRow(num16).Cells[37].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num16).Cells[38].Text.Trim().Replace("'", "''").PadLeft(3, '0')), "') "));
									activityLog.TableName = "tblDefCombinitions";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = empty;
									activityLog.Source = "Product Loader";
									UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(" insert into tbldefcombinitions (combinition_id, line_item_id,field_name,field_code,candela_client_id) values (" + Conversions.ToString(num19), " , "), cmbLineItem.SelectedValue), ", N'"), grdAllRecords.GetRow(num16).Cells[37].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num16).Cells[38].Text.Trim().Replace("'", "\\'").PadLeft(3, '0')), "',"), global::Utility.Utility.gintWebStoreID), ") "));
									activityLog.TableName = "tblDefCombinitions";
									activityLog.SQLType = "INSERT";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = empty;
									UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
								}
								proDefineDefaultSizeColor(num20, sqlTransaction, Conversion.Val(grdAllRecords.GetRow(num16).Cells[16].Text.ToString().Trim()), grdAllRecords.GetRow(num16).Cells[18].Text.Trim(), num18, num19, grdAllRecords.GetRow(num16).Cells[23].Text.Trim(), grdAllRecords.GetRow(num16).Cells[24].Text.Trim(), grdAllRecords.GetRow(num16).Cells[25].Text.Trim(), grdAllRecords.GetRow(num16).Cells[26].Text.Trim(), Conversion.Val(grdAllRecords.GetRow(num16).Cells[17].Text));
								goto IL_12656;
							}
							sqlTransaction.Commit();
							ModUtlGlobalFunctions.AddSupplierListToHashTable();
							ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
							ModUtlGlobalFunctions.AddCategoryListToHashTable();
							ModUtlGlobalFunctions.AddProductGroupListToHashTable();
							ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
							ModUtlGlobalFunctions.AddProductListToHashTable();
							ModUtlGlobalFunctions.AddSKUListToHashTable();
							ModUtlGlobalFunctions.AddSizeListToHashTable();
							ModUtlGlobalFunctions.AddCombinitionListToHashTable();
							mdiProgressBar.Value = 0;
							ModUtlGlobalFunctions.ShowInformationMessage("Loader file processed successfully");
							StreamWriter streamWriter2 = new StreamWriter(ModUtlVariables.gstrReportPath + "\\..\\Product Loader Log File.txt");
							try
							{
								string fullPath2 = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Product Loader Log File.txt");
								streamWriter2.Write(stringBuilder.ToString());
								streamWriter2.Flush();
								streamWriter2.Close();
								if (num3 > 0)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num3) + " products not saved \r\n" + fullPath2 + " in Candela installation folder");
								}
							}
							catch (Exception ex15)
							{
								ProjectData.SetProjectError(ex15);
								Exception ex16 = ex15;
								streamWriter2.Close();
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			catch (Exception ex17)
			{
				ProjectData.SetProjectError(ex17);
				Exception ex18 = ex17;
				sqlTransaction.Rollback();
				throw ex18;
			}
			finally
			{
				mdiProgressBar.Value = 0;
				sqlConnection.Close();
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar();
			}
			return result2;
		}
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueProductName"));
		bool flag5 = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("UniqueOtherCode"));
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		frmDefProduct frmDefProduct2 = new frmDefProduct();
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				if (IsValidateForUpdate(global::Utility.Utility.EnumDataMode.New))
				{
					DialogResult dialogResult = DialogResult.Yes;
					if (ModUtlVariables.gblnShowSaveConfirmationMessages)
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					}
					if (dialogResult == DialogResult.Yes)
					{
						ActivityLog activityLog = new ActivityLog();
						grdAllRecords.RootTable.Groups.Clear();
						long num = 0L;
						string empty = string.Empty;
						mdiProgressBar.Minimum = 0;
						mdiProgressBar.Maximum = grdAllRecords.RecordCount + 1;
						int num2 = Conversions.ToInteger(cmbLineItem.SelectedValue);
						SqlParameter[] array = new SqlParameter[34]
						{
							SQLHelper.CreateParameter("@ProductCode", SqlDbType.VarChar, DBNull.Value),
							SQLHelper.CreateParameter("@ProductName", SqlDbType.NVarChar, DBNull.Value),
							SQLHelper.CreateParameter("@CategoryID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@SubCategoryID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@ProductGroupID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@AgeGroupID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@PackagingCodeID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@ProductLifeID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@GenderID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@ValueAdditionID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@CalendarSeasonID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@AcquireTypeID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@PurchaseTypeID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@ManufactureTypeID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@SupplierID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@TechnicalDetails", SqlDbType.NVarChar, DBNull.Value),
							SQLHelper.CreateParameter("@IsUserDefine", SqlDbType.Bit, DBNull.Value),
							SQLHelper.CreateParameter("@OtherCode", SqlDbType.NVarChar, DBNull.Value),
							SQLHelper.CreateParameter("@Pur_Con_Unit", SqlDbType.Decimal, DBNull.Value),
							SQLHelper.CreateParameter("@Pur_Con_factor", SqlDbType.Decimal, DBNull.Value),
							SQLHelper.CreateParameter("@PurchaseTax", SqlDbType.Decimal, DBNull.Value),
							SQLHelper.CreateParameter("@TaxatRetailPrice", SqlDbType.Bit, DBNull.Value),
							SQLHelper.CreateParameter("@SalesTaxCodeID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@SalesTax", SqlDbType.Decimal, DBNull.Value),
							SQLHelper.CreateParameter("@VATType", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@FloatingPrice", SqlDbType.Float, DBNull.Value),
							SQLHelper.CreateParameter("@CurrencyID", SqlDbType.Int, DBNull.Value),
							SQLHelper.CreateParameter("@AllowBelowCost", SqlDbType.Bit, DBNull.Value),
							SQLHelper.CreateParameter("@AllowPriceChange", SqlDbType.Bit, DBNull.Value),
							SQLHelper.CreateParameter("@IsWebItem", SqlDbType.Bit, DBNull.Value),
							SQLHelper.CreateParameter("@RFIDProduct", SqlDbType.Bit, DBNull.Value),
							SQLHelper.CreateParameter("@EditedDate", SqlDbType.DateTime, null),
							null,
							null
						};
						array[31].Value = CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd hh:mm:ss tt");
						array[32] = SQLHelper.CreateParameter("@HSCode", SqlDbType.NVarChar, null);
						array[33] = SQLHelper.CreateParameter("@InternalComments", SqlDbType.NVarChar, null);
						DataRow dataRow = null;
						StringBuilder stringBuilder = new StringBuilder();
						int num3 = 0;
						if (!blnWithSizeColor)
						{
							stringBuilder.AppendLine("Record Number        Product Code        Reason");
							bool flag6 = true;
							foreach (GridEXCell item in (IEnumerable)grdAllRecords.GetRow(0).Cells)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item.Value.ToString(), "", TextCompare: false) != 0)
								{
									flag6 = false;
									break;
								}
							}
							int num4 = (flag6 ? 1 : 0);
							int num5 = grdAllRecords.RecordCount - 1;
							int num6 = num4;
							while (true)
							{
								int num7 = num6;
								int num8 = num5;
								if (num7 > num8)
								{
									break;
								}
								flag = false;
								flag2 = false;
								flag3 = false;
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								mdiProgressBar.Increment(1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[0].Text.Trim(), string.Empty, TextCompare: false) == 0)
								{
									num3++;
									stringBuilder.Append(num6 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Code not Given");
									stringBuilder.AppendLine();
								}
								else
								{
									array[32].Value = grdAllRecords.GetRow(num6).Cells[31].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[20].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[20].Value = grdAllRecords.GetRow(num6).Cells[20].Text.Trim();
									}
									else
									{
										array[20].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[23].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[23].Value = grdAllRecords.GetRow(num6).Cells[23].Text.Trim();
									}
									else
									{
										array[23].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[21].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[21].Value = grdAllRecords.GetRow(num6).Cells[21].Text.Trim();
									}
									else
									{
										array[21].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[24].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[24].Value = grdAllRecords.GetRow(num6).Cells[24].Text.Trim();
									}
									else
									{
										array[24].Value = DBNull.Value;
									}
									array[33].Value = grdAllRecords.GetRow(num6).Cells[32].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[15].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[15].Value = grdAllRecords.GetRow(num6).Cells[15].Text.Trim();
									}
									else
									{
										array[15].Value = DBNull.Value;
									}
									if ((((array[20].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[20].Value = 0;
									}
									else
									{
										array[20].Value = grdAllRecords.GetRow(num6).Cells[20].Text.Trim();
									}
									if ((((array[23].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[23].Value = 0;
									}
									else
									{
										array[23].Value = grdAllRecords.GetRow(num6).Cells[23].Text.Trim();
									}
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[28].Value)))
									{
										array[28].Value = 0;
									}
									if ((((array[28].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[28].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[28].Value, 0, TextCompare: false), "0")))
									{
										array[28].Value = 0;
									}
									else
									{
										array[28].Value = 1;
									}
									if ((((array[24].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[24].Value = 0;
									}
									else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[24].Value)))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "Percentage", TextCompare: false))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "PERCENTAGE", TextCompare: false))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "percentage", TextCompare: false))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "value", TextCompare: false))
									{
										array[24].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "Value", TextCompare: false))
									{
										array[24].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "VALUE", TextCompare: false))
									{
										array[24].Value = 1;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[24].Value, 0, TextCompare: false), "0")))
									{
										array[24].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[24].Value, 1, TextCompare: false), "1")))
									{
										array[24].Value = 1;
									}
									else
									{
										array[24].Value = 0;
									}
									if (dataRow == null)
									{
										if (flag4)
										{
											empty = "SELECT item_name FROM tblDefProducts  WHERE item_name = N'" + grdAllRecords.GetRow(num6).Cells[1].Text.Replace("'", "''") + "' and Product_Code <> '" + grdAllRecords.GetRow(num6).Cells[0].Text.Replace("'", "''") + "'";
											dataRow = ReturnDataRow(empty, sqlTransaction);
											if (dataRow != null)
											{
												flag = true;
											}
										}
										if (dataRow == null && flag5 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[17].Text.Trim(), string.Empty, TextCompare: false) != 0)
										{
											empty = "SELECT other_Code FROM tblDefProducts  WHERE other_code = '" + grdAllRecords.GetRow(num6).Cells[17].Text.Replace("'", "''") + "' and Product_code <> '" + grdAllRecords.GetRow(num6).Cells[0].Text.Replace("'", "''") + "'";
											dataRow = ReturnDataRow(empty, sqlTransaction);
											if (dataRow != null)
											{
												flag2 = true;
											}
										}
									}
									if (dataRow != null)
									{
										if (flag)
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Product name already exist");
											stringBuilder.AppendLine();
											goto IL_6a30;
										}
										if (flag2)
										{
											num3++;
											stringBuilder.Append(num6 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append("Vendor Code already exist");
											stringBuilder.AppendLine();
											goto IL_6a30;
										}
									}
									array[0].Value = grdAllRecords.GetRow(num6).Cells[0].Text.Trim();
									string[] array2 = grdAllRecords.GetRow(num6).Cells[1].Text.Split(' ');
									string text = string.Empty;
									if (array2.Length > 1)
									{
										string[] array3 = array2;
										foreach (string text2 in array3)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
											{
												text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) != 0) ? (text + " " + text2.Trim()) : text2.Trim());
											}
										}
										array[1].Value = text;
									}
									else
									{
										array[1].Value = grdAllRecords.GetRow(num6).Cells[1].Text.Trim();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[2].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select category_id From tblDefCategory Where field_name = N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[2].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select [defect_id] From [tblDefDefects] Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''"), "'  and line_item_id ="), dataRow[0]), ""));
												dataRow = ReturnDataRow(empty, sqlTransaction);
												if (dataRow == null)
												{
													if (chkalreadyexists.Checked)
													{
														num3++;
														stringBuilder.Append(num6 + 2);
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[3].Text.Trim() + " ) not defined");
														stringBuilder.AppendLine();
														goto IL_6a30;
													}
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
													array[3].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Loader";
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
													activityLog.TableName = "tblDefDefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												}
												else
												{
													array[3].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
												}
											}
											else
											{
												array[3].Value = DBNull.Value;
											}
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[2].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[2].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "' , N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
											array[2].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (", array[2].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''")), "' , N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''")), "' ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcategory (category_id,  line_item_id, field_name, field_code,candela_client_id)  values (", array[2].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "\\'")), "' , N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												if (chkalreadyexists.Checked)
												{
													num3++;
													stringBuilder.Append(num6 + 2);
													stringBuilder.Append("\t");
													stringBuilder.Append("\t");
													stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[3].Text.Trim() + " ) not defined");
													stringBuilder.AppendLine();
													goto IL_6a30;
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
												array[3].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Loader";
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											}
											else
											{
												array[3].Value = DBNull.Value;
											}
										}
									}
									else
									{
										array[2].Value = DBNull.Value;
										array[3].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[4].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[4].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[4].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[4].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
											array[4].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductgroups (product_group_id, line_item_id, field_name, field_code,candela_client_id) values (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[4].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[5].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[5].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[5].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[5].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
											array[5].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (", array[5].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefagegroups (age_group_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[5].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[5].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[26].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select currency_id  From tblDefCurrency Where Currency_Name = N'" + grdAllRecords.GetRow(num6).Cells[26].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[26].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											array[26].Value = DBNull.Value;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[8].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[8].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[8].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[8].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
											array[8].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (", array[8].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductgender ( product_gender_id, field_name, field_code,candela_client_id)  values (", array[8].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ")"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[8].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[6].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[6].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[6].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[6].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
											array[6].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefpackagingcodes (packaging_code_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[6].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[7].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[7].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[7].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[7].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
											array[7].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (", array[7].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductlifetype (product_life_type_id, field_name, field_code,candela_client_id)  values (", array[7].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[7].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[9].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[9].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[9].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[9].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
											array[9].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductvalueadditionby ( value_addition_by_id, field_name, field_code,candela_client_id)  values (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[9].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[10].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[10].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[10].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[10].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
											array[10].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (", array[10].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcalendarseasons (calendar_season_id,  field_name,field_code ,candela_client_id) values (", array[10].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[10].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[18].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select discount_type_id From  cboDiscountTypes Where field_name = N'" + grdAllRecords.GetRow(num6).Cells[18].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[18].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[10].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[18].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "INSERT INTO cboDiscountTypes ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[18].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[18].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboDiscountTypes')";
											array[18].Value = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboDiscountTypes ( Discount_Type_id,field_name, field_code)  VALUES (", array[18].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[18].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[18].Text.Trim().Replace("'", "''")), "')"));
											activityLog.SQLType = "INSERT";
											activityLog.TableName = "cboDiscountTypes";
											activityLog.SQL = empty;
											activityLog.ShopID = -1;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[18].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[11].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num6).Cells[11].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[11].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[11].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[11].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "DECLARE  @cboid INT SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'CboProductAcquireType'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',@cboid, N'" + grdAllRecords.GetRow(num6).Cells[11].Text.Trim().Replace("'", "''") + "') Select @cboid";
											array[11].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',", array[11].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[11].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[11].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[12].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num6).Cells[12].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[12].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[12].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[12].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductPurchaseType'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',@cboid, N'" + grdAllRecords.GetRow(num6).Cells[12].Text.Trim().Replace("'", "''") + "') Select @cboid ";
											array[12].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',", array[12].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[12].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[12].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[14].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[14].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[14].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[14].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
											array[14].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (", array[14].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" insert into tbldefsuppliers(supplier_id, field_name,field_code,candela_client_id) values (", array[14].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[14].Value = DBNull.Value;
									}
									try
									{
										array[19].Value = Conversion.Val(grdAllRecords.GetRow(num6).Cells[19].Text.Trim());
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										array[19].Value = 0;
										ProjectData.ClearProjectError();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[13].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[13].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num6 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[13].Caption + " ( " + grdAllRecords.GetRow(num6).Cells[13].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_6a30;
											}
											empty = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductManufacturedBy'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',@cboid, N'" + grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''") + "') Select @cboid ";
											array[13].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',", array[13].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[13].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[13].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[22].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select TableID From  tbldefTaxCodes Where code= '" + grdAllRecords.GetRow(num6).Cells[22].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[22].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[22].Value = DBNull.Value;
									}
									array[16].Value = grdAllRecords.GetRow(num6).Cells[16].Text.Trim().ToString();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[17].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[17].Value = grdAllRecords.GetRow(num6).Cells[17].Text.Trim();
									}
									else
									{
										array[17].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[25].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[25].Value = grdAllRecords.GetRow(num6).Cells[25].Text.Trim();
									}
									else
									{
										array[25].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[27].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[27].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[27].Value = 0;
										}
									}
									else
									{
										array[27].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[28].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[28].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[28].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[28].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[28].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[28].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[28].Value = 0;
										}
									}
									else
									{
										array[28].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[29].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[29].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[29].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[29].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[29].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[29].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[29].Value = 0;
										}
									}
									else
									{
										array[29].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[30].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[30].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[30].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[30].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[30].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[30].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[30].Value = 0;
										}
									}
									else
									{
										array[30].Value = DBNull.Value;
									}
									if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(array[23].Value)))
									{
										array[23].Value = 0;
									}
									if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(array[20].Value)))
									{
										array[20].Value = 0;
									}
									string text3 = " Update tblDefProducts set ";
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[1].Value.ToString().Replace("'", "''"), string.Empty, TextCompare: false) != 0)
									{
										text3 = text3 + " item_name='" + array[1].Value.ToString().Replace("'", "''") + "',";
									}
									if (array[2].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " category_id=", Interaction.IIf(array[2].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[2].Value))), ","));
									}
									if (array[3].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " SubCategory_ID=", Interaction.IIf(array[3].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[3].Value))), ","));
									}
									if (array[4].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Product_group_id=", Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","));
									}
									if (array[5].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Age_groups_id=", Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","));
									}
									if (array[6].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Packaging_code_id=", Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), ","));
									}
									if (array[7].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " product_life_type=", Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), ","));
									}
									if (array[8].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Gender=", Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","));
									}
									if (array[9].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Value_addition_by_ID=", Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ","));
									}
									if (array[10].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " calendar_season_id=", Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), ","));
									}
									if (array[11].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Acquire_type=", Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), ","));
									}
									if (array[12].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Purchase_type=", Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ","));
									}
									if (array[13].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Manufacture_type=", Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), ","));
									}
									if (array[14].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " supplier_id=", Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","));
									}
									if (array[15].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Technical_details=", Interaction.IIf(array[15].Value == DBNull.Value, "NULL", "N'" + array[15].Value.ToString().Replace("'", "''"))), "',"));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[16].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[16].Value, string.Empty, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " IsUserDefine=", Interaction.IIf(Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(array[16].Value == DBNull.Value, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[16].Value, string.Empty, TextCompare: false))), 0, RuntimeHelpers.GetObjectValue(array[16].Value))), ","));
									}
									if (array[17].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Other_code=", Interaction.IIf(array[17].Value == DBNull.Value, "NULL", "'" + array[17].Value.ToString().Replace("'", "''"))), "',"));
									}
									if (array[18].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Pur_Con_Unit=", Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[19].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[19].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Pur_Con_factor=", Interaction.IIf(array[19].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[19].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[20].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[20].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Sale_Tax=", Interaction.IIf(array[20].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[20].Value))), ","));
									}
									if (array[21].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Tax_At_Retail_Price=", Interaction.IIf(array[21].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[21].Value))), ","));
									}
									if (array[22].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " SalesTaxCodeID=", Interaction.IIf(array[22].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[22].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[23].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[23].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Vat=", Interaction.IIf(array[23].Value == DBNull.Value, "0", RuntimeHelpers.GetObjectValue(array[23].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[24].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[24].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " vat_type=", Interaction.IIf(array[24].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[24].Value))), ","));
									}
									if (array[25].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " FloatingPrice=", Interaction.IIf(array[25].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[25].Value))), ","));
									}
									if (array[26].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " CurrencyID=", Interaction.IIf(array[26].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[26].Value))), ","));
									}
									if (array[27].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Allow_Below_Cost=", Interaction.IIf(array[27].Value == DBNull.Value, 0, RuntimeHelpers.GetObjectValue(array[27].Value))), ","));
									}
									if (array[28].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " Allow_Price_Change=", Interaction.IIf(array[28].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[28].Value))), ","));
									}
									if (array[29].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " iswebitem=", Interaction.IIf(array[29].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[29].Value))), ","));
									}
									if (array[30].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " RFIDProduct=", Interaction.IIf(array[30].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[30].Value))), ","));
									}
									if (array[31].Value != DBNull.Value)
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " EditedDate=", Interaction.IIf(array[31].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("'", array[31].Value), "'"))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[32].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[32].Value, string.Empty, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " HSCode=", Interaction.IIf(array[32].Value == DBNull.Value, "NULL", "'" + array[32].Value.ToString().Replace("'", "''") + "'")), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[33].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[33].Value, string.Empty, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text3 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text3 + " InternalComments=", Interaction.IIf(array[33].Value == DBNull.Value, "NULL", "N'" + array[33].Value.ToString().Replace("'", "''"))), "',"));
									}
									text3 = text3 + "EditedBy=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + " ,";
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text3, " Update tblDefProducts set ", TextCompare: false) != 0)
									{
										text3 = text3.Remove(text3.Length - 1);
										text3 = text3 + " where product_code='" + array[0].Value.ToString().Replace("'", "''") + "'";
									}
									else
									{
										text3 = string.Empty;
									}
									SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text3, null);
									string sQL = text3.ToString();
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "Update";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = sQL;
									activityLog.Source = "Product Loader";
									UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(array[23].Value)))
									{
										array[23].Value = 0;
									}
									if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(array[20].Value)))
									{
										array[20].Value = 0;
									}
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "Update";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = sQL;
									UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
								}
								goto IL_6a30;
								IL_6a30:
								num6++;
							}
							sqlTransaction.Commit();
							ModUtlGlobalFunctions.AddSupplierListToHashTable();
							ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
							ModUtlGlobalFunctions.AddCategoryListToHashTable();
							ModUtlGlobalFunctions.AddProductGroupListToHashTable();
							ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
							ModUtlGlobalFunctions.AddProductAcquireTypeListToHashTable();
							ModUtlGlobalFunctions.AddProductManufacturerListToHashTable();
							ModUtlGlobalFunctions.AddProductPurchaseTypeListToHashTable();
							ModUtlGlobalFunctions.AddProductListToHashTable();
							ModUtlGlobalFunctions.AddSKUListToHashTable();
							mdiProgressBar.Value = 0;
							ModUtlGlobalFunctions.ShowInformationMessage("Loader file processed successfully");
							StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "/../Product Loader Log File.txt");
							try
							{
								string fullPath = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Product Loader Log File.txt");
								string gstrReportPath = ModUtlVariables.gstrReportPath;
								string[] array4 = gstrReportPath.Split('\\');
								streamWriter.Write(stringBuilder.ToString());
								streamWriter.Flush();
								streamWriter.Close();
								if (num3 > 0)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num3) + " products are not updated.\r\nYou can check log file " + fullPath + " in Candela installation folder");
								}
							}
							catch (Exception ex3)
							{
								ProjectData.SetProjectError(ex3);
								Exception ex4 = ex3;
								streamWriter.Close();
								ProjectData.ClearProjectError();
							}
						}
						else
						{
							stringBuilder.AppendLine("Record Number        Product Code        Reason");
							bool flag7 = true;
							foreach (GridEXCell item2 in (IEnumerable)grdAllRecords.GetRow(0).Cells)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(item2.Value.ToString(), "", TextCompare: false) != 0)
								{
									flag7 = false;
									break;
								}
							}
							int num9 = (flag7 ? 1 : 0);
							int num10 = grdAllRecords.RecordCount - 1;
							int num11 = num9;
							while (true)
							{
								int num12 = num11;
								int num8 = num10;
								if (num12 > num8)
								{
									break;
								}
								int num13 = 0;
								int num14 = 0;
								int num15 = 0;
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								mdiProgressBar.Increment(1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[0].Text.Trim(), string.Empty, TextCompare: false) == 0)
								{
									num3++;
									stringBuilder.Append(num11 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim());
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append("Product code not given");
									stringBuilder.AppendLine();
								}
								else
								{
									array[32].Value = grdAllRecords.GetRow(num11).Cells[31].Text.Trim();
									array[20].Value = grdAllRecords.GetRow(num11).Cells[20].Text.Trim();
									array[23].Value = grdAllRecords.GetRow(num11).Cells[23].Text.Trim();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[21].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[21].Value = grdAllRecords.GetRow(num11).Cells[21].Text.Trim();
									}
									else
									{
										array[21].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[24].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[24].Value = grdAllRecords.GetRow(num11).Cells[24].Text.Trim();
									}
									else
									{
										array[24].Value = DBNull.Value;
									}
									array[33].Value = grdAllRecords.GetRow(num11).Cells[32].Text.Trim();
									array[15].Value = grdAllRecords.GetRow(num11).Cells[15].Text.Trim();
									if ((((array[20].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[20].Value = 0;
									}
									else
									{
										array[20].Value = grdAllRecords.GetRow(num11).Cells[20].Text.Trim();
									}
									if ((((array[23].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[23].Value = 0;
									}
									else
									{
										array[23].Value = grdAllRecords.GetRow(num11).Cells[23].Text.Trim();
									}
									if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[28].Value)))
									{
										array[28].Value = 0;
									}
									if ((((array[28].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[28].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[28].Value, 0, TextCompare: false), "0")))
									{
										array[28].Value = 0;
									}
									else
									{
										array[28].Value = 1;
									}
									if ((((array[24].Value == "") ? 1u : 0u) | 0u) != 0)
									{
										array[24].Value = 0;
									}
									else if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[24].Value)))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "Percentage", TextCompare: false))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "PERCENTAGE", TextCompare: false))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "percentage", TextCompare: false))
									{
										array[24].Value = 0;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "value", TextCompare: false))
									{
										array[24].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "Value", TextCompare: false))
									{
										array[24].Value = 1;
									}
									else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(array[24].Value, "VALUE", TextCompare: false))
									{
										array[24].Value = 1;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[24].Value, 0, TextCompare: false), "0")))
									{
										array[24].Value = 0;
									}
									else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[24].Value, 1, TextCompare: false), "1")))
									{
										array[24].Value = 1;
									}
									else
									{
										array[24].Value = 0;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[0].Text, string.Empty, TextCompare: false) != 0)
									{
										bool flag8 = false;
										if (!ValidateBarcode_Update(grdAllRecords.GetRow(num11).Cells[0].Text.Trim(), sqlTransaction))
										{
											num3++;
											stringBuilder.Append(num11 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "Product code does not exist.");
											stringBuilder.AppendLine();
											goto IL_d28a;
										}
									}
									try
									{
										int num16 = 0;
										if (!flag4)
										{
											goto IL_757a;
										}
										empty = "Select Product_Code,item_name from tbldefproducts where item_name='" + grdAllRecords.GetRow(num11).Cells[1].Text.Replace("'", "''") + "' and Product_code='" + grdAllRecords.GetRow(num11).Cells[0].Text.Replace("'", "''") + "'";
										DataTable dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable == null)
										{
											goto IL_757a;
										}
										foreach (DataRow row in dataTable.Rows)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Product_code"].ToString().ToUpper(), grdAllRecords.GetRow(num11).Cells[0].Text.ToString().ToUpper(), TextCompare: false) != 0)
											{
												num16++;
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim());
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append("Product name already exist");
												stringBuilder.AppendLine();
												break;
											}
										}
										if (num16 <= 0)
										{
											goto IL_757a;
										}
										goto end_IL_736d;
										IL_757a:
										num16 = 0;
										if (!flag5 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[17].Text, string.Empty, TextCompare: false) == 0)
										{
											goto IL_77d8;
										}
										empty = "Select Product_Code,other_code from tbldefproducts where other_code='" + grdAllRecords.GetRow(num11).Cells[17].Text.Replace("'", "''") + "' and product_Code='" + grdAllRecords.GetRow(num11).Cells[0].Text.Replace("'", "''") + "'";
										DataTable dataTable2 = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable2 != null)
										{
											foreach (DataRow row2 in dataTable2.Rows)
											{
												if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Product_code"].ToString().ToUpper(), grdAllRecords.GetRow(num11).Cells[0].Text.ToString().ToUpper(), TextCompare: false) != 0)
												{
													num16++;
													num3++;
													stringBuilder.Append(num11 + 2);
													stringBuilder.Append("\t");
													stringBuilder.Append("\t");
													stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim());
													stringBuilder.Append("\t");
													stringBuilder.Append("\t");
													stringBuilder.Append("Vendor code already exist");
													stringBuilder.AppendLine();
													break;
												}
											}
										}
										if (num16 <= 0)
										{
											goto IL_77d8;
										}
										end_IL_736d:;
									}
									catch (Exception ex5)
									{
										ProjectData.SetProjectError(ex5);
										Exception ex6 = ex5;
										throw ex6;
									}
								}
								goto IL_d28a;
								IL_d28a:
								num11++;
								continue;
								IL_77d8:
								if (num15 == 0)
								{
									array[0].Value = grdAllRecords.GetRow(num11).Cells[0].Text.Trim();
									string[] array5 = grdAllRecords.GetRow(num11).Cells[1].Text.Split(' ');
									string text4 = string.Empty;
									if (array5.Length > 1)
									{
										string[] array6 = array5;
										foreach (string text5 in array6)
										{
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text5, string.Empty, TextCompare: false) != 0)
											{
												text4 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text4, string.Empty, TextCompare: false) != 0) ? (text4 + " " + text5.Trim()) : text5.Trim());
											}
										}
										array[1].Value = text4;
									}
									else
									{
										array[1].Value = grdAllRecords.GetRow(num11).Cells[1].Text.Trim();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[2].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select category_id From tblDefCategory Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[2].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("Select [defect_id] From [tblDefDefects] Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''"), "'  and line_item_id ="), dataRow[0]), ""));
												dataRow = ReturnDataRow(empty, sqlTransaction);
												if (dataRow == null)
												{
													if (chkalreadyexists.Checked)
													{
														num3++;
														stringBuilder.Append(num11 + 2);
														stringBuilder.Append("\t");
														stringBuilder.Append("\t");
														stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[3].Text.Trim() + " ) not defined");
														stringBuilder.AppendLine();
														goto IL_d28a;
													}
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[2].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
													array[3].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Loader";
													UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
												}
												else
												{
													array[3].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
												}
											}
											else
											{
												array[3].Value = DBNull.Value;
											}
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[2].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[2].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "''") + "' , N'" + grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
											array[2].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (", array[2].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "''")), "' , N'"), grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "''")), "' ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcategory (category_id,  line_item_id, field_name, field_code,candela_client_id)  values (", array[2].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "\\'")), "' , N'"), grdAllRecords.GetRow(num11).Cells[2].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), " ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[3].Text.Trim(), string.Empty, TextCompare: false) != 0)
											{
												if (chkalreadyexists.Checked)
												{
													num3++;
													stringBuilder.Append(num11 + 2);
													stringBuilder.Append("\t");
													stringBuilder.Append("\t");
													stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[3].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[3].Text.Trim() + " ) not defined");
													stringBuilder.AppendLine();
													goto IL_d28a;
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[2].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
												array[3].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Loader";
												UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefdefects (defect_id , line_item_id, field_name, field_code, sort_order,candela_client_id) values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[3].Text.Trim().Replace("'", "\\'")), "', 0,"), global::Utility.Utility.gintWebStoreID), ")"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
											}
											else
											{
												array[3].Value = DBNull.Value;
											}
										}
									}
									else
									{
										array[2].Value = DBNull.Value;
										array[3].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[4].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select product_group_id  From tblDefProductGroups Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[4].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[4].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[4].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
											array[4].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductgroups (product_group_id, line_item_id, field_name, field_code,candela_client_id) values (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[4].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[4].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[5].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select age_group_id  From tblDefAgeGroups Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[5].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[5].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[5].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
											array[5].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (", array[5].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefagegroups (age_group_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[5].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[5].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[5].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[8].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Product_Gender_ID  From cboProductGender Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[8].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[8].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[8].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
											array[8].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (", array[8].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductgender ( product_gender_id, field_name, field_code,candela_client_id)  values (", array[8].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[8].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ")"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[8].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[26].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select currency_id  From tblDefCurrency Where Currency_Name = N'" + grdAllRecords.GetRow(num11).Cells[26].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[26].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											array[26].Value = DBNull.Value;
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[6].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select packaging_code_id From tblDefPackagingCodes Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "''") + "'  and line_item_id =" + Conversions.ToString(num2) + "";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[6].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[6].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[6].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
											array[6].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefpackagingcodes (packaging_code_id, line_item_id, field_name, field_code,candela_client_id)  values (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[6].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[6].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[7].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     Product_Life_Type_ID  From cboProductLifeType Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[7].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[7].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[7].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
											array[7].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (", array[7].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into cboproductlifetype (product_life_type_id, field_name, field_code,candela_client_id)  values (", array[7].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[7].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[7].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[9].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select Value_Addition_By_ID From tblDefProductValueAdditionBy Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[9].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[9].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[9].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
											array[9].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefproductvalueadditionby ( value_addition_by_id, field_name, field_code,candela_client_id)  values (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[9].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[9].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[10].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select calendar_season_id From  tblDefCalendarSeasons Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[10].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[10].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[10].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
											array[10].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (", array[10].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into tbldefcalendarseasons(calendar_season_id,  field_name,field_code,candela_client_id) values (", array[10].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[10].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[10].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[11].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductAcquireType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num11).Cells[11].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[11].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[11].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[11].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "DECLARE  @cboid INT SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'CboProductAcquireType'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',@cboid, N'" + grdAllRecords.GetRow(num11).Cells[11].Text.Trim().Replace("'", "''") + "') Select @cboid";
											array[11].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('CboProductAcquireType',", array[11].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[11].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[11].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[12].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductPurchaseType' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num11).Cells[12].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[12].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[12].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[12].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductPurchaseType'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',@cboid, N'" + grdAllRecords.GetRow(num11).Cells[12].Text.Trim().Replace("'", "''") + "') Select @cboid ";
											array[12].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductPurchaseType',", array[12].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[12].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[12].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[18].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select discount_type_id From  cboDiscountTypes Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[18].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[18].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text + "   " + grdAllRecords.RootTable.Columns[10].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[18].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = "INSERT INTO cboDiscountTypes ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num11).Cells[18].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[18].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboDiscountTypes')";
											array[18].Value = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null)));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboDiscountTypes ( Discount_Type_id,field_name, field_code)  VALUES (", array[18].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[18].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[18].Text.Trim().Replace("'", "''")), "')"));
											activityLog.SQLType = "INSERT";
											activityLog.TableName = "cboDiscountTypes";
											activityLog.SQL = empty;
											activityLog.ShopID = -1;
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[18].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[14].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "SELECT     supplier_id   FROM         tblDefSuppliers Where field_name =N'" + grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[14].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											if (chkalreadyexists.Checked)
											{
												num3++;
												stringBuilder.Append(num11 + 2);
												stringBuilder.Append("\t");
												stringBuilder.Append("\t");
												stringBuilder.Append(grdAllRecords.GetRow(num11).Cells[0].Text.Trim() + "   " + grdAllRecords.RootTable.Columns[14].Caption + " ( " + grdAllRecords.GetRow(num11).Cells[14].Text.Trim() + " ) not defined");
												stringBuilder.AppendLine();
												goto IL_d28a;
											}
											empty = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
											array[14].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (", array[14].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" insert into tbldefsuppliers(supplier_id, field_name,field_code,candela_client_id) values (", array[14].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "\\'")), "', N'"), grdAllRecords.GetRow(num11).Cells[14].Text.Trim().Replace("'", "\\'")), "',"), global::Utility.Utility.gintWebStoreID), ") "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[14].Value = DBNull.Value;
									}
									try
									{
										array[19].Value = Conversion.Val(grdAllRecords.GetRow(num11).Cells[19].Text.Trim());
									}
									catch (Exception ex7)
									{
										ProjectData.SetProjectError(ex7);
										Exception ex8 = ex7;
										array[19].Value = 0;
										ProjectData.ClearProjectError();
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[13].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select cboID From  cboTableCollection Where cboTableName = 'cboProductManufacturedBy' AND " + global::Utility.Utility.gstrInputLanguage + " = N'" + grdAllRecords.GetRow(num11).Cells[13].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[13].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
										else
										{
											empty = "DECLARE  @cboid INT  SELECT  @cboid = ISNULL(Max(cboID),0)+1  FROM cboTableCollection WHERE CboTableName = 'cboProductManufacturedBy'";
											empty = empty + " INSERT INTO cboTableCollection (CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',@cboid, N'" + grdAllRecords.GetRow(num11).Cells[13].Text.Trim().Replace("'", "''") + "') Select @cboid ";
											array[13].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" INSERT INTO [cboTableCollection](CboTableName,CboID,ENGL_US) VALUES ('cboProductManufacturedBy',", array[13].Value), ", N'"), grdAllRecords.GetRow(num11).Cells[13].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboTableCollection";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Loader";
											UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
										}
									}
									else
									{
										array[13].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[22].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "Select TableID From  tbldefTaxCodes Where Code = '" + grdAllRecords.GetRow(num11).Cells[22].Text.Trim().Replace("'", "''") + "'";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow != null)
										{
											array[22].Value = RuntimeHelpers.GetObjectValue(dataRow[0]);
										}
									}
									else
									{
										array[22].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[17].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[17].Value = grdAllRecords.GetRow(num11).Cells[17].Text.Trim();
									}
									else
									{
										array[17].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[25].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[25].Value = grdAllRecords.GetRow(num11).Cells[25].Text.Trim();
									}
									else
									{
										array[25].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[27].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[27].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[27].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[27].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[27].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[27].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[27].Value = 0;
										}
									}
									else
									{
										array[27].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[28].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[28].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[28].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[28].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[28].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[28].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[28].Value = 0;
										}
									}
									else
									{
										array[28].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[29].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[29].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[29].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[29].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[29].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[29].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[29].Value = 0;
										}
									}
									else
									{
										array[29].Value = DBNull.Value;
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[30].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[30].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[30].Text.Trim().ToUpper(), "1", TextCompare: false) == 0))
										{
											array[30].Value = RuntimeHelpers.GetObjectValue(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[30].Text.Trim().ToUpper(), "TRUE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[30].Text.Trim().ToUpper(), "1", TextCompare: false) == 0), 1, 0));
										}
										else
										{
											array[30].Value = 0;
										}
									}
									else
									{
										array[30].Value = DBNull.Value;
									}
									array[16].Value = grdAllRecords.GetRow(num11).Cells[16].Text.Trim().ToString();
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num11).Cells[17].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										array[17].Value = grdAllRecords.GetRow(num11).Cells[17].Text.Trim();
									}
									else
									{
										array[17].Value = DBNull.Value;
									}
									if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(array[23].Value)))
									{
										array[23].Value = 0;
									}
									if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(array[20].Value)))
									{
										array[20].Value = 0;
									}
									string text6 = " Update tblDefProducts set ";
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(array[1].Value.ToString().Replace("'", "''"), string.Empty, TextCompare: false) != 0)
									{
										text6 = text6 + " item_name='" + array[1].Value.ToString().Replace("'", "''") + "',";
									}
									if (array[2].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " category_id=", Interaction.IIf(array[2].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[2].Value))), ","));
									}
									if (array[3].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " SubCategory_ID=", Interaction.IIf(array[3].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[3].Value))), ","));
									}
									if (array[4].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Product_group_id=", Interaction.IIf(array[4].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[4].Value))), ","));
									}
									if (array[5].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Age_groups_id=", Interaction.IIf(array[5].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[5].Value))), ","));
									}
									if (array[6].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Packaging_code_id=", Interaction.IIf(array[6].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[6].Value))), ","));
									}
									if (array[7].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " product_life_type=", Interaction.IIf(array[7].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[7].Value))), ","));
									}
									if (array[8].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Gender=", Interaction.IIf(array[8].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[8].Value))), ","));
									}
									if (array[9].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Value_addition_by_ID=", Interaction.IIf(array[9].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[9].Value))), ","));
									}
									if (array[10].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " calendar_season_id=", Interaction.IIf(array[10].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[10].Value))), ","));
									}
									if (array[11].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Acquire_type=", Interaction.IIf(array[11].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[11].Value))), ","));
									}
									if (array[12].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Purchase_type=", Interaction.IIf(array[12].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[12].Value))), ","));
									}
									if (array[13].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Manufacture_type=", Interaction.IIf(array[13].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[13].Value))), ","));
									}
									if (array[14].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " supplier_id=", Interaction.IIf(array[14].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[14].Value))), ","));
									}
									if (array[15].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Technical_details=", Interaction.IIf(array[15].Value == DBNull.Value, "NULL", "N'" + array[15].Value.ToString().Replace("'", "''"))), "',"));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[16].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[16].Value, string.Empty, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " IsUserDefine=", Interaction.IIf(Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(array[16].Value == DBNull.Value, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[16].Value, string.Empty, TextCompare: false))), 0, RuntimeHelpers.GetObjectValue(array[16].Value))), ","));
									}
									if (array[17].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Other_code=", Interaction.IIf(array[17].Value == DBNull.Value, "NULL", "'" + array[17].Value.ToString().Replace("'", "''"))), "',"));
									}
									if (array[18].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Pur_Con_Unit=", Interaction.IIf(array[18].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[18].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[19].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[19].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Pur_Con_factor=", Interaction.IIf(array[19].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[19].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[20].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[20].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Sale_Tax=", Interaction.IIf(array[20].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[20].Value))), ","));
									}
									if (array[21].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Tax_At_Retail_Price=", Interaction.IIf(array[21].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[21].Value))), ","));
									}
									if (array[22].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " SalesTaxCodeID=", Interaction.IIf(array[22].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[22].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[23].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[23].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Vat=", Interaction.IIf(array[23].Value == DBNull.Value, "0", RuntimeHelpers.GetObjectValue(array[23].Value))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[24].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[24].Value, 0, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " vat_type=", Interaction.IIf(array[24].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[24].Value))), ","));
									}
									if (array[25].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " FloatingPrice=", Interaction.IIf(array[25].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[25].Value))), ","));
									}
									if (array[26].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " CurrencyID=", Interaction.IIf(array[26].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[26].Value))), ","));
									}
									if (array[27].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Allow_Below_Cost=", Interaction.IIf(array[27].Value == DBNull.Value, 0, RuntimeHelpers.GetObjectValue(array[27].Value))), ","));
									}
									if (array[28].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " Allow_Price_Change=", Interaction.IIf(array[28].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[28].Value))), ","));
									}
									if (array[29].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " iswebitem=", Interaction.IIf(array[29].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[29].Value))), ","));
									}
									if (array[30].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " RFIDProduct=", Interaction.IIf(array[30].Value == DBNull.Value, "NULL", RuntimeHelpers.GetObjectValue(array[30].Value))), ","));
									}
									if (array[31].Value != DBNull.Value)
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " EditedDate=", Interaction.IIf(array[31].Value == DBNull.Value, "NULL", Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("'", array[31].Value), "'"))), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[32].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[32].Value, string.Empty, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " HSCode=", Interaction.IIf(array[32].Value == DBNull.Value, "NULL", "'" + array[32].Value.ToString().Replace("'", "''") + "'")), ","));
									}
									if (Conversions.ToBoolean((!Conversions.ToBoolean(array[33].Value != DBNull.Value) || !Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(array[33].Value, string.Empty, TextCompare: false)))) ? ((object)false) : ((object)true)))
									{
										text6 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text6 + " InternalComments=", Interaction.IIf(array[33].Value == DBNull.Value, "NULL", "N'" + array[33].Value.ToString().Replace("'", "''"))), "',"));
									}
									text6 = text6 + "EditedBy=" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + " ,";
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text6, " Update tblDefProducts set ", TextCompare: false) != 0)
									{
										text6 = text6.Remove(text6.Length - 1);
										text6 = text6 + " where product_code='" + array[0].Value.ToString().Replace("'", "''") + "'";
									}
									else
									{
										text6 = string.Empty;
									}
									num15 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, text6, null)));
									object obj = text6.ToString();
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "Update";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = Conversions.ToString(obj);
									activityLog.Source = "Product Loader";
									UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									activityLog.TableName = "tblDefProducts";
									activityLog.SQLType = "Update";
									activityLog.ShopID = 0;
									activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
									activityLog.SQL = Conversions.ToString(obj);
									UtilityDAL.BuildSQLLogForWebstore(activityLog, sqlTransaction);
								}
								goto IL_d28a;
							}
							sqlTransaction.Commit();
							ModUtlGlobalFunctions.AddSupplierListToHashTable();
							ModUtlGlobalFunctions.AddCalendarSeasonListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable5ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable4ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable3ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable2ListToHashTable();
							ModUtlGlobalFunctions.AddProductVariable1ListToHashTable();
							ModUtlGlobalFunctions.AddCategoryListToHashTable();
							ModUtlGlobalFunctions.AddProductGroupListToHashTable();
							ModUtlGlobalFunctions.AddSubCategoryListToHashTable();
							ModUtlGlobalFunctions.AddProductListToHashTable();
							ModUtlGlobalFunctions.AddSKUListToHashTable();
							ModUtlGlobalFunctions.AddSizeListToHashTable();
							ModUtlGlobalFunctions.AddCombinitionListToHashTable();
							mdiProgressBar.Value = 0;
							ModUtlGlobalFunctions.ShowInformationMessage("Loader file processed successfully");
							StreamWriter streamWriter2 = new StreamWriter(ModUtlVariables.gstrReportPath + "\\..\\Product Loader Log File.txt");
							try
							{
								string fullPath2 = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Product Loader Log File.txt");
								streamWriter2.Write(stringBuilder.ToString());
								streamWriter2.Flush();
								streamWriter2.Close();
								if (num3 > 0)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num3) + " products not saved \r\n" + fullPath2 + " in Candela installation folder");
								}
							}
							catch (Exception ex9)
							{
								ProjectData.SetProjectError(ex9);
								Exception ex10 = ex9;
								streamWriter2.Close();
								ProjectData.ClearProjectError();
							}
						}
					}
				}
			}
			catch (Exception ex11)
			{
				ProjectData.SetProjectError(ex11);
				Exception ex12 = ex11;
				sqlTransaction.Rollback();
				throw ex12;
			}
			finally
			{
				mdiProgressBar.Value = 0;
				sqlConnection.Close();
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar();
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

	public void proReadExcelFile()
	{
		checked
		{
			OleDbConnection oleDbConnection = default(OleDbConnection);
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				long num = 0L;
				num = 0L;
				Cursor = Cursors.WaitCursor;
				if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
				{
					OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1);
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
				{
					return;
				}
				empty2 = OpenFileDialog1.FileName;
				empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				if (chkEnhancedFun.Checked)
				{
					ModUtlGlobalFunctions.EndProgressBar();
					if (dataTable.Columns.Count < 3)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 3 mandatory columns:\r\n\r\n - Product Code \r\n - Product Name\r\n - Price");
						return;
					}
					if ((blnWithSizeColor && dataTable.Columns.Count < 5) ? true : false)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 5 mandatory columns:\r\n\r\n - Product Code \r\n - Product Name\r\n - Price - Size Code\r\n - Color Code");
						return;
					}
					ProductLoaderMapper productLoaderMapper = new ProductLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(productLoaderMapper, productLoaderMapper.Name);
					productLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					productLoaderMapper.dtProductFromFile = dataTable;
					productLoaderMapper.WithSizeAndColorLineitem = blnWithSizeColor;
					productLoaderMapper.ShowDialog();
					if (productLoaderMapper.dtProductToGrid == null)
					{
						return;
					}
					DataTable dtProductToGrid = productLoaderMapper.dtProductToGrid;
					List<int> mappedColumns = productLoaderMapper.MappedColumns;
					grdAllRecords.DataSource = dtProductToGrid;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
					int num2 = grdAllRecords.RootTable.Columns.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num3].Visible = false;
						num3++;
					}
					int num6 = mappedColumns.Count - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 <= num5)
						{
							grdAllRecords.RootTable.Columns[mappedColumns[num7]].Visible = true;
							num7++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				grdAllRecords.ClearStructure();
				ModUtlGlobalFunctions.EndProgressBar();
				throw ex2;
			}
			finally
			{
				Cursor = Cursors.Default;
				oleDbConnection.Close();
			}
		}
	}

	public bool funIsSpecialcharacter(string strProduct)
	{
		int num = Strings.Len(strProduct);
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string left = Strings.Mid(strProduct, num2, 1);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "!", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "@", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "#", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "$", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "+", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "-", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "%", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "^", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "&", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "*", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "(", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ":", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ";", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "<", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ",", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ">", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "?", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "/", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "`", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "{", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "}", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ")", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "_", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "=", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "|", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "[", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "~", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "]", TextCompare: false) == 0))
			{
				return true;
			}
			num2 = checked(num2 + 1);
		}
		bool result = default(bool);
		return result;
	}

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection connection = trans.Connection;
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = connection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void frmProductLoader_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefCombinitions_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefCombinitions_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefCombinitions_Activated(object sender, EventArgs e)
	{
	}

	private void frmDefCombinitions_KeyDown(object sender, KeyEventArgs e)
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
			else
			{
				if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
				{
					return;
				}
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Product Loader");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
					}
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		mode = global::Utility.Utility.EnumDataMode.New;
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|CSV Files|*.csv|Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else if (OpenFileDialog1.FileName.Contains(".csv"))
				{
					LoadIntoGridFromCSV();
				}
				else
				{
					proReadExcelFile();
				}
				btnUpdateProduct.Enabled = false;
				btnSaveProducts.Enabled = true;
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

	private void btnFileLoadUpdate_Click(object sender, EventArgs e)
	{
		mode = global::Utility.Utility.EnumDataMode.Edit;
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|CSV Files|*.csv|Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileDataUpdate();
				}
				else if (OpenFileDialog1.FileName.Contains(".csv"))
				{
					LoadIntoGridFromCSVUpdate();
				}
				else
				{
					proReadExcelFileUpdate();
				}
				btnSaveProducts.Enabled = false;
				btnUpdateProduct.Enabled = true;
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

	public void proReadExcelFileUpdate()
	{
		checked
		{
			OleDbConnection oleDbConnection = default(OleDbConnection);
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				long num = 0L;
				num = 0L;
				Cursor = Cursors.WaitCursor;
				if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
				{
					OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1);
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0))
				{
					return;
				}
				empty2 = OpenFileDialog1.FileName;
				empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				if (chkEnhancedFun.Checked)
				{
					ModUtlGlobalFunctions.EndProgressBar();
					if (dataTable.Columns.Count < 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain this 1 mandatory columns:\r\n\r\n - Product Code ");
						return;
					}
					ProductLoaderMapper productLoaderMapper = new ProductLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(productLoaderMapper, productLoaderMapper.Name);
					productLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					productLoaderMapper.IsUpdateMode = true;
					productLoaderMapper.dtProductFromFile = dataTable;
					productLoaderMapper.WithSizeAndColorLineitem = blnWithSizeColor;
					productLoaderMapper.ShowDialog();
					if (productLoaderMapper.dtProductToGrid == null)
					{
						return;
					}
					DataTable dtProductToGrid = productLoaderMapper.dtProductToGrid;
					List<int> mappedColumns = productLoaderMapper.MappedColumns;
					grdAllRecords.DataSource = dtProductToGrid;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettingsUpdate();
					int num2 = grdAllRecords.RootTable.Columns.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num3].Visible = false;
						num3++;
					}
					int num6 = mappedColumns.Count - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						int num5 = num6;
						if (num8 <= num5)
						{
							grdAllRecords.RootTable.Columns[mappedColumns[num7]].Visible = true;
							num7++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettingsUpdate();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				grdAllRecords.ClearStructure();
				ModUtlGlobalFunctions.EndProgressBar();
				throw ex2;
			}
			finally
			{
				Cursor = Cursors.Default;
				oleDbConnection.Close();
			}
		}
	}

	private void LoadIntoGridFromCSVUpdate()
	{
		checked
		{
			try
			{
				mode = global::Utility.Utility.EnumDataMode.Edit;
				DataTable dataTable = new DataTable();
				ReadCSV(OpenFileDialog1.FileName, ref dataTable);
				if (chkEnhancedFun.Checked)
				{
					if (mode != global::Utility.Utility.EnumDataMode.Edit)
					{
						return;
					}
					ModUtlGlobalFunctions.EndProgressBar();
					if (dataTable.Columns.Count < 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain this 1 mandatory columns:\r\n\r\n - Product Code ");
						return;
					}
					ProductLoaderMapper productLoaderMapper = new ProductLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(productLoaderMapper, productLoaderMapper.Name);
					productLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					productLoaderMapper.IsUpdateMode = true;
					productLoaderMapper.dtProductFromFile = dataTable;
					productLoaderMapper.WithSizeAndColorLineitem = blnWithSizeColor;
					productLoaderMapper.ShowDialog();
					if (productLoaderMapper.dtProductToGrid == null)
					{
						return;
					}
					DataTable dtProductToGrid = productLoaderMapper.dtProductToGrid;
					List<int> mappedColumns = productLoaderMapper.MappedColumns;
					grdAllRecords.DataSource = dtProductToGrid;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettingsUpdate();
					int num = grdAllRecords.RootTable.Columns.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num2].Visible = false;
						num2++;
					}
					int num5 = mappedColumns.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							grdAllRecords.RootTable.Columns[mappedColumns[num6]].Visible = true;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettingsUpdate();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				grdAllRecords.ClearStructure();
				ModUtlGlobalFunctions.EndProgressBar();
				throw ex2;
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void proDefineDefaultSizeColor(int id, SqlTransaction trans, double Price, string BarCode, string BarCode2, string BarCode3, string BarCode4, string BarCode5)
	{
		try
		{
			long num = id;
			string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT combinition_id, readonly, field_name, line_item_id From tblDefCombinitions WHERE (field_code = '999') AND (readonly = 'READONLY') AND (line_item_id = ", cmbLineItem.SelectedValue), ")"));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			long num2 = default(long);
			if (dataTable.Rows.Count != 0)
			{
				num2 = Conversions.ToLong(dataTable.Rows[0][0]);
			}
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT size_id, readonly, field_name From tblDefSizes WHERE (field_code = '999') AND (readonly = 'READONLY') AND (line_item_id = ", cmbLineItem.SelectedValue), ")"));
			dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			long num3 = default(long);
			if (dataTable.Rows.Count != 0)
			{
				num3 = Conversions.ToLong(dataTable.Rows[0][0]);
			}
			strSql = "SELECT isnull(Average_cost,0) as CostPrice  FROM tblDefProducts Where Product_id = " + Conversions.ToString(num) + "";
			dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
			double num4 = default(double);
			if (dataTable.Rows.Count != 0)
			{
				num4 = Conversion.Val(dataTable.Rows[0][0].ToString());
			}
			strSql = "INSERT INTO tblProductItem (product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4 , CustomerSKUCode5 ) VALUES (" + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "') select ident_current('tblProductItem')";
			long num5 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
			strSql = "INSERT INTO tblProductItem (Product_Item_ID, product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5 )  VALUES (" + Conversions.ToString(num5) + ",  " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "')";
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblProductItem";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = strSql;
			activityLog.Source = "Product Loader";
			UtilityDAL.BuildSQLLog(activityLog, trans);
			strSql = "insert into tblproductitem (product_item_id, product_id, size_id, combinition_id,avg_cost_price, customerskucode, customerskucode2, customerskucode3, customerskucode4,customerskucode5,candela_client_id )  values (" + Conversions.ToString(num5) + ",  " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + ", " + Conversions.ToString(num2) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
			activityLog = new ActivityLog();
			activityLog.TableName = "tblProductItem";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = strSql;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
			int num6 = funDefineDefaultPrice(checked((int)num5), Price, trans);
			strSql = " if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductCombinitions'))  begin  ALTER TABLE tblConflictPrevention    DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductCombinitions  End  if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductSizes'))   begin  ALTER TABLE tblConflictPrevention   DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductSizes  End ";
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			strSql = "INSERT INTO [tblConflictPrevention]  ([product_size_id],[Product_combinition_id] ,[product_price_id] ,[product_item_id])  VALUES (" + Conversions.ToString(num3) + "," + Conversions.ToString(num2) + "," + Conversions.ToString(num6) + "," + Conversions.ToString(num5) + ") ";
			string commandText2 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				strSql = "INSERT INTO tblDefProductInvLevelNBlock(shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num5) + ") select ident_current('tblDefProductInvLevelNBlock')";
				long num7 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
				strSql = "INSERT INTO tblDefProductInvLevelNBlock(product_inventory_id, shop_id, min_level, opt_level, max_level, Product_Item_ID)   VALUES(" + Conversions.ToString(num7) + ", " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num5) + ") ";
				activityLog.TableName = "tblDefProductInvLevelNBlock";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				UtilityDAL.BuildSQLLog(activityLog, trans);
				strSql = "insert into tbldefproductinvlevelnblock(product_inventory_id, shop_id, min_level, opt_level, max_level, product_Item_id,candela_client_id)   values(" + Conversions.ToString(num7) + ", " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ",  0,  0,  0, " + Conversions.ToString(num5) + "," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
				activityLog.TableName = "tblDefProductInvLevelNBlock";
				activityLog.SQLType = "INSERT";
				activityLog.ShopID = 0;
				activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				activityLog.SQL = strSql;
				UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void proDefineDefaultSizeColor(int id, SqlTransaction trans, double Price, string BarCode, int SizeID, int ColorID, string BarCode2, string BarCode3, string BarCode4, string BarCode5, double CostPrice)
	{
		try
		{
			long num = SizeID;
			long num2 = id;
			long num3 = ColorID;
			double num4 = default(double);
			string strSql;
			if (CostPrice == 0.0)
			{
				strSql = "SELECT isnull(Average_cost,0) as CostPrice  FROM tblDefProducts Where Product_id = " + Conversions.ToString(num2) + "";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql, trans);
				if (dataTable.Rows.Count != 0)
				{
					num4 = Conversion.Val(dataTable.Rows[0][0].ToString());
				}
			}
			else
			{
				num4 = CostPrice;
			}
			DataRow dataRow = ReturnDataRow("Select line_item_id from tbldefsizes where size_id=" + Conversions.ToString(num) + "", trans);
			DataRow dataRow2 = ReturnDataRow("select line_item_id from tbldefcombinitions where combinition_id=" + Conversions.ToString(num3) + "", trans);
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow[0], cmbLineItem.SelectedValue, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(dataRow2[0], cmbLineItem.SelectedValue, TextCompare: false))))
			{
				throw new Exception("Please refresh the screen and try again later.");
			}
			strSql = "INSERT INTO tblProductItem (product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5) VALUES (" + Conversions.ToString(num2) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + "," + Conversions.ToString(num4) + ", '" + BarCode + "'  , '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "') select ident_current('tblProductItem')";
			long num5 = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, strSql, null)));
			strSql = "INSERT INTO tblProductItem (Product_Item_ID, product_id, size_id, Combinition_ID,Avg_Cost_Price, CustomerSKUCode, CustomerSKUCode2, CustomerSKUCode3, CustomerSKUCode4,CustomerSKUCode5)  VALUES (" + Conversions.ToString(num5) + ",  " + Conversions.ToString(num2) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "') ";
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblProductItem";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = strSql;
			activityLog.Source = "Product Loader";
			UtilityDAL.BuildSQLLog(activityLog, trans);
			strSql = "insert into tblproductitem (product_item_id, product_id, size_id, combinition_id,avg_cost_price, customerskucode, customerskucode2, customerskucode3, customerskucode4,customerskucode5,candela_client_id)  values (" + Conversions.ToString(num5) + ",  " + Conversions.ToString(num2) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num3) + "," + Conversions.ToString(num4) + ", '" + BarCode + "', '" + BarCode2 + "', '" + BarCode3 + "', '" + BarCode4 + "', '" + BarCode5 + "'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ") ";
			activityLog = new ActivityLog();
			activityLog.TableName = "tblProductItem";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = strSql;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
			int num6 = funDefineDefaultPrice(checked((int)num5), Price, trans);
			strSql = " if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductCombinitions'))  begin  ALTER TABLE tblConflictPrevention    DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductCombinitions  End  if exists (select * from sysconstraints where constid= object_id('FK_tblConflictPrevention_tblDefProductSizes'))   begin  ALTER TABLE tblConflictPrevention   DROP CONSTRAINT  FK_tblConflictPrevention_tblDefProductSizes  End ";
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText, null, ref RecrodAffected);
			strSql = "INSERT INTO [tblConflictPrevention]  ([product_size_id],[product_combinition_id] ,[product_price_id] ,[product_item_id])  VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(num3) + "," + Conversions.ToString(num6) + "," + Conversions.ToString(num5) + ") ";
			string commandText2 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(trans, CommandType.Text, commandText2, null, ref RecrodAffected);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private int funDefineDefaultPrice(int itemID, double dblPrice, SqlTransaction trans)
	{
		try
		{
			string commandText = "Insert into tblDefProductPrice (Product_item_ID, Product_Price, Start_Date, readonly,SyncDate) VALUES (" + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy/MM/dd") + "','READONLY',getdate()) Select Ident_Current('tblDefProductPrice')";
			long num = Convert.ToInt64(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(trans, CommandType.Text, commandText, null)));
			commandText = "Insert into tblDefProductPrice (product_price_id, Product_item_ID, Product_Price, Start_Date, readonly,SyncDate) VALUES (" + Conversions.ToString(num) + "," + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy/MM/dd") + "','READONLY',getdate())";
			ActivityLog activityLog = new ActivityLog();
			activityLog.TableName = "tblDefProductPrice";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = commandText;
			activityLog.Source = "Product Loader";
			UtilityDAL.BuildSQLLog(activityLog, trans);
			commandText = "insert into tbldefproductprice (product_price_id, product_item_id, product_price, start_date, readonly,candela_client_id) values (" + Conversions.ToString(num) + "," + Conversions.ToString(itemID) + ", " + Conversions.ToString(dblPrice) + ", '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "','READONLY'," + Conversions.ToString(global::Utility.Utility.gintWebStoreID) + ")";
			activityLog = new ActivityLog();
			activityLog.TableName = "tblDefProductPrice";
			activityLog.SQLType = "INSERT";
			activityLog.ShopID = 0;
			activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			activityLog.SQL = commandText;
			UtilityDAL.BuildSQLLogForWebstore(activityLog, trans);
			return checked((int)num);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (cmbLineItem.SelectedIndex > 0)
			{
				string text = "Please change following Value in registory to get all records from excel file\r\n";
				text += "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Jet\\4.0\\Engines\\Excel\r\n";
				text += "double click on TypeGuessRows and set its value to zero";
				ComboBox comboBox = cmbLineItem;
				string caption = text;
				Point location = new Point(checked(cmbLineItem.Location.X + 150), 175);
				Help.ShowPopup(comboBox, caption, location);
				blnWithSizeColor = Conversions.ToBoolean(((DataRowView)cmbLineItem.SelectedItem)["With Size color"]);
			}
			else
			{
				blnWithSizeColor = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgProductLoaderHelpGeneral"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	public void GetTextFileData()
	{
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
				if (dataSet == null)
				{
					return;
				}
				if (chkEnhancedFun.Checked)
				{
					ModUtlGlobalFunctions.EndProgressBar();
					DataTable dataTable = dataSet.Tables["MyDataTable"];
					if (dataTable.Columns.Count < 3)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 3 mandatory columns:\r\n\r\n - Product Code \r\n - Product Name\r\n - Price");
						return;
					}
					if ((blnWithSizeColor && dataTable.Columns.Count < 5) ? true : false)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 5 mandatory columns:\r\n\r\n - Product Code \r\n - Product Name\r\n - Price - Size Code\r\n - Color Code");
						return;
					}
					ProductLoaderMapper productLoaderMapper = new ProductLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(productLoaderMapper, productLoaderMapper.Name);
					productLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					productLoaderMapper.dtProductFromFile = dataTable;
					productLoaderMapper.WithSizeAndColorLineitem = blnWithSizeColor;
					productLoaderMapper.ShowDialog();
					if (productLoaderMapper.dtProductToGrid == null)
					{
						return;
					}
					DataTable dtProductToGrid = productLoaderMapper.dtProductToGrid;
					List<int> mappedColumns = productLoaderMapper.MappedColumns;
					grdAllRecords.DataSource = dtProductToGrid;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
					int num = grdAllRecords.RootTable.Columns.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num2].Visible = false;
						num2++;
					}
					int num5 = mappedColumns.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							grdAllRecords.RootTable.Columns[mappedColumns[num6]].Visible = true;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.DataSource = dataSet.Tables["MyDataTable"];
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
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
				Cursor = Cursors.Arrow;
			}
		}
	}

	public void GetTextFileDataUpdate()
	{
		checked
		{
			try
			{
				Cursor = Cursors.WaitCursor;
				DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
				if (dataSet == null)
				{
					return;
				}
				if (chkEnhancedFun.Checked)
				{
					ModUtlGlobalFunctions.EndProgressBar();
					DataTable dataTable = dataSet.Tables["MyDataTable"];
					if (dataTable.Columns.Count < 1)
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain this 1 mandatory columns:\r\n\r\n - Product Code");
						return;
					}
					ProductLoaderMapper productLoaderMapper = new ProductLoaderMapper();
					ModUtlGlobalFunctions.ApplyStyleSheet(productLoaderMapper, productLoaderMapper.Name);
					productLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
					productLoaderMapper.dtProductFromFile = dataTable;
					productLoaderMapper.WithSizeAndColorLineitem = blnWithSizeColor;
					productLoaderMapper.IsUpdateMode = true;
					productLoaderMapper.ShowDialog();
					if (productLoaderMapper.dtProductToGrid == null)
					{
						return;
					}
					DataTable dtProductToGrid = productLoaderMapper.dtProductToGrid;
					List<int> mappedColumns = productLoaderMapper.MappedColumns;
					grdAllRecords.DataSource = dtProductToGrid;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettingsUpdate();
					int num = grdAllRecords.RootTable.Columns.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						grdAllRecords.RootTable.Columns[num2].Visible = false;
						num2++;
					}
					int num5 = mappedColumns.Count - 1;
					int num6 = 0;
					while (true)
					{
						int num7 = num6;
						int num4 = num5;
						if (num7 <= num4)
						{
							grdAllRecords.RootTable.Columns[mappedColumns[num6]].Visible = true;
							num6++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.DataSource = dataSet.Tables["MyDataTable"];
					grdAllRecords.RetrieveStructure();
					ApplyGridSettingsUpdate();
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
				Cursor = Cursors.Arrow;
			}
		}
	}

	private bool funWriteToFile(string strData, string strFileName, bool blnOpenFile)
	{
		try
		{
			string text = Application.StartupPath + "\\" + strFileName;
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
			if (!fileInfo.Exists)
			{
				fileInfo.Create();
			}
			File.WriteAllText(text, strData);
			Process.Start(text);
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
			FileInfo fileInfo = null;
		}
	}

	public bool ValidateBarcode(string SKUCode, SqlTransaction trans, string SizeCode = "999", string ColorCode = "999")
	{
		string empty = string.Empty;
		DataRow dataRow = null;
		bool result = default(bool);
		try
		{
			empty = " SELECT     tblDefProducts.Product_code, tblProductItem.Product_ID FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id AND tblDefProducts.line_item_id = tblDefSizes.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.Product_code = '" + SKUCode + "') AND (tblDefSizes.field_code = '" + SizeCode + "' and tbldefcombinitions.field_code = '" + ColorCode + "')";
			dataRow = ReturnDataRow(empty, trans);
			if (dataRow != null)
			{
				result = true;
				return result;
			}
			int num = 0;
			num = 1;
			int num2;
			int num3;
			do
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblproductitem where customerSKUCode", Interaction.IIf(num == 1, "", num.ToString())), " = '"), SKUCode), "'  "));
				dataRow = ReturnDataRow(empty, trans);
				if (dataRow != null)
				{
					result = true;
					return result;
				}
				num = checked(num + 1);
				num2 = num;
				num3 = 5;
			}
			while (num2 <= num3);
			result = false;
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

	private void btnHelpUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgProductLoaderHelpGeneralUpdate"));
			Button button = btnHelpUpdate;
			string caption = stringBuilder.ToString();
			Point location = new Point(checked(btnHelpUpdate.Location.X + 150), 175);
			Help.ShowPopup(button, caption, location);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdateProduct_Click(object sender, EventArgs e)
	{
		try
		{
			Update();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public bool ValidateBarcode_Update(string SKUCode, SqlTransaction trans, string SizeCode = "999", string ColorCode = "999")
	{
		string empty = string.Empty;
		DataRow dataRow = null;
		bool result = default(bool);
		try
		{
			empty = " SELECT     tblDefProducts.Product_code, tblProductItem.Product_ID FROM         tblDefProducts INNER JOIN  tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id AND tblDefProducts.line_item_id = tblDefSizes.line_item_id INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE (tblDefProducts.Product_code = '" + SKUCode + "') ";
			dataRow = ReturnDataRow(empty, trans);
			if (dataRow != null)
			{
				result = true;
				return result;
			}
			int num = 0;
			num = 1;
			int num2;
			int num3;
			do
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select * from tblproductitem where customerSKUCode", Interaction.IIf(num == 1, "", num.ToString())), " = '"), SKUCode), "'  "));
				dataRow = ReturnDataRow(empty, trans);
				if (dataRow != null)
				{
					result = true;
					return result;
				}
				num = checked(num + 1);
				num2 = num;
				num3 = 5;
			}
			while (num2 <= num3);
			result = false;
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

	private void ReadCSV(string filePath, ref DataTable dataTable)
	{
		checked
		{
			using TextFieldParser textFieldParser = new TextFieldParser(filePath);
			textFieldParser.TextFieldType = FieldType.Delimited;
			textFieldParser.SetDelimiters(",");
			string[] array = textFieldParser.ReadFields();
			string[] array2 = array;
			foreach (string text in array2)
			{
				dataTable.Columns.Add(text.Trim());
			}
			while (!textFieldParser.EndOfData)
			{
				string[] array3 = textFieldParser.ReadFields();
				DataRow dataRow = dataTable.NewRow();
				int num = array3.Length - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					dataRow[num2] = array3[num2].Trim();
					num2++;
				}
				dataTable.Rows.Add(dataRow);
			}
		}
	}

	private void LoadIntoGridFromCSV()
	{
		checked
		{
			try
			{
				mode = global::Utility.Utility.EnumDataMode.Edit;
				DataTable dataTable = new DataTable();
				ReadCSV(OpenFileDialog1.FileName, ref dataTable);
				if (chkEnhancedFun.Checked)
				{
					if (mode == global::Utility.Utility.EnumDataMode.Edit)
					{
						ModUtlGlobalFunctions.EndProgressBar();
						if (dataTable.Columns.Count < 3)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 3 mandatory columns:\r\n\r\n - Product Code \r\n - Product Name\r\n - Price");
							return;
						}
						if ((blnWithSizeColor && dataTable.Columns.Count < 5) ? true : false)
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Loader file must contain these 5 mandatory columns:\r\n\r\n - Product Code \r\n - Product Name\r\n - Price - Size Code\r\n - Color Code");
							return;
						}
						ProductLoaderMapper productLoaderMapper = new ProductLoaderMapper();
						ModUtlGlobalFunctions.ApplyStyleSheet(productLoaderMapper, productLoaderMapper.Name);
						productLoaderMapper.StartPosition = FormStartPosition.CenterScreen;
						productLoaderMapper.dtProductFromFile = dataTable;
						productLoaderMapper.WithSizeAndColorLineitem = blnWithSizeColor;
						productLoaderMapper.ShowDialog();
						if (productLoaderMapper.dtProductToGrid == null)
						{
							return;
						}
						DataTable dtProductToGrid = productLoaderMapper.dtProductToGrid;
						List<int> mappedColumns = productLoaderMapper.MappedColumns;
						grdAllRecords.DataSource = dtProductToGrid;
						grdAllRecords.RetrieveStructure();
						ApplyGridSettings();
						int num = grdAllRecords.RootTable.Columns.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							grdAllRecords.RootTable.Columns[num2].Visible = false;
							num2++;
						}
						int num5 = mappedColumns.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							int num4 = num5;
							if (num7 <= num4)
							{
								grdAllRecords.RootTable.Columns[mappedColumns[num6]].Visible = true;
								num6++;
								continue;
							}
							break;
						}
					}
					else
					{
						grdAllRecords.RetrieveStructure();
						ApplyGridSettings(Conversions.ToString(Interaction.IIf((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FinjaIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) ? true : false, "FinjaIntegrationON", "")));
					}
				}
				else
				{
					grdAllRecords.DataSource = dataTable;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				grdAllRecords.ClearStructure();
				ModUtlGlobalFunctions.EndProgressBar();
				throw ex2;
			}
			finally
			{
				Cursor = Cursors.Default;
			}
		}
	}
}
