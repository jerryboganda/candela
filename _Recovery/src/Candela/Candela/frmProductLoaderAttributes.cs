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
public class frmProductLoaderAttributes : Form, IGeneral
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
		InternalComments,
		Attribute1,
		Attribute2,
		Attribute3,
		Attribute4,
		Attribute5,
		Attribute6,
		Attribute7,
		Attribute8,
		Attribute9,
		Attribute10,
		Attribute11,
		Attribute12,
		Attribute13,
		Attribute14,
		Attribute15,
		Attribute16,
		Attribute17,
		Attribute18,
		Attribute19,
		Attribute20,
		Attribute21,
		Attribute22,
		Attribute23,
		Attribute24,
		Attribute25,
		Attribute26,
		Attribute27,
		Attribute28,
		Attribute29,
		Attribute30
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
		ColorCode,
		Attribute1,
		Attribute2,
		Attribute3,
		Attribute4,
		Attribute5,
		Attribute6,
		Attribute7,
		Attribute8,
		Attribute9,
		Attribute10,
		Attribute11,
		Attribute12,
		Attribute13,
		Attribute14,
		Attribute15,
		Attribute16,
		Attribute17,
		Attribute18,
		Attribute19,
		Attribute20,
		Attribute21,
		Attribute22,
		Attribute23,
		Attribute24,
		Attribute25,
		Attribute26,
		Attribute27,
		Attribute28,
		Attribute29,
		Attribute30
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

	public frmProductLoaderAttributes()
	{
		base.Resize += frmDefCombinitions_Resize;
		base.Load += frmDefCombinitions_Load;
		base.Activated += frmDefCombinitions_Activated;
		base.KeyDown += frmDefCombinitions_KeyDown;
		base.FormClosing += frmProductLoaderAttributes_FormClosing;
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
		System.Drawing.Size size = new System.Drawing.Size(276, 24);
		label2.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Tag = "";
		this.Label2.Text = "Product Loader for Attributes";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		this.Label1.Visible = false;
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
		this.cmbLineItem.Visible = false;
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
		this.btnLoadFile.Visible = false;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		this.chkEnhancedFun.Visible = false;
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
		this.chkalreadyexists.Visible = false;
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
		this.btnHelp.Visible = false;
		this.Panel3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnUpdateProduct);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveProducts);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(6, 556);
		panel5.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel6 = this.Panel3;
		size = new System.Drawing.Size(1008, 44);
		panel6.Size = size;
		this.Panel3.TabIndex = 19;
		this.btnUpdateProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		this.btnSaveProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		this.btnSaveProducts.Visible = false;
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
		this.Name = "frmProductLoaderAttributes";
		this.Text = "Product Loader for Attributes";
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
		bool result = default(bool);
		return result;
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
								empty = "Select line_item_id from tbldefproducts where Product_code='" + grdAllRecords.GetRow(num6).Cells[0].Text.Replace("'", "''") + "'";
								DataTable dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
								if (dataTable.Rows.Count == 0)
								{
									num3++;
									stringBuilder.Append(num6);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num6).Cells[0].Text + "   Product Code not Defined");
									stringBuilder.AppendLine();
								}
								else
								{
									num2 = Conversions.ToInteger(dataTable.Rows[0]["line_item_id"].ToString());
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
											goto IL_9997;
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
											goto IL_9997;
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
														goto IL_9997;
													}
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
													array[3].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
													empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
													activityLog.TableName = "tbldefdefects";
													activityLog.SQLType = "INSERT";
													activityLog.ShopID = 0;
													activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
													activityLog.SQL = empty;
													activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO tblDefCategory ( line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "' , N'" + grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''") + "' )  Select Ident_current('tblDefCategory')";
											array[2].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefCategory (category_id,  line_item_id, field_name, field_code)  VALUES (", array[2].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''")), "' , N'"), grdAllRecords.GetRow(num6).Cells[2].Text.Trim().Replace("'", "''")), "' ) "));
											activityLog.TableName = "tblDefCategory";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
													goto IL_9997;
												}
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] ([line_item_id], [field_name], [field_code], [sort_order]) Values ( ", array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"), " Select Ident_Current('tblDefDefects')"));
												array[3].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
												empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("insert into [tblDefDefects] (defect_id , [line_item_id], [field_name], [field_code], [sort_order]) Values (", array[3].Value), ",  "), array[2].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[3].Text.Trim().Replace("'", "''")), "', 0)"));
												activityLog.TableName = "tbldefdefects";
												activityLog.SQLType = "INSERT";
												activityLog.ShopID = 0;
												activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
												activityLog.SQL = empty;
												activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO tblDefProductGroups (line_item_id, field_name, field_code) VALUES (  " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductGroups')";
											array[4].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductGroups (product_group_id, line_item_id, field_name, field_code) VALUES (", array[4].Value), ",  "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[4].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO TblDefAgeGroups (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('TblDefAgeGroups')";
											array[5].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO TblDefAgeGroups (age_group_id, line_item_id, field_name, field_code)  VALUES (", array[5].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[5].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "TblDefAgeGroups";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO cboProductGender ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''") + "') Select Ident_Current('cboProductGender')";
											array[8].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductGender ( product_gender_id, field_name, field_code)  VALUES (", array[8].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[8].Text.Trim().Replace("'", "''")), "')"));
											activityLog.TableName = "cboProductGender";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO tblDefPackagingCodes (line_item_id, field_name, field_code)  VALUES ( " + Conversions.ToString(num2) + ", N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefPackagingCodes')";
											array[6].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefPackagingCodes (packaging_code_ID, line_item_id, field_name, field_code)  VALUES (", array[6].Value), ", "), num2), ", N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[6].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefPackagingCodes";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO cboProductLifeType (field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('cboProductLifeType')";
											array[7].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO cboProductLifeType (product_life_type_id, field_name, field_code)  VALUES (", array[7].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[7].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "cboProductLifeType";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO tblDefProductValueAdditionBy ( field_name, field_code)  VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefProductValueAdditionBy')";
											array[9].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblDefProductValueAdditionBy ( value_addition_by_id, field_name, field_code)  VALUES (", array[9].Value), ",  N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[9].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefProductValueAdditionBy";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = "INSERT INTO [tblDefCalendarSeasons]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefCalendarSeasons')";
											array[10].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO [tblDefCalendarSeasons](calendar_season_id,  [field_name],[field_code]) VALUES (", array[10].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[10].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefCalendarSeasons";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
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
												goto IL_9997;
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
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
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
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
											}
											empty = " Insert Into [tblDefSuppliers]([field_name],[field_code]) VALUES ( N'" + grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''") + "', N'" + grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblDefSuppliers')";
											array[14].Value = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
											empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Insert Into [tblDefSuppliers](supplier_id, [field_name],[field_code]) VALUES (", array[14].Value), ", N'"), grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''")), "', N'"), grdAllRecords.GetRow(num6).Cells[14].Text.Trim().Replace("'", "''")), "') "));
											activityLog.TableName = "tblDefSuppliers";
											activityLog.SQLType = "INSERT";
											activityLog.ShopID = 0;
											activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
											activityLog.SQL = empty;
											activityLog.Source = "Product Attributes Loader";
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
												goto IL_9997;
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
											activityLog.Source = "Product Attributes Loader";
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
									activityLog.Source = "Product Attributes Loader";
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
									object right = grdAllRecords.GetRow(num6).Cells[0].Text.Replace("'", "''");
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" select Product_ID from tblDefProducts  where Product_code ='", right), "'"));
									object right2 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)));
									int num9 = 0;
									int num10 = 0;
									int num11 = 0;
									int num12 = 0;
									int num13 = 0;
									int num14 = 0;
									int num15 = 0;
									int num16 = 0;
									int num17 = 0;
									int num18 = 0;
									int num19 = 0;
									int num20 = 0;
									int num21 = 0;
									int num22 = 0;
									int num23 = 0;
									int num24 = 0;
									int num25 = 0;
									int num26 = 0;
									int num27 = 0;
									int num28 = 0;
									int num29 = 0;
									int num30 = 0;
									int num31 = 0;
									int num32 = 0;
									int num33 = 0;
									int num34 = 0;
									int num35 = 0;
									int num36 = 0;
									int num37 = 0;
									int num38 = 0;
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[33].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 1 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[33].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 1, N'" + grdAllRecords.GetRow(num6).Cells[33].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num9 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num9 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[34].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 2 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[34].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 2, N'" + grdAllRecords.GetRow(num6).Cells[34].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num10 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num10 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[35].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 3 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[35].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 3, N'" + grdAllRecords.GetRow(num6).Cells[35].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num11 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num11 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[36].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 4 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[36].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 4, N'" + grdAllRecords.GetRow(num6).Cells[36].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num12 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num12 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[37].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 5 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[37].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 5, N'" + grdAllRecords.GetRow(num6).Cells[37].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num13 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num13 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[38].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 6 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[38].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 6, N'" + grdAllRecords.GetRow(num6).Cells[38].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num14 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num14 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[39].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 7 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[39].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 7, N'" + grdAllRecords.GetRow(num6).Cells[39].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num15 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num15 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[40].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 8 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[40].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 8, N'" + grdAllRecords.GetRow(num6).Cells[40].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num16 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num16 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[41].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 9 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[41].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 9, N'" + grdAllRecords.GetRow(num6).Cells[41].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num17 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num17 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[42].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 10 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[42].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 10, N'" + grdAllRecords.GetRow(num6).Cells[42].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num18 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num18 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[43].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 11 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[43].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 11, N'" + grdAllRecords.GetRow(num6).Cells[43].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num19 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num19 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[44].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 12 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[44].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 12, N'" + grdAllRecords.GetRow(num6).Cells[44].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num20 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num20 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[45].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 13 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[45].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 13, N'" + grdAllRecords.GetRow(num6).Cells[45].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num21 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num21 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[46].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 14 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[46].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 14, N'" + grdAllRecords.GetRow(num6).Cells[46].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num22 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num22 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[47].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 15 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[47].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 15, N'" + grdAllRecords.GetRow(num6).Cells[47].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num23 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num23 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[48].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 16 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[48].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 16, N'" + grdAllRecords.GetRow(num6).Cells[48].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num24 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num24 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[49].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 17 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[49].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 17, N'" + grdAllRecords.GetRow(num6).Cells[49].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num25 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num25 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[50].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 18 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[50].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 18, N'" + grdAllRecords.GetRow(num6).Cells[50].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num26 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num26 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[51].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 19 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[51].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 19, N'" + grdAllRecords.GetRow(num6).Cells[51].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num27 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num27 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[52].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 20 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[52].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 20, N'" + grdAllRecords.GetRow(num6).Cells[52].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num28 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num28 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[53].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 21 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[53].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 21, N'" + grdAllRecords.GetRow(num6).Cells[53].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num29 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num29 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[54].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 22 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[54].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 22, N'" + grdAllRecords.GetRow(num6).Cells[54].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num30 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num30 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[55].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 23 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[55].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 23, N'" + grdAllRecords.GetRow(num6).Cells[55].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num31 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num31 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[56].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 24 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[56].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 24, N'" + grdAllRecords.GetRow(num6).Cells[56].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num32 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num32 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[57].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 25 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[57].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 25, N'" + grdAllRecords.GetRow(num6).Cells[57].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num33 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num33 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[58].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 26 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[58].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 26, N'" + grdAllRecords.GetRow(num6).Cells[58].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num34 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num34 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[59].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 27 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[59].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 27, N'" + grdAllRecords.GetRow(num6).Cells[59].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num35 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num35 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[60].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 28 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[60].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 28, N'" + grdAllRecords.GetRow(num6).Cells[60].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num36 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num36 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[61].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 29 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[61].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 29, N'" + grdAllRecords.GetRow(num6).Cells[61].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num37 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num37 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num6).Cells[62].Text.Trim().Replace("'", "''"), "", TextCompare: false) != 0)
									{
										empty = "Select AttributeValueID from tblProductAttributeValue where AttributeId = 30 and AttributeValue='" + grdAllRecords.GetRow(num6).Cells[62].Text.Trim().Replace("'", "''") + "'";
										dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
										if (dataTable.Rows.Count == 0)
										{
											empty = " Insert Into tblProductAttributeValue([AttributeID],[AttributeValue]) VALUES ( 30, N'" + grdAllRecords.GetRow(num6).Cells[62].Text.Trim().Replace("'", "''") + "')  Select Ident_Current('tblProductAttributeValue')";
											num38 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, empty, null));
										}
										else
										{
											num38 = Conversions.ToInteger(dataTable.Rows[0]["AttributeValueID"]);
										}
									}
									empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select productid from tblproductattribute where Productid=", right2), ""));
									dataTable = new DAL.DALReports().GetDataTable(empty, sqlTransaction);
									if (dataTable.Rows.Count == 0)
									{
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("INSERT INTO tblProductAttribute (ProductID, Attribute1ID, Attribute2ID, Attribute3ID, Attribute4ID, Attribute5ID, Attribute6ID,    Attribute7ID, Attribute8ID, Attribute9ID, Attribute10ID, Attribute11ID, Attribute12ID, Attribute13ID, Attribute14ID, Attribute15ID, Attribute16ID, Attribute17ID, Attribute18ID,          Attribute19ID, Attribute20ID, Attribute21ID, Attribute22ID, Attribute23ID, Attribute24ID, Attribute25ID,          Attribute26ID, Attribute27ID, Attribute28ID, Attribute29ID, Attribute30ID) VALUES (", right2), ", "), (num9 == 0) ? "NULL" : num9.ToString()), ", "), (num10 == 0) ? "NULL" : num10.ToString()), ", "), (num11 == 0) ? "NULL" : num11.ToString()), ", "), (num12 == 0) ? "NULL" : num12.ToString()), ", "), (num13 == 0) ? "NULL" : num13.ToString()), ", "), (num14 == 0) ? "NULL" : num14.ToString()), ", "), (num15 == 0) ? "NULL" : num15.ToString()), ", "), (num16 == 0) ? "NULL" : num16.ToString()), ", "), (num17 == 0) ? "NULL" : num17.ToString()), ", "), (num18 == 0) ? "NULL" : num18.ToString()), ", "), (num19 == 0) ? "NULL" : num19.ToString()), ", "), (num20 == 0) ? "NULL" : num20.ToString()), ", "), (num21 == 0) ? "NULL" : num21.ToString()), ", "), (num22 == 0) ? "NULL" : num22.ToString()), ", "), (num23 == 0) ? "NULL" : num23.ToString()), ", "), (num24 == 0) ? "NULL" : num24.ToString()), ", "), (num25 == 0) ? "NULL" : num25.ToString()), ", "), (num26 == 0) ? "NULL" : num26.ToString()), ", "), (num27 == 0) ? "NULL" : num27.ToString()), ", "), (num28 == 0) ? "NULL" : num28.ToString()), ", "), (num29 == 0) ? "NULL" : num29.ToString()), ", "), (num30 == 0) ? "NULL" : num30.ToString()), ", "), (num31 == 0) ? "NULL" : num31.ToString()), ", "), (num32 == 0) ? "NULL" : num32.ToString()), ", "), (num33 == 0) ? "NULL" : num33.ToString()), ", "), (num34 == 0) ? "NULL" : num34.ToString()), ", "), (num35 == 0) ? "NULL" : num35.ToString()), ", "), (num36 == 0) ? "NULL" : num36.ToString()), ", "), (num37 == 0) ? "NULL" : num37.ToString()), ", "), (num38 == 0) ? "NULL" : num38.ToString()), ")"));
										string commandText = empty;
										long RecrodAffected = 0L;
										Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
										activityLog.TableName = "tblProductAttribute";
										activityLog.SQLType = "INSERT";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = empty;
										activityLog.Source = "Product Attributes Loader";
										UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									}
									else
									{
										empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("UPDATE tblProductAttribute SET  Attribute1ID = " + ((num9 == 0) ? "NULL" : num9.ToString()), ", "), " Attribute2ID = "), (num10 == 0) ? "NULL" : num10.ToString()), ", "), " Attribute3ID = "), (num11 == 0) ? "NULL" : num11.ToString()), ", "), " Attribute4ID = "), (num12 == 0) ? "NULL" : num12.ToString()), ", "), " Attribute5ID = "), (num13 == 0) ? "NULL" : num13.ToString()), ", "), " Attribute6ID = "), (num14 == 0) ? "NULL" : num14.ToString()), ", "), " Attribute7ID = "), (num15 == 0) ? "NULL" : num15.ToString()), ", "), " Attribute8ID = "), (num16 == 0) ? "NULL" : num16.ToString()), ", "), " Attribute9ID = "), (num17 == 0) ? "NULL" : num17.ToString()), ", "), " Attribute10ID = "), (num18 == 0) ? "NULL" : num18.ToString()), ", "), " Attribute11ID = "), (num19 == 0) ? "NULL" : num19.ToString()), ", "), " Attribute12ID = "), (num20 == 0) ? "NULL" : num20.ToString()), ", "), " Attribute13ID = "), (num21 == 0) ? "NULL" : num21.ToString()), ", "), " Attribute14ID = "), (num22 == 0) ? "NULL" : num22.ToString()), ", "), " Attribute15ID = "), (num23 == 0) ? "NULL" : num23.ToString()), ", "), " Attribute16ID = "), (num24 == 0) ? "NULL" : num24.ToString()), ", "), " Attribute17ID = "), (num25 == 0) ? "NULL" : num25.ToString()), ", "), " Attribute18ID = "), (num26 == 0) ? "NULL" : num26.ToString()), ", "), " Attribute19ID = "), (num27 == 0) ? "NULL" : num27.ToString()), ", "), " Attribute20ID = "), (num28 == 0) ? "NULL" : num28.ToString()), ", "), " Attribute21ID = "), (num29 == 0) ? "NULL" : num29.ToString()), ", "), " Attribute22ID = "), (num30 == 0) ? "NULL" : num30.ToString()), ", "), " Attribute23ID = "), (num31 == 0) ? "NULL" : num31.ToString()), ", "), " Attribute24ID = "), (num32 == 0) ? "NULL" : num32.ToString()), ", "), " Attribute25ID = "), (num33 == 0) ? "NULL" : num33.ToString()), ", "), " Attribute26ID = "), (num34 == 0) ? "NULL" : num34.ToString()), ", "), " Attribute27ID = "), (num35 == 0) ? "NULL" : num35.ToString()), ", "), " Attribute28ID = "), (num36 == 0) ? "NULL" : num36.ToString()), ", "), " Attribute29ID = "), (num37 == 0) ? "NULL" : num37.ToString()), ", "), " Attribute30ID = "), (num38 == 0) ? "NULL" : num38.ToString()), " "), " WHERE productid = "), right2));
										string commandText2 = empty;
										long RecrodAffected = 0L;
										Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
										activityLog.TableName = "tblProductAttribute";
										activityLog.SQLType = "UPDATE";
										activityLog.ShopID = 0;
										activityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
										activityLog.SQL = empty;
										activityLog.Source = "Product Attributes Loader";
										UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
									}
								}
							}
							goto IL_9997;
							IL_9997:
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
						StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "/../Product Attributes Loader Log File.txt");
						try
						{
							string fullPath = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Product Attributes Loader Log File.txt");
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
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				sqlTransaction.Rollback();
				throw ex6;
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

	private void frmProductLoaderAttributes_FormClosing(object sender, FormClosingEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Product Attributes Loader");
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
	}

	private void btnFileLoadUpdate_Click(object sender, EventArgs e)
	{
		mode = global::Utility.Utility.EnumDataMode.Edit;
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|CSV Files|*.csv";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".csv"))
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
			activityLog.Source = "Product Attributes Loader";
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
			activityLog.Source = "Product Attributes Loader";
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
			activityLog.Source = "Product Attributes Loader";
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
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
	}

	public void GetTextFileData()
	{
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
			stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgProductAttributeLoaderHelp"));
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
