using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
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
public class frmProcessingWebstoreSales : Form, IGeneral
{
	private enum EnumAllRecords
	{
		ProductItemID,
		Code,
		Name,
		OQ,
		SQ
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabWebStoreSaleDetail")]
	private TabControl _TabWebStoreSaleDetail;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnLoad")]
	private Button _btnLoad;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("picbox")]
	private PictureBox _picbox;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnLoadFromRFID")]
	private Button _btnLoadFromRFID;

	[AccessedThroughProperty("lblReturnReason")]
	private Label _lblReturnReason;

	[AccessedThroughProperty("lblReturnType")]
	private Label _lblReturnType;

	[AccessedThroughProperty("cmbReturnReason")]
	private ComboBox _cmbReturnReason;

	[AccessedThroughProperty("cmbReturnType")]
	private ComboBox _cmbReturnType;

	private DataTable dtRFIDs;

	public DataTable dtRFIDScanned;

	private bool ShopFlag;

	public bool BypassRFIDRestriction;

	private NameValueCollection mobjControlList;

	private bool _ShowPicture;

	public DataTable dtWebstoreSales;

	private bool IsClosed;

	private bool isReturnOrder;

	internal virtual TabControl TabWebStoreSaleDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWebStoreSaleDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabWebStoreSaleDetail = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			EventHandler value3 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
				_grdAllRecords.SelectionChanged -= value3;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
				_grdAllRecords.SelectionChanged += value3;
			}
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

	internal virtual PictureBox picbox
	{
		[DebuggerNonUserCode]
		get
		{
			return _picbox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_picbox = value;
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

	internal virtual Button btnLoadFromRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFromRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFromRFID_Click;
			if (_btnLoadFromRFID != null)
			{
				_btnLoadFromRFID.Click -= value2;
			}
			_btnLoadFromRFID = value;
			if (_btnLoadFromRFID != null)
			{
				_btnLoadFromRFID.Click += value2;
			}
		}
	}

	internal virtual Label lblReturnReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReturnReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReturnReason = value;
		}
	}

	internal virtual Label lblReturnType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReturnType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReturnType = value;
		}
	}

	internal virtual ComboBox cmbReturnReason
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbReturnReason;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbReturnReason = value;
		}
	}

	internal virtual ComboBox cmbReturnType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbReturnType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbReturnType = value;
		}
	}

	public bool ShowPicture
	{
		get
		{
			return _ShowPicture;
		}
		set
		{
			_ShowPicture = value;
		}
	}

	public frmProcessingWebstoreSales()
	{
		base.Load += frmProcessingWebstoreSales_Load;
		base.KeyDown += frmProcessingWebstoreSales_KeyDown;
		base.FormClosed += frmProcessingWebstoreSales_FormClosed;
		__ENCAddToList(this);
		dtRFIDs = new DataTable();
		dtRFIDScanned = new DataTable();
		ShopFlag = false;
		BypassRFIDRestriction = false;
		IsClosed = false;
		isReturnOrder = false;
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
		this.TabWebStoreSaleDetail = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnLoadFromRFID = new System.Windows.Forms.Button();
		this.lblReturnReason = new System.Windows.Forms.Label();
		this.lblReturnType = new System.Windows.Forms.Label();
		this.cmbReturnReason = new System.Windows.Forms.ComboBox();
		this.cmbReturnType = new System.Windows.Forms.ComboBox();
		this.btnLoad = new System.Windows.Forms.Button();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.btnExit = new System.Windows.Forms.Button();
		this.picbox = new System.Windows.Forms.PictureBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.TabWebStoreSaleDetail.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picbox).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.TabWebStoreSaleDetail.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabWebStoreSaleDetail = this.TabWebStoreSaleDetail;
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		tabWebStoreSaleDetail.Location = location;
		this.TabWebStoreSaleDetail.Name = "TabWebStoreSaleDetail";
		this.TabWebStoreSaleDetail.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWebStoreSaleDetail2 = this.TabWebStoreSaleDetail;
		System.Drawing.Size size = new System.Drawing.Size(429, 440);
		tabWebStoreSaleDetail2.Size = size;
		this.TabWebStoreSaleDetail.TabIndex = 10;
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar1);
		this.TabPage1.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(421, 414);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Sale Detail";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnLoadFromRFID);
		this.GroupBox1.Controls.Add(this.lblReturnReason);
		this.GroupBox1.Controls.Add(this.lblReturnType);
		this.GroupBox1.Controls.Add(this.cmbReturnReason);
		this.GroupBox1.Controls.Add(this.cmbReturnType);
		this.GroupBox1.Controls.Add(this.btnLoad);
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.GroupBox5);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(411, 120);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Button button = this.btnLoadFromRFID;
		location = new System.Drawing.Point(13, 65);
		button.Location = location;
		this.btnLoadFromRFID.Name = "btnLoadFromRFID";
		System.Windows.Forms.Button button2 = this.btnLoadFromRFID;
		size = new System.Drawing.Size(135, 25);
		button2.Size = size;
		this.btnLoadFromRFID.TabIndex = 58;
		this.btnLoadFromRFID.Text = "Load Items From RFID";
		this.btnLoadFromRFID.UseVisualStyleBackColor = true;
		this.lblReturnReason.AutoSize = true;
		System.Windows.Forms.Label label = this.lblReturnReason;
		location = new System.Drawing.Point(189, 91);
		label.Location = location;
		this.lblReturnReason.Name = "lblReturnReason";
		System.Windows.Forms.Label label2 = this.lblReturnReason;
		size = new System.Drawing.Size(79, 13);
		label2.Size = size;
		this.lblReturnReason.TabIndex = 32;
		this.lblReturnReason.Text = "Return Reason";
		this.lblReturnType.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblReturnType;
		location = new System.Drawing.Point(189, 63);
		label3.Location = location;
		this.lblReturnType.Name = "lblReturnType";
		System.Windows.Forms.Label label4 = this.lblReturnType;
		size = new System.Drawing.Size(66, 13);
		label4.Size = size;
		this.lblReturnType.TabIndex = 31;
		this.lblReturnType.Text = "Return Type";
		this.cmbReturnReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbReturnReason.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbReturnReason;
		location = new System.Drawing.Point(274, 87);
		comboBox.Location = location;
		this.cmbReturnReason.Name = "cmbReturnReason";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbReturnReason;
		size = new System.Drawing.Size(133, 21);
		comboBox2.Size = size;
		this.cmbReturnReason.TabIndex = 30;
		this.cmbReturnType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbReturnType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbReturnType;
		location = new System.Drawing.Point(274, 60);
		comboBox3.Location = location;
		this.cmbReturnType.Name = "cmbReturnType";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbReturnType;
		size = new System.Drawing.Size(133, 21);
		comboBox4.Size = size;
		this.cmbReturnType.TabIndex = 29;
		System.Windows.Forms.Button button3 = this.btnLoad;
		location = new System.Drawing.Point(310, 31);
		button3.Location = location;
		this.btnLoad.Name = "btnLoad";
		System.Windows.Forms.Button button4 = this.btnLoad;
		size = new System.Drawing.Size(97, 23);
		button4.Size = size;
		this.btnLoad.TabIndex = 28;
		this.btnLoad.Text = "Load";
		this.btnLoad.UseVisualStyleBackColor = true;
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
		this.uiCtrlProductCode.EnableMissedSale = false;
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
		this.uiCtrlProductCode.Remarks = "";
		this.uiCtrlProductCode.RFIDProduct = false;
		this.uiCtrlProductCode.RFIDWhere = false;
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
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(0, 142);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(420, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 8;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 180);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(411, 228);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(659, 448);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.picbox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.PictureBox pictureBox = this.picbox;
		location = new System.Drawing.Point(6, 19);
		pictureBox.Location = location;
		this.picbox.Name = "picbox";
		System.Windows.Forms.PictureBox pictureBox2 = this.picbox;
		size = new System.Drawing.Size(251, 178);
		pictureBox2.Size = size;
		this.picbox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.picbox.TabIndex = 12;
		this.picbox.TabStop = false;
		this.GroupBox2.Controls.Add(this.picbox);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(436, 24);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(266, 206);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 13;
		this.GroupBox2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(714, 506);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.TabWebStoreSaleDetail);
		this.KeyPreview = true;
		this.MaximizeBox = false;
		size = new System.Drawing.Size(730, 545);
		this.MaximumSize = size;
		this.MinimizeBox = false;
		size = new System.Drawing.Size(443, 545);
		this.MinimumSize = size;
		this.Name = "frmProcessingWebstoreSales";
		this.ShowInTaskbar = false;
		this.Text = "Scanning E-Connect Sales";
		this.TabWebStoreSaleDetail.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picbox).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[3].Width = 75;
			grdAllRecords.RootTable.Columns[4].Width = 75;
			grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[2].Width = 140;
			if (mobjControlList["BypassEConnectRestr"] == null)
			{
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			}
			else
			{
				grdAllRecords.RootTable.Columns[4].EditType = EditType.TextBox;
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

	private void uiCtrlProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			GetProductHelp();
			try
			{
				if (ShowPicture)
				{
					string filename = Application.StartupPath + "\\" + SaleAndReturnDAL.funGetPicPath(uiCtrlProductCode.ProductItemID);
					Image image = Image.FromFile(filename);
					picbox.Image = image;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				picbox.Image = null;
				ProjectData.ClearProjectError();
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

	private void GetProductHelp()
	{
		DataTable dataTable = new DataTable();
		if (grdAllRecords.DataSource != null)
		{
			dataTable = (DataTable)grdAllRecords.DataSource;
			DataRow[] array = dataTable.Select("[Product Item ID]=" + Conversions.ToString(uiCtrlProductCode.ProductItemID) + "");
			if (array.Length > 0)
			{
				array[0]["Scanned Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array[0]["Scanned Qty"], 1);
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("This product is not the part of web order, so can't be loaded.");
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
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
			if (isReturnOrder)
			{
				cmbReturnReason.Visible = true;
				cmbReturnType.Visible = true;
				lblReturnReason.Visible = true;
				lblReturnType.Visible = true;
				string text = "--Select--," + global::Utility.Utility.GetSystemConfigurationValue("EConnectReturnTypes");
				string text2 = "--Select--," + global::Utility.Utility.GetSystemConfigurationValue("EConnectReturnReasons");
				if (text.Length > 0)
				{
					cmbReturnType.Items.Clear();
					string[] array = text.Split(',');
					string[] array2 = array;
					foreach (string text3 in array2)
					{
						cmbReturnType.Items.Add(text3.Trim());
					}
					cmbReturnType.SelectedIndex = 0;
				}
				if (text2.Length > 0)
				{
					cmbReturnReason.Items.Clear();
					string[] array3 = text2.Split(',');
					string[] array4 = array3;
					foreach (string text4 in array4)
					{
						cmbReturnReason.Items.Add(text4.Trim());
					}
					cmbReturnReason.SelectedIndex = 0;
				}
			}
			else
			{
				cmbReturnReason.Visible = false;
				cmbReturnType.Visible = false;
				lblReturnReason.Visible = false;
				lblReturnType.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Product Item Id", typeof(int));
			dataTable.Columns.Add("Product Code", typeof(string));
			dataTable.Columns.Add("Product Name", typeof(string));
			dataTable.Columns.Add("Ordered Qty", typeof(decimal));
			dataTable.Columns.Add("Scanned Qty", typeof(decimal));
			DataTable objDataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]).Copy();
			foreach (DataRow row in dtWebstoreSales.Rows)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "[Product code] = '" + Strings.Replace(row["ProductCode"].ToString(), "'", "''") + "'  ");
				if (filterDataFromDataTable.Count > 0)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["Product Item Id"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Item ID"]);
					dataRow2["Product Code"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Code"]);
					dataRow2["Product Name"] = RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["Product Name"]);
					dataRow2["Ordered Qty"] = RuntimeHelpers.GetObjectValue(row["Qty"]);
					dataRow2["Scanned Qty"] = 0;
					dataTable.Rows.Add(dataRow2);
				}
			}
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(MyProject.Forms.frmSaleAndReturn.dtWebstoreSales, "[status] = 'Processed'  ");
			if (filterDataFromDataTable2.Count > 0)
			{
				isReturnOrder = true;
			}
			else
			{
				isReturnOrder = false;
			}
			if (dataTable.Rows.Count > 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
			else
			{
				IsClosed = true;
				Close();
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
			IsClosed = false;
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

	private void frmProcessingWebstoreSales_Load(object sender, EventArgs e)
	{
		try
		{
			uiCtrlProductCode.TabIndex = 0;
			uiCtrlProductCode.Select();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmSaleAndReturn.Name.ToString());
			if (mobjControlList["BypassEConnectRestr"] == null)
			{
				uiCtrlProductCode.EnableProductCodeSecurity = true;
				uiCtrlProductCode.txtProductCode.ContextMenu = new ContextMenu();
			}
			else
			{
				uiCtrlProductCode.EnableProductCodeSecurity = false;
				uiCtrlProductCode.txtProductCode.ReadOnly = false;
			}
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
			ReSetControls();
			GetAllRecords();
			picbox.Image = null;
			if (ShowPicture)
			{
				System.Drawing.Size size = new System.Drawing.Size(730, 545);
				Size = size;
			}
			else
			{
				System.Drawing.Size size2 = new System.Drawing.Size(443, 545);
				Size = size2;
			}
			string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			if (dataRow != null)
			{
				ShopFlag = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) == 0 && ShopFlag) ? true : false)
			{
				btnLoadFromRFID.Visible = true;
				dtRFIDScanned = new DataTable();
				dtRFIDScanned.Columns.Add("RFID", typeof(string));
				dtRFIDScanned.Columns.Add("ProductItemId", typeof(long));
				dtRFIDScanned.Columns.Add("Mode", typeof(string));
			}
			else
			{
				dtRFIDScanned = new DataTable();
				btnLoadFromRFID.Visible = false;
			}
			string strSql2 = "Select isnull(ByPassRFIDRestriction,0) ByPassRFIDRestriction from tblsecurityuser where User_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.UserID) + "";
			DataRow dataRow2 = new DALReports().ReturnDataRow(strSql2);
			if (dataRow2 != null)
			{
				BypassRFIDRestriction = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow2["ByPassRFIDRestriction"]));
			}
			FillCombos();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoad_Click(object sender, EventArgs e)
	{
		try
		{
			LoadSale();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void LoadSale()
	{
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (isReturnOrder)
			{
				double num = Conversions.ToDouble(dataTable.Compute("SUM([Scanned Qty])", ""));
				if (num > 0.0)
				{
					DataTable dataTable2 = MyProject.Forms.frmSaleAndReturn.dtWebstoreSales;
					foreach (DataRow row in dataTable.Rows)
					{
						DataRow[] array = dataTable2.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[ProductCode] = '", row["Product Code"]), "' ")));
						if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Scanned Qty"])) > 0.0)
						{
							array[0]["Qty"] = Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["Scanned Qty"])) * -1.0;
						}
						else
						{
							array[0].Delete();
						}
						dataTable2.AcceptChanges();
						DataTable dataTable3 = MyProject.Forms.frmSaleAndReturn.dtWebstoreSales;
					}
					IsClosed = true;
					Close();
					EConnectReturn eConnectReturn = new EConnectReturn();
					eConnectReturn.ReturnReason = cmbReturnReason.Text;
					eConnectReturn.ReturnType = cmbReturnType.Text;
					MyProject.Forms.frmSaleAndReturn.EConnectReturn = eConnectReturn;
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgZeroScannedQty"));
				}
			}
			else
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Ordered Qty] <> isnull([Scanned Qty],0)");
				if (filterDataFromDataTable.Count > 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgValidateQtyMismatch") + " ", filterDataFromDataTable.ToTable().Rows[0]["Product Code"])));
					return;
				}
				IsClosed = true;
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmProcessingWebstoreSales_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				MyProject.Forms.frmSaleAndReturn.dtWebstoreSales = null;
				Close();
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

	private void frmProcessingWebstoreSales_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			if (!IsClosed)
			{
				MyProject.Forms.frmSaleAndReturn.dtWebstoreSales = null;
				dtRFIDScanned = null;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (ShowPicture)
			{
				string filename = Application.StartupPath + "\\" + SaleAndReturnDAL.funGetPicPath(Conversions.ToInteger(grdAllRecords.GetRow().Cells[0].Value));
				Image image = Image.FromFile(filename);
				picbox.Image = image;
			}
			else
			{
				picbox.Image = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			picbox.Image = null;
			ProjectData.ClearProjectError();
		}
	}

	private void btnLoadFromRFID_Click(object sender, EventArgs e)
	{
		try
		{
			frmRFIDControl frmRFIDControl2 = new frmRFIDControl();
			dtRFIDs = new DataTable();
			ModUtlGlobalFunctions.ApplyStyleSheet(frmRFIDControl2, frmRFIDControl2.Name);
			frmRFIDControl2.FilterTags = " And ShopId not in (-2,-3,-4)  ";
			if (frmRFIDControl2.ShowDialog() == DialogResult.OK)
			{
				dtRFIDs.PrimaryKey = new DataColumn[1] { dtRFIDs.Columns["RFID"] };
				if (dtRFIDs == null)
				{
					dtRFIDs = (DataTable)frmRFIDControl2.Tag;
				}
				else
				{
					dtRFIDs.Merge((DataTable)frmRFIDControl2.Tag, preserveChanges: true);
				}
			}
			object left = 0;
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dtRFIDs.Rows.Count > 0)
			{
				foreach (DataRow row in dtRFIDs.Rows)
				{
					string filterExpression = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Product Code] = '", row["Product Code"]), "'"));
					DataRow[] array = dataTable.Select(filterExpression);
					DataRow[] array2 = dtRFIDScanned.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[RFID] = '", row["RFID"]), "'")));
					if (array2.Length < 1)
					{
						if (array.Length >= 1)
						{
							array[0]["Scanned Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(array[0]["Scanned Qty"])), 0, RuntimeHelpers.GetObjectValue(array[0]["Scanned Qty"])), 1);
							grdAllRecords.DataSource = null;
							grdAllRecords.DataSource = dataTable;
							grdAllRecords.RetrieveStructure();
							DataRow dataRow2 = dtRFIDScanned.NewRow();
							dataRow2["RFID"] = RuntimeHelpers.GetObjectValue(row["RFID"]);
							dataRow2["ProductItemId"] = RuntimeHelpers.GetObjectValue(row["ProductItemId"]);
							dataRow2["Mode"] = RuntimeHelpers.GetObjectValue(row["Status"]);
							dtRFIDScanned.Rows.Add(dataRow2);
						}
						else
						{
							left = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(left, 1);
						}
					}
				}
				ApplyGridSettings();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(left, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Some products don't belong to webstore order products, therefore system has ignored them.");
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (e.Column.Index != 4 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").ToString().ToUpper(), "TRUE", TextCompare: false) != 0 || !ShopFlag || 1 == 0)
		{
			return;
		}
		if (BypassRFIDRestriction)
		{
			if (dtRFIDScanned.Rows.Count <= 0)
			{
				return;
			}
			DataRow[] array = dtRFIDScanned.Select("ProductItemID=" + grdAllRecords.GetValue(0).ToString() + " And Mode <> 'Delete'");
			if (array.Length > 0)
			{
				DataTable dataTable = ((DataTable)grdAllRecords.DataSource).Copy();
				double num = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dataTable.Compute("SUM([Scanned Qty])", "[Product Item Id]=" + grdAllRecords.GetValue(0).ToString()))), Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(e.Value, e.InitialValue)));
				if (num < (double)array.Length)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotAllowedQtyChangeRFID"));
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
			}
		}
		else
		{
			DataRow[] array2 = dtRFIDScanned.Select("ProductItemID=" + grdAllRecords.GetValue(0).ToString() + " And Mode <> 'Delete'");
			if (array2.Length > 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotAllowedQtyChangeIfNoRightsRFID"));
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
		}
	}
}
