using System;
using System.Collections;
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
public class frmChangeAssemblyItems : Form, IGeneral
{
	private enum EnumAllRecords
	{
		AssemblyID,
		ProductItemID,
		ProductCode,
		ProductName,
		Quantity,
		Price,
		Delete,
		RowState
	}

	[CompilerGenerated]
	internal class _Closure_0024__10
	{
		public DataRow _0024VB_0024Local_row;

		[DebuggerNonUserCode]
		public _Closure_0024__10(_Closure_0024__10 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_row = other._0024VB_0024Local_row;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__10()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__11
	{
		public DataRow _0024VB_0024Local_row;

		[DebuggerNonUserCode]
		public _Closure_0024__11(_Closure_0024__11 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_row = other._0024VB_0024Local_row;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__11()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__12
	{
		public DataRow _0024VB_0024Local_row;

		[DebuggerNonUserCode]
		public _Closure_0024__12(_Closure_0024__12 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_row = other._0024VB_0024Local_row;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__12()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__13
	{
		public DataRow _0024VB_0024Local_row;

		[DebuggerNonUserCode]
		public _Closure_0024__13(_Closure_0024__13 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_row = other._0024VB_0024Local_row;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__13()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__14
	{
		public SalesProductAssembly _0024VB_0024Local_AssemblyProduct;

		[DebuggerNonUserCode]
		public _Closure_0024__14(_Closure_0024__14 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_AssemblyProduct = other._0024VB_0024Local_AssemblyProduct;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__14()
		{
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	private DataTable dtProductHelp;

	public List<SalesProductAssembly> ListOfAssemblyItems;

	public bool UpdateMode;

	public List<SalesProductAssembly> _AssemblyProducts;

	public double SumOfGridProducts;

	public double SumOfSavedProducts;

	public double SumDifferenceInRate;

	public int _SaleID;

	public int _ShopID;

	public int _AssemblyID;

	public bool _IsSale;

	private NameValueCollection mobjControlList;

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

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = uiCtrlProductCode_GetProduct;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct -= obj;
			}
			_uiCtrlProductCode = value;
			if (_uiCtrlProductCode != null)
			{
				_uiCtrlProductCode.GetProduct += obj;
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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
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

	public List<SalesProductAssembly> AssemblyProducts
	{
		get
		{
			return _AssemblyProducts;
		}
		set
		{
			_AssemblyProducts = value;
		}
	}

	public int SaleID
	{
		get
		{
			return _SaleID;
		}
		set
		{
			_SaleID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int AssemblyID
	{
		get
		{
			return _AssemblyID;
		}
		set
		{
			_AssemblyID = value;
		}
	}

	public bool IsSale
	{
		get
		{
			return _IsSale;
		}
		set
		{
			_IsSale = value;
		}
	}

	public frmChangeAssemblyItems()
	{
		base.Load += frmChangeAssemblyItems_Load;
		base.KeyDown += frmChangeAssemblyItems_KeyDown;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		ListOfAssemblyItems = new List<SalesProductAssembly>();
		UpdateMode = false;
		_AssemblyProducts = new List<SalesProductAssembly>();
		SumOfGridProducts = 0.0;
		SumOfSavedProducts = 0.0;
		SumDifferenceInRate = 0.0;
		_SaleID = 0;
		_ShopID = 0;
		_AssemblyID = 0;
		_IsSale = true;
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.SuspendLayout();
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		System.Drawing.Point location = new System.Drawing.Point(5, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		System.Drawing.Size size = new System.Drawing.Size(785, 67);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(191, 35);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 27;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.uiCtrlProductCode);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(7, 13);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(172, 47);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 26;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Product";
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.AllowiWeightBarCodeScanning = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.BarcodeType = "";
		this.uiCtrlProductCode.batchNo = "";
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CompleteLengthWhenEmpty = true;
		this.uiCtrlProductCode.ConFactor = 1.0;
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.EnableProductCodeSecurity = false;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsLoyaltyClubItem = false;
		this.uiCtrlProductCode.IsNestedBarcode = false;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.IsOneLoadLineItem = false;
		this.uiCtrlProductCode.IsWeightedBarcode = false;
		this.uiCtrlProductCode.KeepFocus = false;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LastSelectedLineItem = null;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NestedBarcodeID = 0L;
		this.uiCtrlProductCode.NestedBarcodePackQty = 0.0;
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProdControl = null;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.uiCtrlProductCode.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(155, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.SupplierID = "";
		this.uiCtrlProductCode.TabIndex = 1;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.UsingForSessions = false;
		this.uiCtrlProductCode.VAT = 0.0;
		this.uiCtrlProductCode.VatType = "";
		this.uiCtrlProductCode.VatValue = 0.0;
		this.uiCtrlProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 108);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(785, 300);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 446);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(803, 60);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(743, 4);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(389, 4);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(0, 78);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(794, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 3);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(803, 440);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 9;
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar1);
		this.TabPage1.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(795, 414);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Change Assembly Items";
		this.TabPage1.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(803, 506);
		this.ClientSize = size;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(819, 545);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(819, 545);
		this.MinimumSize = size;
		this.Name = "frmChangeAssemblyItems";
		this.ShowInTaskbar = false;
		this.Text = "Change Assembly Items";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[6].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[6].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[6].Width = 70;
			grdAllRecords.RootTable.Columns[6].Selectable = true;
			grdAllRecords.RootTable.Columns[6].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[2].Caption = "Product Code";
			grdAllRecords.RootTable.Columns[2].Width = 250;
			grdAllRecords.RootTable.Columns[3].Caption = "Product Name";
			grdAllRecords.RootTable.Columns[3].Width = 250;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[7].Visible = false;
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
			string empty = string.Empty;
			if (ListOfAssemblyItems.Count > 0)
			{
				List<SalesProductAssembly> list = ListOfAssemblyItems.FindAll([SpecialName] (SalesProductAssembly p) => p.AssemblyID == AssemblyID);
				if (list.Count > 0)
				{
					string text = "";
					foreach (SalesProductAssembly item in list)
					{
						text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0) ? (text + "," + Conversions.ToString(item.ProductIDPart)) : Conversions.ToString(item.ProductIDPart));
					}
					empty = "SELECT    isnull(tblDefProductAssembly.Product_Item_ID_Assembly," + Conversions.ToString(AssemblyID) + ") as AssemblyID, tblproductItem.Product_Item_ID ProductItemID,  tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  isnull(dbo.tblDefProductAssembly.Quantity,0) Quantity,0.00 as [Retail Price], 'Delete' as [Delete], 'Add' as RowState  FROM         dbo.tblDefProductAssembly right outer join  tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where((tblDefProductAssembly.Product_Item_ID_Assembly = " + Conversions.ToString(AssemblyID) + " And tblDefProductAssembly.Product_Item_ID_Part in (" + text + ")) Or tblproductItem.Product_Item_ID in ( " + text + ")) ";
					DataTable dataTable = new DALReports().GetDataTable(empty);
					DataTable dataTable2 = dataTable.Select("AssemblyID = " + Conversions.ToString(AssemblyID) + " Or AssemblyID = 0 ").CopyToDataTable();
					{
						IEnumerator enumerator2 = dataTable2.Rows.GetEnumerator();
						try
						{
							_Closure_0024__10 obj = default(_Closure_0024__10);
							while (enumerator2.MoveNext())
							{
								obj = new _Closure_0024__10(obj);
								obj._0024VB_0024Local_row = (DataRow)enumerator2.Current;
								SalesProductAssembly salesProductAssembly = list.Find((SalesProductAssembly x) => Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(x.ProductIDPart, obj._0024VB_0024Local_row["ProductItemID"], false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(x.RowState, "Delete", false) == 0);
								if (salesProductAssembly != null)
								{
									obj._0024VB_0024Local_row.Delete();
								}
							}
						}
						finally
						{
							IDisposable disposable = enumerator2 as IDisposable;
							if (disposable != null)
							{
								disposable.Dispose();
							}
						}
					}
					dataTable2.AcceptChanges();
					{
						IEnumerator enumerator3 = dataTable2.Rows.GetEnumerator();
						try
						{
							_Closure_0024__11 obj2 = default(_Closure_0024__11);
							while (enumerator3.MoveNext())
							{
								obj2 = new _Closure_0024__11(obj2);
								obj2._0024VB_0024Local_row = (DataRow)enumerator3.Current;
								SalesProductAssembly salesProductAssembly2 = list.Find((SalesProductAssembly x) => Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(x.ProductIDPart, obj2._0024VB_0024Local_row["ProductItemID"], false));
								if (salesProductAssembly2 != null)
								{
									obj2._0024VB_0024Local_row["Quantity"] = salesProductAssembly2.Quantity;
									obj2._0024VB_0024Local_row["Retail Price"] = salesProductAssembly2.ProductPrice;
									obj2._0024VB_0024Local_row["AssemblyID"] = salesProductAssembly2.AssemblyID;
								}
							}
						}
						finally
						{
							IDisposable disposable2 = enumerator3 as IDisposable;
							if (disposable2 != null)
							{
								disposable2.Dispose();
							}
						}
					}
					grdAllRecords.DataSource = dataTable2;
					grdAllRecords.RetrieveStructure();
					ApplyGridSettings();
					DataTable dataTable3 = dataTable2.Copy();
					dataTable3.Columns.Add("NetPrice", typeof(decimal));
					dataTable3.Columns["NetPrice"].Expression = "isnull([Retail Price],0) * isnull([Quantity],0)";
					SumOfSavedProducts = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable3.Compute("Sum(NetPrice)", "1=1"))), 0, RuntimeHelpers.GetObjectValue(dataTable3.Compute("Sum(NetPrice)", "1=1"))));
					return;
				}
			}
			empty = ((!UpdateMode) ? ("SELECT    tblDefProductAssembly.Product_Item_ID_Assembly as AssemblyID, dbo.tblDefProductAssembly.Product_Item_ID_Part ProductItemID,  tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  dbo.tblDefProductAssembly.Quantity,0.00 as [Retail Price], 'Delete' as [Delete], 'Add' as RowState  FROM         dbo.tblDefProductAssembly inner join tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where(tblDefProductAssembly.Product_Item_ID_Assembly = " + Conversions.ToString(AssemblyID) + ")") : ((!IsSale) ? (" Select tblSalesAdvanceOrdersAssembly.Product_Item_ID_Assembly as AssemblyID, dbo.tblSalesAdvanceOrdersAssembly.Product_Item_ID_Part ProductItemID,  tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  dbo.tblSalesAdvanceOrdersAssembly.Quantity,0.00 as [Retail Price], 'Delete' as [Delete], 'Update' as RowState  FROM         dbo.tblSalesAdvanceOrdersAssembly inner join tblproductItem on tblproductItem.Product_Item_ID = tblSalesAdvanceOrdersAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where(tblSalesAdvanceOrdersAssembly.Product_Item_ID_Assembly = " + Conversions.ToString(AssemblyID) + ") AND tblSalesAdvanceOrdersAssembly.Sale_ID = " + Conversions.ToString(SaleID) + " AND tblSalesAdvanceOrdersAssembly.Shop_Id = " + Conversions.ToString(ShopID) + "") : (" Select tblSalesAssembly.Product_Item_ID_Assembly as AssemblyID, dbo.tblSalesAssembly.Product_Item_ID_Part ProductItemID,  tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  dbo.tblSalesAssembly.Quantity,0.00 as [Retail Price], 'Delete' as [Delete], 'Update' as RowState  FROM         dbo.tblSalesAssembly inner join tblproductItem on tblproductItem.Product_Item_ID = tblSalesAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where(tblSalesAssembly.Product_Item_ID_Assembly = " + Conversions.ToString(AssemblyID) + ") AND tblSalesAssembly.Sale_ID = " + Conversions.ToString(SaleID) + " AND tblSalesAssembly.Shop_Id = " + Conversions.ToString(ShopID) + "")));
			DataTable dataTable4 = new DALReports().GetDataTable(empty);
			if (dataTable4.Rows.Count == 0)
			{
				empty = "SELECT    tblDefProductAssembly.Product_Item_ID_Assembly as AssemblyID, dbo.tblDefProductAssembly.Product_Item_ID_Part ProductItemID,  tblDefProducts.Product_number  AS Code , dbo.tblDefProducts.item_name AS [Name],  dbo.tblDefProductAssembly.Quantity,0.00 as [Retail Price], 'Delete' as [Delete], 'Add' as RowState  FROM         dbo.tblDefProductAssembly inner join tblproductItem on tblproductItem.Product_Item_ID = tblDefProductAssembly.Product_Item_ID_Part  INNER JOIN  dbo.tblDefProducts ON tbldefproducts.product_id = tblproductItem.Product_ID inner join  tbldefsizes on tbldefsizes.size_id = tblproductItem.Size_ID inner join  tbldefCombinitions on tbldefcombinitions.combinition_id = tblproductItem.Combinition_id       where(tblDefProductAssembly.Product_Item_ID_Assembly = " + Conversions.ToString(AssemblyID) + ")";
				dataTable4 = new DALReports().GetDataTable(empty);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
			foreach (DataRow row in dataTable4.Rows)
			{
				DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select product_price from tblDefProductPrice where end_date is Null and product_item_id = ", row["ProductItemID"]), " ")));
				if (dataRow2 != null)
				{
					row["Retail Price"] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
				}
				row["Delete"] = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
				row["AssemblyID"] = AssemblyID;
			}
			grdAllRecords.DataSource = dataTable4;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			dataTable4.AcceptChanges();
			DataTable dataTable5 = dataTable4.Copy();
			dataTable5.Columns.Add("NetPrice", typeof(decimal));
			dataTable5.Columns["NetPrice"].Expression = "isnull([Retail Price],0) * isnull([Quantity],0)";
			SumOfSavedProducts = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable5.Compute("Sum(NetPrice)", "1=1"))), 0, RuntimeHelpers.GetObjectValue(dataTable5.Compute("Sum(NetPrice)", "1=1"))));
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
			dtProductHelp = new DataTable();
			UpdateMode = false;
			_AssemblyProducts = new List<SalesProductAssembly>();
			ListOfAssemblyItems = new List<SalesProductAssembly>();
			_SaleID = 0;
			_ShopID = 0;
			grdAllRecords.DataSource = null;
			_AssemblyID = 0;
			SumOfGridProducts = 0.0;
			SumOfSavedProducts = 0.0;
			SumDifferenceInRate = 0.0;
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
		checked
		{
			try
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					DataTable changes = default(DataTable);
					if (dataTable != null)
					{
						changes = dataTable.GetChanges(DataRowState.Deleted);
					}
					if (changes != null)
					{
						{
							IEnumerator enumerator = changes.Rows.GetEnumerator();
							try
							{
								_Closure_0024__12 obj = default(_Closure_0024__12);
								while (enumerator.MoveNext())
								{
									obj = new _Closure_0024__12(obj);
									obj._0024VB_0024Local_row = (DataRow)enumerator.Current;
									SalesProductAssembly item = ListOfAssemblyItems.Find((SalesProductAssembly x) => Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(x.AssemblyID, obj._0024VB_0024Local_row["AssemblyID", DataRowVersion.Original], false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(x.ProductIDPart, obj._0024VB_0024Local_row["ProductItemID", DataRowVersion.Original], false));
									ListOfAssemblyItems.Remove(item);
								}
							}
							finally
							{
								IDisposable disposable = enumerator as IDisposable;
								if (disposable != null)
								{
									disposable.Dispose();
								}
							}
						}
					}
					{
						IEnumerator enumerator2 = dataTable.Rows.GetEnumerator();
						try
						{
							_Closure_0024__13 obj2 = default(_Closure_0024__13);
							while (enumerator2.MoveNext())
							{
								obj2 = new _Closure_0024__13(obj2);
								obj2._0024VB_0024Local_row = (DataRow)enumerator2.Current;
								if (obj2._0024VB_0024Local_row.RowState != DataRowState.Deleted)
								{
									SalesProductAssembly salesProductAssembly = ListOfAssemblyItems.Find((SalesProductAssembly x) => Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(x.AssemblyID, obj2._0024VB_0024Local_row["AssemblyID"], false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(x.ProductIDPart, obj2._0024VB_0024Local_row["ProductItemID"], false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(x.RowState, "Delete", false) == 0);
									if (salesProductAssembly != null)
									{
										ListOfAssemblyItems.Remove(salesProductAssembly);
									}
								}
							}
						}
						finally
						{
							IDisposable disposable2 = enumerator2 as IDisposable;
							if (disposable2 != null)
							{
								disposable2.Dispose();
							}
						}
					}
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					_Closure_0024__14 obj3 = default(_Closure_0024__14);
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						obj3 = new _Closure_0024__14(obj3);
						obj3._0024VB_0024Local_AssemblyProduct = new SalesProductAssembly();
						if (dataTable.Rows[num2].RowState != DataRowState.Deleted)
						{
							if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(dataTable.Rows[num2].RowState == DataRowState.Added, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num2][7], "Add", TextCompare: false))))
							{
								obj3._0024VB_0024Local_AssemblyProduct.RowState = "Add";
							}
							else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(dataTable.Rows[num2].RowState == DataRowState.Modified, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num2][7], "Update", TextCompare: false))))
							{
								obj3._0024VB_0024Local_AssemblyProduct.RowState = "Edit";
							}
							else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(dataTable.Rows[num2].RowState == DataRowState.Unchanged, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num2][7], "Update", TextCompare: false))))
							{
								obj3._0024VB_0024Local_AssemblyProduct.RowState = "NoChange";
							}
							else if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(dataTable.Rows[num2].RowState == DataRowState.Unchanged, Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(dataTable.Rows[num2][7], "Add", TextCompare: false))))
							{
								obj3._0024VB_0024Local_AssemblyProduct.RowState = "Add";
							}
							obj3._0024VB_0024Local_AssemblyProduct.AssemblyID = Conversions.ToInteger(dataTable.Rows[num2][0]);
							obj3._0024VB_0024Local_AssemblyProduct.ProductIDPart = Conversions.ToInteger(dataTable.Rows[num2][1]);
							obj3._0024VB_0024Local_AssemblyProduct.ProductPrice = Conversions.ToDouble(dataTable.Rows[num2][5]);
							obj3._0024VB_0024Local_AssemblyProduct.Quantity = Conversions.ToDouble(dataTable.Rows[num2][4]);
							obj3._0024VB_0024Local_AssemblyProduct.SaleID = 0;
							obj3._0024VB_0024Local_AssemblyProduct.ShopID = 0;
							SalesProductAssembly salesProductAssembly2 = ListOfAssemblyItems.Find((SalesProductAssembly x) => x.AssemblyID == obj3._0024VB_0024Local_AssemblyProduct.AssemblyID && x.ProductIDPart == obj3._0024VB_0024Local_AssemblyProduct.ProductIDPart);
							if (salesProductAssembly2 == null)
							{
								ListOfAssemblyItems.Add(obj3._0024VB_0024Local_AssemblyProduct);
							}
							else
							{
								salesProductAssembly2.Quantity = obj3._0024VB_0024Local_AssemblyProduct.Quantity;
							}
						}
						num2++;
					}
					if (changes != null)
					{
						foreach (DataRow row in changes.Rows)
						{
							SalesProductAssembly salesProductAssembly3 = new SalesProductAssembly();
							salesProductAssembly3.AssemblyID = Conversions.ToInteger(row["AssemblyID", DataRowVersion.Original]);
							salesProductAssembly3.ProductIDPart = Conversions.ToInteger(row["ProductItemID", DataRowVersion.Original]);
							salesProductAssembly3.ProductPrice = Conversions.ToDouble(row["Retail Price", DataRowVersion.Original]);
							salesProductAssembly3.Quantity = Conversions.ToDouble(row["Quantity", DataRowVersion.Original]);
							salesProductAssembly3.SaleID = 0;
							salesProductAssembly3.ShopID = 0;
							salesProductAssembly3.RowState = "Delete";
							ListOfAssemblyItems.Add(salesProductAssembly3);
						}
					}
					_AssemblyProducts = ListOfAssemblyItems;
					DataTable dataTable2 = dataTable.Copy();
					dataTable2.Columns.Add("NetPrice", typeof(decimal));
					dataTable2.Columns["NetPrice"].Expression = "isnull([Retail Price],0) * isnull([Quantity],0)";
					SumOfGridProducts = Conversions.ToDouble(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable2.Compute("Sum(NetPrice)", "1=1"))), 0, RuntimeHelpers.GetObjectValue(dataTable2.Compute("Sum(NetPrice)", "1=1"))));
					SumDifferenceInRate = SumOfGridProducts - SumOfSavedProducts;
					Close();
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

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetProductHelp();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetProductHelp()
	{
		if (grdAllRecords.DataSource != null)
		{
			grdAllRecords.UpdateData();
			dtProductHelp = (DataTable)grdAllRecords.DataSource;
		}
		else
		{
			dtProductHelp = new DataTable();
		}
		if (dtProductHelp == null)
		{
			dtProductHelp = new DataTable();
		}
		if (dtProductHelp.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("AssemblyID", typeof(int));
			dtProductHelp.Columns.Add(column);
			DataColumn column2 = new DataColumn("ProductItemID", typeof(int));
			dtProductHelp.Columns.Add(column2);
			DataColumn column3 = new DataColumn("Code", typeof(string));
			dtProductHelp.Columns.Add(column3);
			DataColumn column4 = new DataColumn("Name", typeof(string));
			dtProductHelp.Columns.Add(column4);
			DataColumn column5 = new DataColumn("Quantity", typeof(double));
			dtProductHelp.Columns.Add(column5);
			DataColumn column6 = new DataColumn("Retail Price", typeof(double));
			dtProductHelp.Columns.Add(column6);
			DataColumn column7 = new DataColumn("Delete", typeof(string));
			dtProductHelp.Columns.Add(column7);
			DataColumn column8 = new DataColumn("RowState", typeof(string));
			dtProductHelp.Columns.Add(column8);
		}
		DataRow[] array = dtProductHelp.Select("ProductItemID=" + Conversions.ToString(uiCtrlProductCode.ProductItemID) + "");
		if (array.Length > 0)
		{
			array[0]["Quantity"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array[0]["Quantity"], 1);
		}
		else
		{
			DataRow dataRow = dtProductHelp.NewRow();
			dataRow["AssemblyID"] = AssemblyID;
			dataRow["Name"] = uiCtrlProductCode.ProductName;
			dataRow["ProductItemID"] = uiCtrlProductCode.ProductItemID;
			dataRow["Code"] = uiCtrlProductCode.ProductCode;
			dataRow["Retail Price"] = uiCtrlProductCode.Price;
			dataRow["Quantity"] = 1;
			dataRow["RowState"] = "Add";
			dataRow["Delete"] = "Delete";
			dtProductHelp.Rows.InsertAt(dataRow, 0);
		}
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dtProductHelp;
		grdAllRecords.RetrieveStructure();
		ApplyGridSettings();
	}

	private void frmChangeAssemblyItems_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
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
			GetAllRecords();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmSaleAndReturn");
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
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
			uiCtrlProductCode.AllowHold = chkHoldProduct.Checked;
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

	private void frmChangeAssemblyItems_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.KeyCode == Keys.Escape)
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

	private void btnSave_Click(object sender, EventArgs e)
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), string.Empty, TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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
