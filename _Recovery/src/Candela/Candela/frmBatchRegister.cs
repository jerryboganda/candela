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
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBatchRegister : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cboBatch")]
	private ComboBox _cboBatch;

	[AccessedThroughProperty("txtProduct")]
	private TextBox _txtProduct;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnGenerate")]
	private Button _btnGenerate;

	[AccessedThroughProperty("optDetail")]
	private RadioButton _optDetail;

	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

	[AccessedThroughProperty("rdbDrugItem")]
	private RadioButton _rdbDrugItem;

	[AccessedThroughProperty("rdbAllItem")]
	private RadioButton _rdbAllItem;

	[AccessedThroughProperty("txtProductCode")]
	private uiCtrlProductCode _txtProductCode;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	private NameValueCollection mobjControlList;

	private decimal product_item_id;

	private string product_code;

	private string product_name;

	private string LstProducts;

	private DataTable dtProductItem;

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

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual ComboBox cboBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboBatch = value;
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
			EventHandler value2 = btnHelp_Click_1;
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

	internal virtual TabControl TabCategoryWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCategoryWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCategoryWiseSalesReport = value;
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

	internal virtual Button btnGenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerate_Click;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click -= value2;
			}
			_btnGenerate = value;
			if (_btnGenerate != null)
			{
				_btnGenerate.Click += value2;
			}
		}
	}

	internal virtual RadioButton optDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optDetail = value;
		}
	}

	internal virtual RadioButton optSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSummary = value;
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
			uiCtrlProductCode.KeyDownEventHandler obj2 = txtProductCode_KeyDown;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct -= obj;
				_txtProductCode.KeyDown -= obj2;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.GetProduct += obj;
				_txtProductCode.KeyDown += obj2;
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

	public frmBatchRegister()
	{
		base.FormClosing += frmBatchRegister_FormClosing;
		base.KeyDown += frmBatchRegister_KeyDown;
		base.Load += frmBatchRegister_Load;
		__ENCAddToList(this);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBatchRegister));
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtProductCode = new Candela.uiCtrlProductCode();
		this.optDetail = new System.Windows.Forms.RadioButton();
		this.optSummary = new System.Windows.Forms.RadioButton();
		this.txtProduct = new System.Windows.Forms.TextBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.Label4 = new System.Windows.Forms.Label();
		this.cboBatch = new System.Windows.Forms.ComboBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.rdbAllItem = new System.Windows.Forms.RadioButton();
		this.rdbDrugItem = new System.Windows.Forms.RadioButton();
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnGenerate = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.SuspendLayout();
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(363, 24);
		label2.Size = size;
		this.Label2.TabIndex = 13;
		this.Label2.Text = "B-18 Batch Register Report";
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.txtProductCode);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.Label4);
		this.GroupBox1.Controls.Add(this.cboBatch);
		this.GroupBox1.Controls.Add(this.lblProduct);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 52);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(526, 201);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 14;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Criteria";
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
		location = new System.Drawing.Point(168, 93);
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
		size = new System.Drawing.Size(229, 22);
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
		this.txtProductCode.TabIndex = 99;
		this.txtProductCode.Tag = "";
		this.txtProductCode.UsingForSessions = false;
		this.txtProductCode.VAT = 0.0;
		this.txtProductCode.VatType = "";
		this.txtProductCode.VatValue = 0.0;
		this.txtProductCode.Visible = false;
		this.txtProductCode.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.optDetail.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.optDetail;
		location = new System.Drawing.Point(144, 16);
		radioButton.Location = location;
		this.optDetail.Name = "optDetail";
		System.Windows.Forms.RadioButton radioButton2 = this.optDetail;
		size = new System.Drawing.Size(61, 18);
		radioButton2.Size = size;
		this.optDetail.TabIndex = 20;
		this.optDetail.TabStop = true;
		this.optDetail.Text = "Detail";
		this.optDetail.UseVisualStyleBackColor = true;
		this.optSummary.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optSummary;
		location = new System.Drawing.Point(9, 16);
		radioButton3.Location = location;
		this.optSummary.Name = "optSummary";
		System.Windows.Forms.RadioButton radioButton4 = this.optSummary;
		size = new System.Drawing.Size(83, 18);
		radioButton4.Size = size;
		this.optSummary.TabIndex = 19;
		this.optSummary.Text = "Summary";
		this.optSummary.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtProduct;
		location = new System.Drawing.Point(168, 94);
		textBox.Location = location;
		this.txtProduct.Name = "txtProduct";
		System.Windows.Forms.TextBox textBox2 = this.txtProduct;
		size = new System.Drawing.Size(208, 22);
		textBox2.Size = size;
		this.txtProduct.TabIndex = 17;
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(376, 95);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 18;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(61, 142);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(83, 15);
		label4.Size = size;
		this.Label4.TabIndex = 16;
		this.Label4.Text = "Batch No:";
		this.cboBatch.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboBatch;
		location = new System.Drawing.Point(167, 139);
		comboBox.Location = location;
		this.cboBatch.Name = "cboBatch";
		System.Windows.Forms.ComboBox comboBox2 = this.cboBatch;
		size = new System.Drawing.Size(229, 22);
		comboBox2.Size = size;
		this.cboBatch.TabIndex = 15;
		System.Windows.Forms.Label label5 = this.lblProduct;
		location = new System.Drawing.Point(61, 96);
		label5.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label6 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblProduct.TabIndex = 12;
		this.lblProduct.Text = "Product Code:";
		this.rdbAllItem.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdbAllItem;
		location = new System.Drawing.Point(133, 16);
		radioButton5.Location = location;
		this.rdbAllItem.Name = "rdbAllItem";
		System.Windows.Forms.RadioButton radioButton6 = this.rdbAllItem;
		size = new System.Drawing.Size(79, 18);
		radioButton6.Size = size;
		this.rdbAllItem.TabIndex = 98;
		this.rdbAllItem.Text = "All Items";
		this.rdbAllItem.UseVisualStyleBackColor = true;
		this.rdbDrugItem.AutoSize = true;
		this.rdbDrugItem.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdbDrugItem;
		location = new System.Drawing.Point(9, 16);
		radioButton7.Location = location;
		this.rdbDrugItem.Name = "rdbDrugItem";
		System.Windows.Forms.RadioButton radioButton8 = this.rdbDrugItem;
		size = new System.Drawing.Size(95, 18);
		radioButton8.Size = size;
		this.rdbDrugItem.TabIndex = 97;
		this.rdbDrugItem.TabStop = true;
		this.rdbDrugItem.Text = "Drug Items";
		this.rdbDrugItem.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(-1, 549);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 26;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(-2, 33);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1022, 514);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 27;
		this.TabPgCriteria.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 23);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1014, 487);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.btnGenerate);
		this.GroupBox2.Controls.Add(this.GroupBox1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(4, 2);
		groupBox3.Location = location;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox4.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox5.Padding = margin;
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(1002, 480);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 2;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Button button23 = this.btnGenerate;
		location = new System.Drawing.Point(806, 436);
		button23.Location = location;
		System.Windows.Forms.Button button24 = this.btnGenerate;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		button24.Margin = margin;
		this.btnGenerate.Name = "btnGenerate";
		System.Windows.Forms.Button button25 = this.btnGenerate;
		size = new System.Drawing.Size(188, 42);
		button25.Size = size;
		this.btnGenerate.TabIndex = 9;
		this.btnGenerate.Text = "Generate Report >>>>>>";
		this.btnGenerate.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.rdbAllItem);
		this.GroupBox3.Controls.Add(this.rdbDrugItem);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(34, 16);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(221, 47);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 99;
		this.GroupBox3.TabStop = false;
		this.GroupBox4.Controls.Add(this.optDetail);
		this.GroupBox4.Controls.Add(this.optSummary);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(286, 15);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(221, 47);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 100;
		this.GroupBox4.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1019, 608);
		this.ClientSize = size;
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label2);
		this.KeyPreview = true;
		this.Name = "frmBatchRegister";
		this.Text = "B-18 Batch Register Report";
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		if (decimal.Compare(product_item_id, 0m) == 0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Please select product");
			if (rdbAllItem.Checked)
			{
				txtProductCode.txtProductCode.Focus();
			}
			else
			{
				txtProduct.Focus();
			}
			return false;
		}
		return true;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		txtProduct.Text = "";
		cboBatch.Text = "";
		optSummary.Checked = true;
		txtProduct.BackColor = Color.White;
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			double num = 0.0;
			string value = "";
			string text = "";
			text = "select top 1 field_name from cboProductGender g inner join tbldefproducts p on p.gender= g.Product_gender_id  where p.product_code = '" + product_code + "'";
			DataRow dataRow = new DALReports().ReturnDataRow(text);
			if (dataRow != null)
			{
				value = Conversions.ToString(dataRow[0]);
			}
			if (optDetail.Checked)
			{
				hashtable.Add("ReportPath", "\\Audit Reports\\BatchRegister.rpt");
			}
			else
			{
				hashtable.Add("ReportPath", "\\Audit Reports\\BatchRegisterSummary.rpt");
			}
			hashtable.Add("ItemCode", product_code);
			hashtable.Add("ItemName", product_name);
			hashtable.Add("OpBalance", num);
			hashtable.Add("QtyDecimal", global::Utility.Utility.gintQtyRound);
			hashtable.Add("Manufacturer", value);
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
			if (global::Utility.Utility.gObjMyAppHashTable.ContainsKey(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList))
			{
				global::Utility.Utility.gObjMyAppHashTable.Remove(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList);
			}
			global::Utility.Utility.gObjMyAppHashTable.Add(global::Utility.Utility.EnumHashTableKeyConstants.SetReportParametersList, hashtable);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void frmBatchRegister_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBatchRegister_KeyDown(object sender, KeyEventArgs e)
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

	private void frmBatchRegister_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			SetButtonImages();
			txtProduct.ReadOnly = true;
			ReSetControls();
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
				if ((Strings.Len(txtProduct.Text) > 0 && decimal.Compare(product_item_id, 0m) > 0 && decimal.Compare(rptControlDrugReport.product_item_id, 0m) > 0) ? true : false)
				{
					string strSql = "Select distinct Batchno  + '~' + convert(nvarchar(12),expirydate,111) as BatchNo, convert(nvarchar(12),expirydate,111) ExpiryDate  from tblbatchdetail where productitemid = " + Conversions.ToString(product_item_id) + " order by Batchno asc";
					DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
					DataRow dataRow = dataTable.NewRow();
					dataRow["ExpiryDate"] = "1900-01-01";
					dataRow["BatchNo"] = ModUtlVariables.gstrComboZeroIndexString;
					dataTable.Rows.InsertAt(dataRow, 0);
					cboBatch.Text = "";
					cboBatch.DisplayMember = "BatchNo";
					cboBatch.ValueMember = "ExpiryDate";
					cboBatch.DataSource = dataTable;
				}
				else if ((decimal.Compare(rptControlDrugReport.product_item_id, 0m) != 0 || Strings.Len(txtProduct.Text) <= 0) && 0 == 0)
				{
					cboBatch.DataSource = null;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnHelp_Click_1(object sender, EventArgs e)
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
			if ((Strings.Len(txtProduct.Text) > 0 && decimal.Compare(product_item_id, 0m) > 0 && decimal.Compare(rptControlDrugReport.product_item_id, 0m) > 0) ? true : false)
			{
				string strSql = "Select distinct Batchno + '~' + convert(nvarchar(12),expirydate,111) as BatchNo, convert(nvarchar(12),expirydate,111) ExpiryDate  from tblbatchdetail where productitemid = " + Conversions.ToString(product_item_id) + " order by Batchno asc";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				cboBatch.Text = "";
				DataRow dataRow = dataTable.NewRow();
				dataRow["ExpiryDate"] = "1900-01-01";
				dataRow["BatchNo"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cboBatch.DisplayMember = "BatchNo";
				cboBatch.ValueMember = "ExpiryDate";
				cboBatch.DataSource = dataTable;
			}
			else if ((decimal.Compare(rptControlDrugReport.product_item_id, 0m) != 0 || Strings.Len(txtProduct.Text) <= 0) && 0 == 0)
			{
				cboBatch.DataSource = null;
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

	private void CreateView()
	{
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		checked
		{
			try
			{
				string strSql;
				if (optDetail.Checked)
				{
					strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[v_rpt_BatchRegister]') and OBJECTPROPERTY(id, N'IsView') = 1";
					dataTable = dALReports.GetDataTable(strSql);
					if (dataTable.Rows.Count < 1)
					{
						strSql = "CREATE VIEW dbo.v_rpt_BatchRegister as ";
						strSql += "SELECT     TimeStamp, CASE WHEN (TransactionType = 'GRN') THEN 'Purchase' + ' From (' + (select s.field_name from tblsupplierinvoice si inner join tbldefsuppliers s  ";
						strSql += " on si.supplier_id = s.supplier_id where si.shop_id=shopid and convert(nvarchar(50),batch_no) =TransactionRefNo) + ')' ";
						strSql += " WHEN (TransactionType = 'Sales') THEN 'Sale' WHEN (TransactionType = 'STRDisp' and DestShopID is not null) THEN CASE WHEN ";
						strSql += " (SELECT     COUNT(DISTINCT shop_id) FROM tblsales) > 0 THEN 'Dispatch to ' + ' (' + (select shop_name from tbldefshops where shop_id = DestShopid ) + ')' ";
						strSql += " ELSE 'Dispatch to ' + ' (' + (select shop_name from tbldefshops where shop_id = Shopid ) + ')' END  ";
						strSql += "  WHEN (TransactionType = 'STRRecv'  and DestShopID is not null) THEN CASE WHEN (SELECT     COUNT(DISTINCT shop_id) ";
						strSql += "  FROM          tblsales) > 0 THEN 'Receive from ' + ' (' + (select shop_name from tbldefshops where shop_id = Shopid ) + ')'   ";
						strSql += " ELSE 'Receive from ' + ' (' + (select shop_name from tbldefshops where shop_id = Shopid ) + ')' END  ";
						strSql += " WHEN (TransactionType = 'GRR') THEN 'Purchase Return to' + ' (' + (select s.field_name from tblsupppurchaseReturn si inner join tbldefsuppliers s ";
						strSql += " on si.supplier_id = s.supplier_id where si.shop_id=shopid and convert(nvarchar(50),return_batchno)=TransactionRefNo) + ')' WHEN (TransactionType = 'SalesReturn')  ";
						strSql += " THEN 'Sales Return' WHEN (TransactionType = 'STRDisp' and DestShopID is null) THEN 'Dispatch to ' + ' (' + (select top 1 shop_name from tbldefshops where shop_id <> Shopid ) + ')' ";
						strSql += " WHEN (TransactionType = 'STRRecv' and DestShopID is null) THEN 'Receive from ' + ' (' + (select top 1 shop_name from tbldefshops where shop_id <> Shopid ) + ')' ";
						strSql += " END AS Description, DoctorName, CustomerName, BatchNo + ', Exp. Date: ' + LEFT(CONVERT(nvarchar(103), ExpiryDate), 11) AS BatchNo,  ";
						strSql += " CASE WHEN (TransactionType = 'GRN' OR TransactionType = 'STRRecv' OR TransactionType = 'SalesReturn') THEN quantity ELSE 0 END AS QtyIn, CASE WHEN (TransactionType = 'GRR' OR ";
						strSql += " TransactionType = 'STRDisp' OR TransactionType = 'Sales') THEN quantity * - 1 ELSE 0 END AS QtyOut FROM  dbo.tblBatchDetail AS BD ";
						strSql = strSql + " WHERE     (ProductItemID = " + Conversions.ToString(product_item_id) + ") ";
						if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, "", TextCompare: false) == 0) | (cboBatch.SelectedIndex < 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)))
						{
							strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " AND (BatchNo = '", Strings.Left(Strings.Replace(cboBatch.Text, "'", "''"), Strings.InStr(Strings.Replace(cboBatch.Text, "'", "''"), "~") - 1)), "') and ExpiryDate = '"), cboBatch.SelectedValue), "' "));
						}
						dALReports.ExecuteQuery(strSql);
					}
					else
					{
						strSql = "Alter view dbo.v_rpt_BatchRegister as ";
						strSql += "SELECT     TimeStamp, CASE WHEN (TransactionType = 'GRN') THEN 'Purchase' + ' From (' + (select s.field_name from tblsupplierinvoice si inner join tbldefsuppliers s  ";
						strSql += " on si.supplier_id = s.supplier_id where si.shop_id=shopid and convert(nvarchar(50),batch_no)=TransactionRefNo) + ')' ";
						strSql += " WHEN (TransactionType = 'Sales') THEN 'Sale' WHEN (TransactionType = 'STRDisp' and DestShopID is not null) THEN CASE WHEN ";
						strSql += " (SELECT     COUNT(DISTINCT shop_id) FROM tblsales) > 0 THEN 'Dispatch to ' + ' (' + (select shop_name from tbldefshops where shop_id = DestShopid ) + ')' ";
						strSql += " ELSE 'Dispatch to ' + ' (' + (select shop_name from tbldefshops where shop_id = Shopid ) + ')' END  ";
						strSql += "  WHEN (TransactionType = 'STRRecv'  and DestShopID is not null) THEN CASE WHEN (SELECT     COUNT(DISTINCT shop_id) ";
						strSql += "  FROM          tblsales) > 0 THEN 'Receive from ' + ' (' + (select shop_name from tbldefshops where shop_id = Shopid ) + ')'   ";
						strSql += " ELSE 'Receive from ' + ' (' + (select shop_name from tbldefshops where shop_id = Shopid ) + ')' END  ";
						strSql += " WHEN (TransactionType = 'GRR') THEN 'Purchase Return to' + ' (' + (select s.field_name from tblsupppurchaseReturn si inner join tbldefsuppliers s ";
						strSql += " on si.supplier_id = s.supplier_id where si.shop_id=shopid and convert(nvarchar(50),return_batchno)=TransactionRefNo) + ')' WHEN (TransactionType = 'SalesReturn')  ";
						strSql += " THEN 'Sales Return' WHEN (TransactionType = 'STRDisp' and DestShopID is null) THEN 'Dispatch to ' + ' (' + (select top 1 shop_name from tbldefshops where shop_id <> Shopid ) + ')' ";
						strSql += " WHEN (TransactionType = 'STRRecv' and DestShopID is null) THEN 'Receive from ' + ' (' + (select top 1 shop_name from tbldefshops where shop_id <> Shopid ) + ')' ";
						strSql += " END AS Description, DoctorName, CustomerName, BatchNo + ', Exp. Date: ' + LEFT(CONVERT(nvarchar(103), ExpiryDate), 11) AS BatchNo,  ";
						strSql += " CASE WHEN (TransactionType = 'GRN' OR TransactionType = 'STRRecv' OR TransactionType = 'SalesReturn') THEN quantity ELSE 0 END AS QtyIn, CASE WHEN (TransactionType = 'GRR' OR ";
						strSql += " TransactionType = 'STRDisp' OR TransactionType = 'Sales') THEN quantity * - 1 ELSE 0 END AS QtyOut FROM  dbo.tblBatchDetail AS BD ";
						strSql = strSql + " WHERE     (ProductItemID = " + Conversions.ToString(product_item_id) + ") ";
						if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, "", TextCompare: false) == 0) | (cboBatch.SelectedIndex < 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)))
						{
							strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " AND (BatchNo = '", Strings.Left(Strings.Replace(cboBatch.Text, "'", "''"), Strings.InStr(Strings.Replace(cboBatch.Text, "'", "''"), "~") - 1)), "') and ExpiryDate = '"), cboBatch.SelectedValue), "' "));
						}
						dALReports.ExecuteQuery(strSql);
					}
					return;
				}
				strSql = "select * from dbo.sysobjects where id = object_id(N'[dbo].[v_rpt_BatchRegisterSummary]') and OBJECTPROPERTY(id, N'IsView') = 1";
				dataTable = dALReports.GetDataTable(strSql);
				if (dataTable.Rows.Count < 1)
				{
					strSql = "CREATE VIEW dbo.v_rpt_BatchRegisterSummary as ";
					strSql += " SELECT     BatchNo, ExpiryDate, sum(quantity) Quantity FROM dbo.tblBatchDetail AS BD   ";
					strSql = strSql + " WHERE     (ProductItemID = " + Conversions.ToString(product_item_id) + ") ";
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, "", TextCompare: false) == 0) | (cboBatch.SelectedIndex < 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)))
					{
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " AND (BatchNo = '", Strings.Left(Strings.Replace(cboBatch.Text, "'", "''"), Strings.InStr(Strings.Replace(cboBatch.Text, "'", "''"), "~") - 1)), "') and ExpiryDate = '"), cboBatch.SelectedValue), "' "));
					}
					strSql += " group by BatchNo, ExpiryDate ";
					dALReports.ExecuteQuery(strSql);
				}
				else
				{
					strSql = "Alter VIEW dbo.v_rpt_BatchRegisterSummary as ";
					strSql += " SELECT     BatchNo, ExpiryDate, sum(quantity) Quantity FROM dbo.tblBatchDetail AS BD   ";
					strSql = strSql + " WHERE     (ProductItemID = " + Conversions.ToString(product_item_id) + ") ";
					if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, "", TextCompare: false) == 0) | (cboBatch.SelectedIndex < 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cboBatch.Text, ModUtlVariables.gstrComboZeroIndexString, TextCompare: false) == 0)))
					{
						strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(strSql + " AND (BatchNo = '", Strings.Left(Strings.Replace(cboBatch.Text, "'", "''"), Strings.InStr(Strings.Replace(cboBatch.Text, "'", "''"), "~") - 1)), "') and ExpiryDate = '"), cboBatch.SelectedValue), "' "));
					}
					strSql += " group by BatchNo, ExpiryDate ";
					dALReports.ExecuteQuery(strSql);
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

	private void btnGenerate_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate())
			{
				CreateView();
				FunAddReportPramaters();
				rptViewer rptViewer2 = new rptViewer();
				rptViewer2.Text = Text;
				rptViewer2.Show();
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
				product_item_id = 0m;
				txtProduct.Text = string.Empty;
				cboBatch.Text = "";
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
				product_item_id = 0m;
				txtProductCode.txtProductCode.Text = string.Empty;
				cboBatch.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			product_item_id = new decimal(txtProductCode.ProductItemID);
			product_code = txtProductCode.ProductCode;
			product_name = txtProductCode.ProductName;
			txtProductCode.txtProductCode.Text = product_code;
			if ((Strings.Len(txtProductCode.txtProductCode.Text) > 0 && decimal.Compare(product_item_id, 0m) > 0) ? true : false)
			{
				string strSql = "Select distinct Batchno  + '~' + convert(nvarchar(12),expirydate,111) as BatchNo, convert(nvarchar(12),expirydate,111) ExpiryDate  from tblbatchdetail where productitemid = " + Conversions.ToString(product_item_id) + " order by Batchno asc";
				DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
				DataRow dataRow = dataTable.NewRow();
				dataRow["ExpiryDate"] = "1900-01-01";
				dataRow["BatchNo"] = ModUtlVariables.gstrComboZeroIndexString;
				dataTable.Rows.InsertAt(dataRow, 0);
				cboBatch.Text = "";
				cboBatch.DisplayMember = "BatchNo";
				cboBatch.ValueMember = "ExpiryDate";
				cboBatch.DataSource = dataTable;
			}
			else
			{
				cboBatch.DataSource = null;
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
}
