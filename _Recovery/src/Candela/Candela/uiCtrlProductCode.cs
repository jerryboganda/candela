using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class uiCtrlProductCode : UserControl
{
	public delegate void KeyDownEventHandler(object sender, KeyEventArgs e);

	public enum BarCodeStyles
	{
		StandardBarCode,
		WeightBarCode
	}

	public delegate void Product(uiCtrlProductCode sender);

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtProductCode")]
	private MaskedTextBox _txtProductCode;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("ProductCodeSecurityTimer")]
	private Timer _ProductCodeSecurityTimer;

	private const int Total_Recursive_Calls = 100;

	private int ctr;

	private frmProductCodeHelp frm;

	private frmProductTemplateHelp frmTemp;

	private bool _ProductCodeSecurityFlag;

	private Stopwatch _ProductCodeSecurityTimeSpanned;

	private long _ProductCodeSecurityTimeOut;

	private bool _EnableProductCodeSecurity;

	private int _keyNo;

	private BarCodeStyles _ScanningMode;

	private bool _AllowiWeightBarCodeScanning;

	private bool _RFIDWhere;

	private bool _RFIDScanned;

	private double _RRP;

	private bool _ApplyLineItemFilter;

	private ComboBox _FilterByLineItemCombo;

	private string _Text;

	private string _EditMask;

	private string _Tag;

	private Keys _ProductHelpKey;

	private Keys _SKUHelpKeyWithPackQty;

	private Keys _SKUHelpKey;

	private Keys _SKUShopWiseHelpKey;

	private Keys _SKUShopWiseHelpKeyWithQty;

	private Keys _ProductHelpKeyWithAttributes;

	private double _Stock;

	private double _CostPrice;

	private double _Price;

	private string _CombinitionName;

	private bool _RFIDProduct;

	private string _HSCode;

	private bool _Tax_at_Retail_Price;

	private bool _NotForDiscount;

	private string _CombinitionCode;

	private string _SizeName;

	private string _SizeCode;

	private string _LineItemName;

	private string _ProductName;

	private string _ProductCode;

	private int _ProductCombinitionID;

	private int _CombinitionID;

	private int _SizeID;

	private int _ProductID;

	private int _ProductItemID;

	private int _LineItemID;

	private double _VAT;

	private bool _IsNewRecord;

	private bool _AllowHold;

	private bool _ClearAfterSelection;

	private bool _NewMode;

	private string _OtherCode;

	private bool _IsUserDefine;

	private double _Qty;

	private bool _KeepFocus;

	private long _LastSelectedSKUID;

	private bool _CustomerBarCodeEnabled;

	private string _WhereCriteria;

	private Keys _ProductTemplateKey;

	private Keys _LastKeyPressed;

	private string _LastSelectedLineItem;

	private double _SessionQty;

	private bool _UsingForSessions;

	private Keys _WhichKeyPressed;

	private double _VatValue;

	private string _VatType;

	private Keys _ProductHelpKeyWithAllLineItems;

	private bool _IsLoyaltyClubItem;

	private bool _IsOneLoadLineItem;

	private ProductControl _ProdControl;

	private bool _IsWeightedBarcode;

	private string _SupplierID;

	private string _BatchNo;

	private bool _CompleteLengthWhenEmpty;

	private Keys _SKUHelpKeyWithNestedBarcodes;

	private long _NestedBarcodeID;

	private bool _IsNestedBarcode;

	private double _NestedBarcodePackQty;

	private string _Unit;

	private double _ConFactor;

	private string _BarcodeType;

	private string _Remarks;

	private bool _EnableMissedSale;

	internal virtual MaskedTextBox txtProductCode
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
			CancelEventHandler value2 = txtProductCode_Validating;
			PreviewKeyDownEventHandler value3 = txtProductCode_PreviewKeyDown;
			EventHandler value4 = txtProductCode_Validated;
			EventHandler value5 = txtProductCode_Resize;
			KeyPressEventHandler value6 = txtProductCode_KeyPress;
			EventHandler value7 = txtProductCode_Click;
			KeyEventHandler value8 = txtProductCode_KeyUp;
			EventHandler value9 = txtProductCode_GotFocus;
			if (_txtProductCode != null)
			{
				_txtProductCode.Validating -= value2;
				_txtProductCode.PreviewKeyDown -= value3;
				_txtProductCode.Validated -= value4;
				_txtProductCode.Resize -= value5;
				_txtProductCode.KeyPress -= value6;
				_txtProductCode.Click -= value7;
				_txtProductCode.KeyUp -= value8;
				_txtProductCode.GotFocus -= value9;
			}
			_txtProductCode = value;
			if (_txtProductCode != null)
			{
				_txtProductCode.Validating += value2;
				_txtProductCode.PreviewKeyDown += value3;
				_txtProductCode.Validated += value4;
				_txtProductCode.Resize += value5;
				_txtProductCode.KeyPress += value6;
				_txtProductCode.Click += value7;
				_txtProductCode.KeyUp += value8;
				_txtProductCode.GotFocus += value9;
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

	internal virtual Timer ProductCodeSecurityTimer
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProductCodeSecurityTimer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ProductCodeSecurityTimer_Tick;
			if (_ProductCodeSecurityTimer != null)
			{
				_ProductCodeSecurityTimer.Tick -= value2;
			}
			_ProductCodeSecurityTimer = value;
			if (_ProductCodeSecurityTimer != null)
			{
				_ProductCodeSecurityTimer.Tick += value2;
			}
		}
	}

	public BarCodeStyles ScanningMode
	{
		get
		{
			return _ScanningMode;
		}
		set
		{
			switch (value)
			{
			case BarCodeStyles.WeightBarCode:
				txtProductCode.BackColor = Color.LightBlue;
				break;
			case BarCodeStyles.StandardBarCode:
				txtProductCode.BackColor = Color.White;
				try
				{
					txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				break;
			}
			_ScanningMode = value;
		}
	}

	public bool AllowiWeightBarCodeScanning
	{
		get
		{
			return _AllowiWeightBarCodeScanning;
		}
		set
		{
			_AllowiWeightBarCodeScanning = value;
		}
	}

	public bool RFIDWhere
	{
		get
		{
			return _RFIDWhere;
		}
		set
		{
			_RFIDWhere = value;
		}
	}

	public bool RFIDScanned
	{
		get
		{
			return _RFIDScanned;
		}
		set
		{
			_RFIDScanned = value;
		}
	}

	public double RRP
	{
		get
		{
			return _RRP;
		}
		set
		{
			_RRP = value;
		}
	}

	public bool ApplyLineItemFilter
	{
		get
		{
			return _ApplyLineItemFilter;
		}
		set
		{
			_ApplyLineItemFilter = value;
			frm.ApplyLineItemFilter = value;
		}
	}

	public ComboBox FilterByLineItemCombo
	{
		get
		{
			return _FilterByLineItemCombo;
		}
		set
		{
			_FilterByLineItemCombo = value;
			frm.FilterByLineItemCombo = value;
		}
	}

	public new string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			_Text = value;
			txtProductCode.Text = value;
		}
	}

	public string EditMask
	{
		get
		{
			return _EditMask;
		}
		set
		{
			_EditMask = value;
			txtProductCode.Mask = value;
		}
	}

	public new string Tag
	{
		get
		{
			return _Tag;
		}
		set
		{
			_Tag = value;
			txtProductCode.Tag = value;
		}
	}

	public Keys ProductHelpKey
	{
		get
		{
			return _ProductHelpKey;
		}
		set
		{
			_ProductHelpKey = value;
			frm.ProductHelpKey = value;
		}
	}

	public Keys SKUHelpKeyWithPackQty
	{
		get
		{
			return _SKUHelpKeyWithPackQty;
		}
		set
		{
			_SKUHelpKeyWithPackQty = value;
			frm.SKUHelpKeyWithPackQty = value;
		}
	}

	public Keys SKUHelpKey
	{
		get
		{
			return _SKUHelpKey;
		}
		set
		{
			_SKUHelpKey = value;
			frm.SKUHelpKey = value;
		}
	}

	public Keys SKUShopWiseHelpKey
	{
		get
		{
			return _SKUShopWiseHelpKey;
		}
		set
		{
			_SKUShopWiseHelpKey = value;
			frm.SKUShopWiseHelpKey = value;
		}
	}

	public Keys SKUShopWiseHelpKeyWithQty
	{
		get
		{
			return _SKUShopWiseHelpKeyWithQty;
		}
		set
		{
			_SKUShopWiseHelpKeyWithQty = value;
			frm.SKUShopWiseHelpKeyWithQty = value;
		}
	}

	public Keys ProductHelpKeyWithAttributes
	{
		get
		{
			return _ProductHelpKeyWithAttributes;
		}
		set
		{
			_ProductHelpKeyWithAttributes = value;
			frm.ProductHelpKeyWithAttributes = value;
		}
	}

	public double Stock
	{
		get
		{
			return _Stock;
		}
		set
		{
			_Stock = value;
		}
	}

	public double CostPrice
	{
		get
		{
			return _CostPrice;
		}
		set
		{
			_CostPrice = value;
		}
	}

	public double Price
	{
		get
		{
			return _Price;
		}
		set
		{
			_Price = value;
		}
	}

	public string CombinitionName
	{
		get
		{
			return _CombinitionName;
		}
		set
		{
			_CombinitionName = value;
		}
	}

	public bool RFIDProduct
	{
		get
		{
			return _RFIDProduct;
		}
		set
		{
			_RFIDProduct = value;
		}
	}

	public string HSCode
	{
		get
		{
			return _HSCode;
		}
		set
		{
			_HSCode = value;
		}
	}

	public bool Tax_at_Retail_Price
	{
		get
		{
			return _Tax_at_Retail_Price;
		}
		set
		{
			_Tax_at_Retail_Price = value;
		}
	}

	public bool NotForDiscount
	{
		get
		{
			return _NotForDiscount;
		}
		set
		{
			_NotForDiscount = value;
		}
	}

	public string CombinitionCode
	{
		get
		{
			return _CombinitionCode;
		}
		set
		{
		}
	}

	public string SizeName
	{
		get
		{
			return _SizeName;
		}
		set
		{
			_SizeName = value;
		}
	}

	public string SizeCode
	{
		get
		{
			return _SizeCode;
		}
		set
		{
			_SizeCode = value;
		}
	}

	public string LineItemName
	{
		get
		{
			return _LineItemName;
		}
		set
		{
			_LineItemName = value;
		}
	}

	public new string ProductName
	{
		get
		{
			return _ProductName;
		}
		set
		{
			_ProductName = value;
		}
	}

	public string ProductCode
	{
		get
		{
			return _ProductCode;
		}
		set
		{
			_ProductCode = value;
		}
	}

	public int ProductCombinitionID
	{
		get
		{
			return _ProductCombinitionID;
		}
		set
		{
			_ProductCombinitionID = value;
		}
	}

	public int CombinitionID
	{
		get
		{
			return _CombinitionID;
		}
		set
		{
			_CombinitionID = value;
		}
	}

	public int SizeID
	{
		get
		{
			return _SizeID;
		}
		set
		{
			_SizeID = value;
		}
	}

	public int ProductID
	{
		get
		{
			return _ProductID;
		}
		set
		{
			_ProductID = value;
		}
	}

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public double VAT
	{
		get
		{
			return _VAT;
		}
		set
		{
			_VAT = value;
		}
	}

	public bool IsNewRecord
	{
		get
		{
			return _IsNewRecord;
		}
		set
		{
			_IsNewRecord = value;
		}
	}

	public bool AllowHold
	{
		get
		{
			return _AllowHold;
		}
		set
		{
			_AllowHold = value;
		}
	}

	public bool ClearAfterSelection
	{
		get
		{
			return _ClearAfterSelection;
		}
		set
		{
			_ClearAfterSelection = value;
		}
	}

	public bool NewMode
	{
		get
		{
			return _NewMode;
		}
		set
		{
			_NewMode = value;
		}
	}

	public string OtherCode => _OtherCode;

	public bool IsUserDefine => _IsUserDefine;

	public double Qty => _Qty;

	public bool KeepFocus
	{
		get
		{
			return _KeepFocus;
		}
		set
		{
			_KeepFocus = value;
		}
	}

	public long LastSelectedSKUID => _LastSelectedSKUID;

	public bool CustomerBarCodeEnabled
	{
		get
		{
			return _CustomerBarCodeEnabled;
		}
		set
		{
			_CustomerBarCodeEnabled = value;
		}
	}

	public string WhereCriteria
	{
		set
		{
			_WhereCriteria = value;
		}
	}

	public Keys ProductTemplateKey
	{
		get
		{
			return _ProductTemplateKey;
		}
		set
		{
			_ProductTemplateKey = value;
		}
	}

	public Keys LastKeyPressed
	{
		get
		{
			return _LastKeyPressed;
		}
		set
		{
			_LastKeyPressed = value;
		}
	}

	public string LastSelectedLineItem
	{
		get
		{
			return _LastSelectedLineItem;
		}
		set
		{
			_LastSelectedLineItem = value;
		}
	}

	public double SessionQty
	{
		get
		{
			return _SessionQty;
		}
		set
		{
			_SessionQty = value;
		}
	}

	public bool UsingForSessions
	{
		get
		{
			return _UsingForSessions;
		}
		set
		{
			_UsingForSessions = value;
		}
	}

	public Keys WhichKeyPressed
	{
		get
		{
			return _WhichKeyPressed;
		}
		set
		{
			_WhichKeyPressed = value;
		}
	}

	public double VatValue
	{
		get
		{
			return _VatValue;
		}
		set
		{
			_VatValue = value;
		}
	}

	public string VatType
	{
		get
		{
			return _VatType;
		}
		set
		{
			_VatType = value;
		}
	}

	public Keys ProductHelpKeyWithAllLineItems
	{
		get
		{
			return _ProductHelpKeyWithAllLineItems;
		}
		set
		{
			_ProductHelpKeyWithAllLineItems = value;
			frm.ProductHelpKeyWithAllLineItems = value;
		}
	}

	public bool IsLoyaltyClubItem
	{
		get
		{
			return _IsLoyaltyClubItem;
		}
		set
		{
			_IsLoyaltyClubItem = value;
		}
	}

	public bool IsOneLoadLineItem
	{
		get
		{
			return _IsOneLoadLineItem;
		}
		set
		{
			_IsOneLoadLineItem = value;
		}
	}

	public ProductControl ProdControl
	{
		get
		{
			return _ProdControl;
		}
		set
		{
			_ProdControl = value;
		}
	}

	public bool IsWeightedBarcode
	{
		get
		{
			return _IsWeightedBarcode;
		}
		set
		{
			_IsWeightedBarcode = value;
		}
	}

	public string SupplierID
	{
		get
		{
			return _SupplierID;
		}
		set
		{
			_SupplierID = value;
		}
	}

	public string batchNo
	{
		get
		{
			return _BatchNo;
		}
		set
		{
			_BatchNo = value;
		}
	}

	public bool CompleteLengthWhenEmpty
	{
		get
		{
			return _CompleteLengthWhenEmpty;
		}
		set
		{
			_CompleteLengthWhenEmpty = value;
		}
	}

	public Keys SKUHelpKeyWithNestedBarcodes
	{
		get
		{
			return _SKUHelpKeyWithNestedBarcodes;
		}
		set
		{
			_SKUHelpKeyWithNestedBarcodes = value;
			frm.SKUListWithNestedBarcodes = value;
		}
	}

	public long NestedBarcodeID
	{
		get
		{
			return _NestedBarcodeID;
		}
		set
		{
			_NestedBarcodeID = value;
		}
	}

	public bool IsNestedBarcode
	{
		get
		{
			return _IsNestedBarcode;
		}
		set
		{
			_IsNestedBarcode = value;
		}
	}

	public double NestedBarcodePackQty
	{
		get
		{
			return _NestedBarcodePackQty;
		}
		set
		{
			_NestedBarcodePackQty = value;
		}
	}

	public string Unit
	{
		get
		{
			return _Unit;
		}
		set
		{
			_Unit = value;
		}
	}

	public double ConFactor
	{
		get
		{
			return _ConFactor;
		}
		set
		{
			if (value <= 0.0)
			{
				_ConFactor = 1.0;
			}
			else
			{
				_ConFactor = value;
			}
		}
	}

	public string BarcodeType
	{
		get
		{
			return _BarcodeType;
		}
		set
		{
			_BarcodeType = value;
		}
	}

	public bool EnableProductCodeSecurity
	{
		get
		{
			return _EnableProductCodeSecurity;
		}
		set
		{
			_EnableProductCodeSecurity = value;
		}
	}

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
		}
	}

	public bool EnableMissedSale
	{
		get
		{
			return _EnableMissedSale;
		}
		set
		{
			_EnableMissedSale = value;
		}
	}

	[method: DebuggerNonUserCode]
	public new event KeyDownEventHandler KeyDown;

	[method: DebuggerNonUserCode]
	public event Product GetProduct;

	[method: DebuggerNonUserCode]
	public event Product GetMissedSaleProduct;

	public uiCtrlProductCode()
	{
		__ENCAddToList(this);
		ctr = 0;
		frm = new frmProductCodeHelp();
		frmTemp = new frmProductTemplateHelp();
		_ProductCodeSecurityFlag = true;
		_ProductCodeSecurityTimeSpanned = new Stopwatch();
		_ProductCodeSecurityTimeOut = 60L;
		_EnableProductCodeSecurity = false;
		_keyNo = 1;
		_ScanningMode = BarCodeStyles.StandardBarCode;
		_AllowiWeightBarCodeScanning = false;
		_RFIDWhere = false;
		_RFIDScanned = true;
		_RRP = 0.0;
		_ApplyLineItemFilter = false;
		_Text = string.Empty;
		_EditMask = string.Empty;
		_Tag = string.Empty;
		_ProductHelpKey = Keys.None;
		_Stock = 0.0;
		_CostPrice = 0.0;
		_Price = 0.0;
		_CombinitionName = string.Empty;
		_RFIDProduct = false;
		_HSCode = "";
		_Tax_at_Retail_Price = false;
		_NotForDiscount = false;
		_CombinitionCode = string.Empty;
		_SizeName = string.Empty;
		_SizeCode = string.Empty;
		_LineItemName = string.Empty;
		_ProductName = string.Empty;
		_ProductCode = string.Empty;
		_ProductCombinitionID = 0;
		_CombinitionID = 0;
		_SizeID = 0;
		_ProductID = 0;
		_ProductItemID = 0;
		_LineItemID = 0;
		_VAT = 0.0;
		_IsNewRecord = false;
		_AllowHold = false;
		_ClearAfterSelection = true;
		_NewMode = false;
		_IsUserDefine = false;
		_KeepFocus = true;
		_LastSelectedSKUID = 0L;
		_CustomerBarCodeEnabled = false;
		_WhereCriteria = "";
		_SessionQty = 0.0;
		_UsingForSessions = false;
		_VatValue = 0.0;
		_VatType = string.Empty;
		_ProductHelpKeyWithAllLineItems = Keys.None;
		_IsWeightedBarcode = false;
		_SupplierID = string.Empty;
		_BatchNo = string.Empty;
		_CompleteLengthWhenEmpty = true;
		_SKUHelpKeyWithNestedBarcodes = Keys.None;
		_NestedBarcodeID = 0L;
		_IsNestedBarcode = false;
		_NestedBarcodePackQty = 0.0;
		_Unit = string.Empty;
		_ConFactor = 0.0;
		_BarcodeType = string.Empty;
		_Remarks = string.Empty;
		_EnableMissedSale = false;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlProductCode));
		this.txtProductCode = new System.Windows.Forms.MaskedTextBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.ProductCodeSecurityTimer = new System.Windows.Forms.Timer(this.components);
		this.SuspendLayout();
		this.txtProductCode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtProductCode;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		maskedTextBox.Location = location;
		this.txtProductCode.Name = "txtProductCode";
		this.txtProductCode.PromptChar = ' ';
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtProductCode;
		System.Drawing.Size size = new System.Drawing.Size(143, 20);
		maskedTextBox2.Size = size;
		this.txtProductCode.TabIndex = 12;
		this.btnHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnHelp.ImageKey = "Help.ico";
		this.btnHelp.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnHelp;
		location = new System.Drawing.Point(143, 0);
		button.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button2 = this.btnHelp;
		size = new System.Drawing.Size(20, 20);
		button2.Size = size;
		this.btnHelp.TabIndex = 11;
		this.btnHelp.TabStop = false;
		this.btnHelp.Tag = "HideText";
		this.btnHelp.Text = " F";
		this.btnHelp.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList1.Images.SetKeyName(1, "Help.ico");
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.Controls.Add(this.txtProductCode);
		this.Controls.Add(this.btnHelp);
		this.Name = "uiCtrlProductCode";
		size = new System.Drawing.Size(163, 20);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ShowHelp(Keys PressedKey)
	{
		checked
		{
			if (!_EnableProductCodeSecurity)
			{
				if (!Information.IsNothing(_FilterByLineItemCombo) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_LastSelectedLineItem, _FilterByLineItemCombo.Text, TextCompare: false) != 0)
				{
					_LastSelectedLineItem = _FilterByLineItemCombo.Text;
					frm.SelectedLineItemChanged = true;
				}
				if ((PressedKey != SKUHelpKeyWithPackQty) & (PressedKey != ProductHelpKey) & (PressedKey != SKUHelpKey) & (PressedKey != SKUShopWiseHelpKey) & (PressedKey != SKUShopWiseHelpKeyWithQty) & (PressedKey != ProductTemplateKey) & (PressedKey != ProductHelpKeyWithAllLineItems) & (PressedKey != ProductHelpKeyWithAttributes) & (PressedKey != SKUHelpKeyWithNestedBarcodes))
				{
					return;
				}
				frm.WhichKeyPressed = PressedKey;
				WhichKeyPressed = PressedKey;
				frm.LastSelectedSKUID = _LastSelectedSKUID;
				frm.WhereCriteria = _WhereCriteria;
				frm.RFIDWhere = _RFIDWhere;
				frm.RFIDScanned = _RFIDScanned;
				frm.RRP = _RRP;
				frm.ShowInTaskbar = false;
				if (PressedKey == ProductTemplateKey)
				{
					DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue)));
					if (filterDataFromDataTable.Count > 0)
					{
						if (Convert.ToBoolean(RuntimeHelpers.GetObjectValue(filterDataFromDataTable.ToTable().Rows[0]["With Size color"])))
						{
							txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(blnGetProductCodeOnly: true);
						}
						else
						{
							txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
						}
					}
					else
					{
						txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(blnGetProductCodeOnly: true);
					}
					int productCodeTemplateCount = new ProductDAL().GetProductCodeTemplateCount((int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", _FilterByLineItemCombo.SelectedValue))));
					if (productCodeTemplateCount == 1)
					{
						string productCodeTemplateCode = new ProductDAL().GetProductCodeTemplateCode(Conversions.ToInteger(_FilterByLineItemCombo.SelectedValue));
						string nextProductNo = new ProductDAL().GetNextProductNo(productCodeTemplateCode);
						txtProductCode.Text = nextProductNo;
						Text = nextProductNo;
						GetProduct?.Invoke(this);
						return;
					}
					frmTemp.FilterByLineItemCombo = _FilterByLineItemCombo;
					frmTemp.ShowDialog();
					Application.DoEvents();
					if (frmTemp.Tag != null)
					{
						_ProductCode = ((GridEXRow)frmTemp.Tag).Cells[2].Text;
						_LineItemID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frmTemp.Tag).Cells[1].Text));
						string nextProductNo2 = new ProductDAL().GetNextProductNo(_ProductCode);
						txtProductCode.Text = nextProductNo2;
						Text = nextProductNo2;
						GetProduct?.Invoke(this);
					}
				}
				else
				{
					if (AllowHold)
					{
						_LastKeyPressed = WhichKeyPressed;
					}
					frm.LastKeyPressed = _LastKeyPressed;
					_LastKeyPressed = PressedKey;
					frm.ProductSelected -= ProductSelected;
					frm.ProductSelected += ProductSelected;
					frm.MissedSaleProductSelected -= MissedSaleProductSelected;
					frm.MissedSaleProductSelected += MissedSaleProductSelected;
					if (frm.WhichKeyPressed == Keys.F4)
					{
						frm.Width = 850;
						frm.Height = 541;
					}
					else
					{
						frm.Width = 741;
						frm.Height = 541;
					}
					if (frm.RightToLeft == RightToLeft.No)
					{
						ModUtlGlobalFunctions.ApplyStyleSheet(frm, frm.Name);
					}
					else if (frm.RightToLeft != ModUtlVariables.gEnumIsRightToLeft)
					{
						ModUtlGlobalFunctions.ApplyStyleSheet(frm, frm.Name);
					}
					frm.EnableMissedSale = EnableMissedSale;
					frm.ShowDialog();
					Application.DoEvents();
				}
			}
			else if ((PressedKey == Keys.F1) | (PressedKey == Keys.F4) | (PressedKey == Keys.F5) | (PressedKey == Keys.F6))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdManualRights"));
			}
		}
	}

	private void SetSelectedProductInfo()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				DataView dataView = new DataView();
				if (Information.IsDBNull(txtProductCode.Text) || ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductCode.Text.Replace("-", "").Trim(), "", TextCompare: false) == 0) & !_IsNewRecord))
				{
					return;
				}
				string text = "";
				bool flag;
				if (ProductHelpKey != Keys.None)
				{
					txtProductCode.Text = txtProductCode.Text.Replace(" ", "").Trim();
					if (!Information.IsNothing(_FilterByLineItemCombo))
					{
						DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue)));
						flag = Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size color"]);
						filterDataFromDataTable = null;
						if (flag)
						{
							txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
						}
						else if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
						{
							txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
						}
					}
				}
				string[] array = txtProductCode.Text.ToString().Split('=');
				text = $"[Product Code] = '{RuntimeHelpers.GetObjectValue(Interaction.IIf(array.Length > 1, array[0].ToString().Trim(), txtProductCode.Text.Trim()))}'";
				if (RFIDWhere)
				{
					text = ((Strings.Len(text.ToString()) <= 0) ? " RFIDProduct = 1 " : (text + " And RFIDProduct = 1 "));
				}
				dataTable = ((ProductHelpKey != Keys.None) ? ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]) : ((SKUHelpKeyWithNestedBarcodes == Keys.None) ? ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]) : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUListWithNestedBarcodes.ToString()])));
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, text);
				bool flag2 = false;
				string strSql = "Select isnull(RFIDShop,0) RFIDShop from tblDefShops where shop_id =" + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + "";
				DataRow dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					flag2 = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(dataRow["RFIDShop"]));
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("RFIDEnabled").Trim().ToUpper(), "TRUE", TextCompare: false) == 0 && !RFIDWhere && flag2 && !RFIDScanned) ? true : false) && dataView.ToTable().Rows.Count > 0 && Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataView[0][35])), false, RuntimeHelpers.GetObjectValue(dataView[0][35]))))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRFIDProductsNotAllowed"));
					txtProductCode.Text = string.Empty;
					return;
				}
				try
				{
					_CustomerBarCodeEnabled = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled"));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					_CustomerBarCodeEnabled = false;
					ProjectData.ClearProjectError();
				}
				if (((_CustomerBarCodeEnabled && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductCode.Text, string.Empty, TextCompare: false) != 0) ? true : false) && dataView.Count == 0)
				{
					string recordFilterCriteria = "[Customer SKU Code]  = '" + txtProductCode.Text + "' OR [Customer SKU Code 2]  = '" + txtProductCode.Text + "' OR [Customer SKU Code 3]  = '" + txtProductCode.Text + "' OR [Customer SKU Code 4]  = '" + txtProductCode.Text + "' OR [Customer SKU Code 5]  = '" + txtProductCode.Text + "'  ";
					dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, recordFilterCriteria);
				}
				if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductCode.Text, string.Empty, TextCompare: false) != 0 && dataView.Count == 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Serialized_Inventory").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					int num = 0;
					int num2 = 0;
					int num3 = 0;
					string commandText = "select SerializedItemID, ProductItemID from tblserializedInventory where SerialNumber ='" + txtProductCode.Text + "'";
					using (SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null))
					{
						if (sqlDataReader.HasRows)
						{
							sqlDataReader.Read();
							num = Conversions.ToInteger(sqlDataReader["ProductItemID"]);
							num2 = Conversions.ToInteger(sqlDataReader["SerializedItemID"]);
						}
					}
					dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[" + dataView.Table.Columns[1].ColumnName + "] = " + Conversions.ToString(num));
					if (dataView.Count != 0)
					{
						_BarcodeType = "Serialized";
						_NestedBarcodeID = num2;
						_BatchNo = txtProductCode.Text;
					}
				}
				if (dataView.Count == 0)
				{
					if (!_IsNewRecord)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidProductDef") + "\r\nProduct [  " + txtProductCode.Text + " ] not Found for Following Reasons\r\n\r\n1. Product not Defined.\r\n\r\n2. Product Retail's Price not Defined.\r\n\r\n3. Product Retail's Price not Defined in given Date \r\n\r\n4. Product Size and Color not Defined.\r\n\r\n5. Product might be deactive, on Set product status screen.\r\n\r\n6. Product having serial no [ " + txtProductCode.Text + " ] has been sold.");
						txtProductCode.Text = "";
					}
					else
					{
						Text = txtProductCode.Text;
						GetProduct?.Invoke(this);
					}
					if (_KeepFocus)
					{
						txtProductCode.Focus();
					}
				}
				else
				{
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ByPassPriceCollection").ToUpper(), "TRUE", TextCompare: false) == 0 && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataView[0]["Product Item ID"]))) ? true : false)
					{
						ProductDAL productDAL = new ProductDAL();
						int criteria = (((SKUHelpKeyWithNestedBarcodes == Keys.None || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataView[0][28], 0, TextCompare: false)) && 0 == 0) ? 1 : 4);
						DateTime? dtDateForRetailPrice = default(DateTime?);
						DataTable productHelpList_OnlyRate = productDAL.GetProductHelpList_OnlyRate(unchecked((global::Utility.Utility.EnumProductHelpFor)criteria), dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), "", Conversions.ToInteger(dataView[0]["Product Item ID"]), Conversions.ToInteger(dataView[0][28]));
						if (productHelpList_OnlyRate != null && productHelpList_OnlyRate.Rows.Count > 0)
						{
							dataView[0]["Price"] = RuntimeHelpers.GetObjectValue(productHelpList_OnlyRate.Rows[0]["Price"]);
						}
					}
					if (dataView.Table.Columns.Contains("NestedBarcodeID"))
					{
						dataView.Sort = "NestedBarcodeID";
					}
					_Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][6]));
					_LineItemID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][0])));
					_ProductItemID = (int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1]))))));
					_ProductID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][2])));
					_SizeID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][3])));
					_CombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][4])));
					_ProductCombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][5])));
					_ProductCode = _Text;
					_ProductName = Conversions.ToString(dataView[0][7]);
					_LineItemName = dataView[0][8].ToString();
					_SizeCode = dataView[0][9].ToString();
					_SizeName = dataView[0][10].ToString();
					_CombinitionCode = dataView[0][11].ToString();
					_CombinitionName = dataView[0][12].ToString();
					_Price = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][13]));
					_CostPrice = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][14]));
					_Stock = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][15]));
					_VAT = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][16]));
					_OtherCode = Conversions.ToString(dataView[0][17]);
					_IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][18]), "", TextCompare: false), false, RuntimeHelpers.GetObjectValue(dataView[0][18])));
					_Qty = Conversions.ToDouble(Interaction.IIf(Conversion.Val(frm.Qty) == 0.0, 1, frm.Qty));
					if (array.Length > 1)
					{
						_SupplierID = array[1].ToString();
					}
					if (array.Length > 2)
					{
						_BatchNo = array[2].ToString();
					}
					_VatType = Conversions.ToString(dataView[0][22]);
					double.TryParse(dataView[0][21].ToString(), out _VatValue);
					_IsLoyaltyClubItem = Conversions.ToBoolean(dataView[0][24]);
					_IsOneLoadLineItem = Conversions.ToBoolean(dataView[0][25]);
					_IsNestedBarcode = Conversions.ToBoolean(dataView[0][27]);
					if (_IsNestedBarcode)
					{
						_NestedBarcodeID = Conversions.ToLong(dataView[0][28]);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_BarcodeType, "Serialized", TextCompare: false) != 0)
					{
						_NestedBarcodeID = 0L;
					}
					_Unit = Conversions.ToString(dataView[0][26]);
					try
					{
						_NestedBarcodePackQty = Conversions.ToDouble(dataView[0]["Pack Qty"]);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						_NestedBarcodePackQty = 0.0;
						ProjectData.ClearProjectError();
					}
					_ConFactor = Conversions.ToDouble(dataView[0][33]);
					try
					{
						_RFIDProduct = Conversions.ToBoolean(dataView[0][35]);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						_RFIDProduct = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						_HSCode = Conversions.ToString(dataView[0][36]);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						_HSCode = "";
						ProjectData.ClearProjectError();
					}
					try
					{
						_Tax_at_Retail_Price = Conversions.ToBoolean(dataView[0]["Tax_at_Retail_Price"]);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage("Error While Fetching Tax_at_Retail_Price : 1");
						ProjectData.ClearProjectError();
					}
					try
					{
						_NotForDiscount = Conversions.ToBoolean(dataView[0]["NotForDiscount"]);
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						_NotForDiscount = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						_RRP = Conversions.ToDouble(dataView[0][37]);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						_RRP = 0.0;
						ProjectData.ClearProjectError();
					}
					ProductControl productControl = new ProductControl();
					productControl.Unit = Conversions.ToString(dataView[0][26]);
					productControl.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][6]));
					productControl.LineItemID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][0])));
					productControl.ProductItemID = (int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1]))))));
					productControl.ProductID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][2])));
					productControl.SizeID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][3])));
					productControl.CombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][4])));
					productControl.ProductCombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][5])));
					productControl.ProductCode = productControl.Text;
					productControl.ProductName = Conversions.ToString(dataView[0][7]);
					productControl.LineItemName = dataView[0][8].ToString();
					productControl.SizeCode = dataView[0][9].ToString();
					productControl.SizeName = dataView[0][10].ToString();
					productControl.CombinitionCode = dataView[0][11].ToString();
					productControl.CombinitionName = dataView[0][12].ToString();
					productControl.Price = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][13]));
					productControl.CostPrice = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][14]));
					productControl.Stock = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][15]));
					productControl.VAT = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][16]));
					productControl.OtherCode = Conversions.ToString(dataView[0][17]);
					productControl.IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][18]), "", TextCompare: false), false, RuntimeHelpers.GetObjectValue(dataView[0][18])));
					productControl.Qty = Conversions.ToDouble(Interaction.IIf(Conversion.Val(frm.Qty) == 0.0, 1, frm.Qty));
					productControl.VatType = Conversions.ToString(dataView[0][22]);
					string s = dataView[0][21].ToString();
					ProductControl productControl2 = productControl;
					double result = productControl2.VatValue;
					double.TryParse(s, out result);
					productControl2.VatValue = result;
					productControl.IsLoyaltyClubItem = Conversions.ToBoolean(dataView[0][24]);
					productControl.IsOneLoadLineItem = Conversions.ToBoolean(dataView[0][25]);
					productControl.WhichKeyPressed = _WhichKeyPressed;
					if (array.Length > 1)
					{
						productControl.SupplierID = array[1].ToString();
					}
					if (array.Length > 2)
					{
						productControl.batchNo = array[2].ToString();
					}
					productControl.IsNestedBarcode = _IsNestedBarcode;
					productControl.NestedBarcodeID = _NestedBarcodeID;
					productControl.NestedBarcodePackQty = _NestedBarcodePackQty;
					productControl.ConFactor = _ConFactor;
					productControl.BarcodeType = _BarcodeType;
					productControl.batchNo = _BatchNo;
					try
					{
						productControl.RFIDProduct = Conversions.ToBoolean(dataView[0][35]);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						_RFIDProduct = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.HSCode = Conversions.ToString(dataView[0][36]);
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						productControl.HSCode = "";
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.Tax_at_Retail_Price = Conversions.ToBoolean(dataView[0]["Tax_at_Retail_Price"]);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowErrorMessage("Error While Fetching Tax_at_Retail_Price : 2");
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.NotForDiscount = Conversions.ToBoolean(dataView[0]["NotForDiscount"]);
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						productControl.NotForDiscount = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.RRP = Conversions.ToDouble(dataView[0][37]);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						productControl.RRP = 0.0;
						ProjectData.ClearProjectError();
					}
					ProdControl = productControl;
					txtProductCode.Validating -= txtProductCode_Validating;
					GetProduct?.Invoke(this);
					txtProductCode.Validating += txtProductCode_Validating;
					_BarcodeType = string.Empty;
					_NestedBarcodeID = 0L;
					_BatchNo = string.Empty;
				}
				if ((!_IsNewRecord && ClearAfterSelection) ? true : false)
				{
					txtProductCode.Mask = "";
					txtProductCode.Text = "";
				}
				flag = false;
				if (ProductHelpKey != Keys.None)
				{
					txtProductCode.Text = txtProductCode.Text.Replace(" ", "").Trim();
					if (!Information.IsNothing(_FilterByLineItemCombo))
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue)));
						flag = Conversions.ToBoolean(filterDataFromDataTable2.ToTable().Rows[0]["With Size color"]);
						filterDataFromDataTable2 = null;
						if (CompleteLengthWhenEmpty)
						{
							if (flag)
							{
								txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
							}
							else if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
							{
								txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
							}
						}
					}
				}
				if (ProductHelpKey != Keys.None)
				{
					txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(flag);
				}
				else if ((SKUHelpKey != Keys.None) | (SKUShopWiseHelpKey != Keys.None))
				{
					txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(flag);
				}
			}
			catch (Exception ex25)
			{
				ProjectData.SetProjectError(ex25);
				Exception ex26 = ex25;
				ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void SetWeightBarcodeProductInfo(string CompletedScannedBarCode)
	{
		checked
		{
			try
			{
				string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("weight_barcode_pattern");
				string[] array = Strings.Split(systemConfigurationValue, "|");
				int num = Conversions.ToInteger(array[0]);
				string text = array[1];
				string text2 = array[2];
				string text3 = array[3];
				string[] array2 = default(string[]);
				if (text.Length > 0)
				{
					array2 = Strings.Split(text, "-");
				}
				string[] array3 = default(string[]);
				if (text2.Length > 0)
				{
					array3 = Strings.Split(text2, "-");
				}
				string[] array4 = default(string[]);
				if (text3.Length > 0)
				{
					array4 = Strings.Split(text3, "-");
				}
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 1.0;
				num4 = Conversions.ToDouble(Interaction.IIf(Conversion.Val(array[4].ToString()) == 0.0, 1, Conversion.Val(array[4].ToString())));
				string arg = Strings.Mid(CompletedScannedBarCode, (int)Math.Round(Conversion.Val(array2[0])), (int)Math.Round(Conversion.Val(array2[1]) - Conversion.Val(array2[0]) + 1.0));
				if (array3 != null)
				{
					num3 = Conversion.Val(Strings.Mid(CompletedScannedBarCode, (int)Math.Round(Conversion.Val(array3[0])), (int)Math.Round(Conversion.Val(array3[1]) - Conversion.Val(array3[0]) + 1.0)));
					num3 /= num4;
				}
				if (array4 != null)
				{
					num2 = Conversion.Val(Strings.Mid(CompletedScannedBarCode, (int)Math.Round(Conversion.Val(array4[0])), (int)Math.Round(Conversion.Val(array4[1]) - Conversion.Val(array4[0]) + 1.0)));
				}
				DataTable dataTable = new DataTable();
				DataView dataView = new DataView();
				if (Information.IsDBNull(txtProductCode.Text) || ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtProductCode.Text.Replace("-", "").Trim(), "", TextCompare: false) == 0) & !_IsNewRecord))
				{
					return;
				}
				string text4 = "";
				text4 = $"[Product Code] = '{arg}'";
				dataTable = ((ProductHelpKey == Keys.None) ? ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSKUList.ToString()]) : ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]));
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, text4);
				if (dataView.Count > 0)
				{
					_Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][6]));
					_LineItemID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][0])));
					_ProductItemID = (int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1]))))));
					_ProductID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][2])));
					_SizeID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][3])));
					_CombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][4])));
					_ProductCombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][5])));
					_ProductCode = _Text;
					_ProductName = Conversions.ToString(dataView[0][7]);
					_LineItemName = dataView[0][8].ToString();
					_SizeCode = dataView[0][9].ToString();
					_SizeName = dataView[0][10].ToString();
					_CombinitionCode = dataView[0][11].ToString();
					_CombinitionName = dataView[0][12].ToString();
					_HSCode = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][36])).ToString();
					try
					{
						_Tax_at_Retail_Price = Conversions.ToBoolean(dataView[0]["Tax_at_Retail_Price"]);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage("Error While Fetching Tax_at_Retail_Price : 3");
						ProjectData.ClearProjectError();
					}
					try
					{
						_NotForDiscount = Conversions.ToBoolean(dataView[0]["NotForDiscount"]);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						_NotForDiscount = false;
						ProjectData.ClearProjectError();
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ByPassPriceCollection").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						ProductDAL productDAL = new ProductDAL();
						int criteria = (((SKUHelpKeyWithNestedBarcodes == Keys.None || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(dataView[0][28], 0, TextCompare: false)) && 0 == 0) ? 1 : 4);
						DateTime? dtDateForRetailPrice = default(DateTime?);
						DataTable productHelpList_OnlyRate = productDAL.GetProductHelpList_OnlyRate(unchecked((global::Utility.Utility.EnumProductHelpFor)criteria), dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), "", _ProductItemID, Conversions.ToInteger(dataView[0][28]));
						if (productHelpList_OnlyRate != null && productHelpList_OnlyRate.Rows.Count > 0)
						{
							_Price = Conversions.ToDouble(productHelpList_OnlyRate.Rows[0]["Price"]);
						}
					}
					else
					{
						_Price = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][13]));
					}
					_CostPrice = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][14]));
					_Stock = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][15]));
					_VAT = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][16]));
					_OtherCode = Conversions.ToString(dataView[0][17]);
					_IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][18]), "", TextCompare: false), false, RuntimeHelpers.GetObjectValue(dataView[0][18])));
					_Qty = frm.Qty;
					_VatType = Conversions.ToString(dataView[0][22]);
					if (Conversion.Val(num2) != 0.0)
					{
						_Price = Conversion.Val(num2);
					}
					if (Conversion.Val(num3) != 0.0)
					{
						_Qty = Conversion.Val(num3);
					}
					ProductControl productControl = new ProductControl();
					productControl.Unit = Conversions.ToString(dataView[0][26]);
					productControl.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][6]));
					productControl.LineItemID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][0])));
					productControl.ProductItemID = (int)Math.Round(Conversion.Val("" + Conversions.ToString(Convert.ToInt32(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][1]))))));
					productControl.ProductID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][2])));
					productControl.SizeID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][3])));
					productControl.CombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][4])));
					productControl.ProductCombinitionID = (int)Math.Round(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][5])));
					productControl.ProductCode = productControl.Text;
					productControl.ProductName = Conversions.ToString(dataView[0][7]);
					productControl.LineItemName = dataView[0][8].ToString();
					productControl.SizeCode = dataView[0][9].ToString();
					productControl.SizeName = dataView[0][10].ToString();
					productControl.CombinitionCode = dataView[0][11].ToString();
					productControl.CombinitionName = dataView[0][12].ToString();
					productControl.Price = _Price;
					productControl.CostPrice = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][14]));
					productControl.Stock = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][15]));
					productControl.VAT = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][16]));
					productControl.VatType = Conversions.ToString(dataView[0][22]);
					productControl.OtherCode = Conversions.ToString(dataView[0][17]);
					productControl.IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("", dataView[0][18]), "", TextCompare: false), false, RuntimeHelpers.GetObjectValue(dataView[0][18])));
					productControl.Qty = frm.Qty;
					if (Conversion.Val(num2) != 0.0)
					{
						productControl.Price = Conversion.Val(num2);
					}
					if (Conversion.Val(num3) != 0.0)
					{
						productControl.Qty = Conversion.Val(num3);
					}
					productControl.WhichKeyPressed = _WhichKeyPressed;
					productControl.IsWeightedBarcode = _IsWeightedBarcode;
					ProdControl = productControl;
					GetProduct?.Invoke(this);
				}
				txtProductCode.Text = "";
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void txtProductCode_Click(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_GotFocus(object sender, EventArgs e)
	{
		try
		{
			txtProductCode.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			ctr = 0;
			if (_ProductCodeSecurityFlag)
			{
				e.Handled = false;
				if (_ScanningMode != BarCodeStyles.WeightBarCode && _ScanningMode == BarCodeStyles.StandardBarCode && !((Strings.Asc(e.KeyChar) >= 45) | ((Strings.Asc(e.KeyChar) >= 97) & (Strings.Asc(e.KeyChar) <= 122)) | ((Strings.Asc(e.KeyChar) >= 64) & (Strings.Asc(e.KeyChar) <= 90))) && !(((Strings.Asc(e.KeyChar) >= 47) & (Strings.Asc(e.KeyChar) <= 58)) | (Strings.Asc(e.KeyChar) <= 8)))
				{
					e.KeyChar = '\0';
				}
			}
			else
			{
				e.Handled = true;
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

	private void txtProductCode_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			checked
			{
				ctr++;
				if (ctr > 100)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Either product code is invalid or product code is matched with weighted barcode pattern.");
					txtProductCode.Text = "";
					ctr = 0;
					return;
				}
				if (_AllowiWeightBarCodeScanning && e.KeyCode == Keys.F8)
				{
					string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("weight_barcode_pattern");
					string[] array = Strings.Split(systemConfigurationValue, "|");
					int count = Conversions.ToInteger(array[0]);
					if (_ScanningMode == BarCodeStyles.StandardBarCode)
					{
						_ScanningMode = BarCodeStyles.WeightBarCode;
						txtProductCode.BackColor = Color.LightBlue;
						txtProductCode.Mask = "" + new string('&', count);
					}
					else if (_ScanningMode == BarCodeStyles.WeightBarCode)
					{
						_ScanningMode = BarCodeStyles.StandardBarCode;
						txtProductCode.BackColor = Color.White;
						txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask();
					}
					return;
				}
			}
			if (e.KeyCode == Keys.Return)
			{
				if ((((_ScanningMode == BarCodeStyles.WeightBarCode) ? 1u : 0u) | (uint)((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("WeightedBarcodePrefix"), "", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("weight_barcode_pattern"), "", TextCompare: false) != 0 && txtProductCode.Text.StartsWith(global::Utility.Utility.GetSystemConfigurationValue("WeightedBarcodePrefix"))) ? 1 : 0)) != 0)
				{
					_IsWeightedBarcode = true;
					string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("weight_barcode_pattern");
					string[] array2 = Strings.Split(systemConfigurationValue2, "|");
					int num = Conversions.ToInteger(array2[0]);
					if (!((txtProductCode.Text.Trim().Length > 0) & (num != txtProductCode.Text.Trim().Length)))
					{
						SetWeightBarcodeProductInfo(txtProductCode.Text);
						txtProductCode.SelectAll();
						KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
						return;
					}
					if (Conversions.ToDouble(global::Utility.Utility.GetSystemConfigurationValue("Defualt_Scanning_Mode")) != 1.0)
					{
						SetWeightBarcodeProductInfo(txtProductCode.Text);
						txtProductCode.SelectAll();
						KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
						return;
					}
					KeyEventArgs e2 = new KeyEventArgs(Keys.F8);
					txtProductCode_KeyUp(txtProductCode, e2);
					e2 = null;
					KeyEventArgs e3 = new KeyEventArgs(Keys.Return);
					txtProductCode_KeyUp(txtProductCode, e3);
					e3 = null;
				}
				else if (_ScanningMode == BarCodeStyles.StandardBarCode)
				{
					SetSelectedProductInfo();
					txtProductCode.SelectAll();
					KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
					return;
				}
			}
			KeyDown?.Invoke(RuntimeHelpers.GetObjectValue(sender), e);
			if (_ScanningMode == BarCodeStyles.StandardBarCode)
			{
				ShowHelp(e.KeyCode);
				_WhichKeyPressed = Keys.None;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			_ScanningMode = BarCodeStyles.StandardBarCode;
			KeyEventArgs e4 = new KeyEventArgs(Keys.Return);
			txtProductCode_KeyUp(txtProductCode, e4);
			e4 = null;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_Resize(object sender, EventArgs e)
	{
		Height = txtProductCode.Size.Height;
	}

	private void txtProductCode_Validated(object sender, EventArgs e)
	{
	}

	public void txtProductCode_Validating(object sender, CancelEventArgs e)
	{
		try
		{
			if (!((Text.Trim().Length > 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Text.Trim(), txtProductCode.Text.Trim(), TextCompare: false) == 0)))
			{
				SetSelectedProductInfo();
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
			if (!_EnableProductCodeSecurity)
			{
				if (ProductHelpKey != Keys.None)
				{
					ShowHelp(_ProductHelpKey);
				}
				else
				{
					ShowHelp((Keys)Conversions.ToInteger(Interaction.IIf(_SKUHelpKeyWithNestedBarcodes != Keys.None, _SKUHelpKeyWithNestedBarcodes, _SKUHelpKey)));
				}
				_WhichKeyPressed = Keys.None;
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrdManualRights"));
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

	private void ProductSelected(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (frm.Tag != null)
				{
					txtProductCode.Mask = "";
					txtProductCode.Text = ((GridEXRow)frm.Tag).Cells[6].Text;
					_Text = txtProductCode.Text;
					_Unit = ((GridEXRow)frm.Tag).Cells[26].Text;
					_LineItemID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[0].Text));
					_ProductItemID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[1].Text));
					_ProductID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[2].Text));
					_SizeID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[3].Text));
					_CombinitionID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[4].Text));
					_ProductCombinitionID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[5].Text));
					_ProductCode = txtProductCode.Text;
					_ProductName = ((GridEXRow)frm.Tag).Cells[7].Text;
					_LineItemName = ((GridEXRow)frm.Tag).Cells[8].Text;
					_SizeCode = ((GridEXRow)frm.Tag).Cells[9].Text;
					_SizeName = ((GridEXRow)frm.Tag).Cells[10].Text;
					_CombinitionCode = ((GridEXRow)frm.Tag).Cells[11].Text;
					_CombinitionName = ((GridEXRow)frm.Tag).Cells[12].Text;
					try
					{
						_RFIDProduct = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[35].Text);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						_RFIDProduct = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						_HSCode = ((GridEXRow)frm.Tag).Cells[36].Text;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						_HSCode = "";
						ProjectData.ClearProjectError();
					}
					try
					{
						_Tax_at_Retail_Price = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells["Tax_at_Retail_Price"].Text);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage("Error While Fetching Tax_at_Retail_Price : 4");
						ProjectData.ClearProjectError();
					}
					try
					{
						_NotForDiscount = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells["NotForDiscount"].Text);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						_NotForDiscount = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						_RRP = Conversions.ToDouble(((GridEXRow)frm.Tag).Cells[37].Text);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						_RRP = 0.0;
						ProjectData.ClearProjectError();
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ByPassPriceCollection").ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						ProductDAL productDAL = new ProductDAL();
						int criteria = (((SKUHelpKeyWithNestedBarcodes == Keys.None || !(Conversions.ToDouble(((GridEXRow)frm.Tag).Cells[28].Text) > 0.0)) && 0 == 0) ? 1 : 4);
						DateTime? dtDateForRetailPrice = default(DateTime?);
						DataTable productHelpList_OnlyRate = productDAL.GetProductHelpList_OnlyRate(unchecked((global::Utility.Utility.EnumProductHelpFor)criteria), dtDateForRetailPrice, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, ModUtlVariables.gObjUserInfo.GroupInfo.GroupType.ToString(), "", _ProductItemID, Conversions.ToInteger(((GridEXRow)frm.Tag).Cells[28].Text));
						if (productHelpList_OnlyRate != null && productHelpList_OnlyRate.Rows.Count > 0)
						{
							_Price = Conversions.ToDouble(productHelpList_OnlyRate.Rows[0]["Price"]);
						}
					}
					else
					{
						_Price = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[13].Text, ",", ""));
					}
					_CostPrice = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[14].Text, ",", ""));
					_Stock = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[15].Text, ",", ""));
					_VAT = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[16].Text, ",", ""));
					_OtherCode = ((GridEXRow)frm.Tag).Cells[17].Text;
					_IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString("" + ((GridEXRow)frm.Tag).Cells[18].Text, "", TextCompare: false) == 0, false, ((GridEXRow)frm.Tag).Cells[18].Text));
					_Qty = frm.Qty;
					_LastSelectedSKUID = frm.LastSelectedSKUID;
					try
					{
						_VatValue = Conversions.ToDouble(((GridEXRow)frm.Tag).Cells[21].Text);
						_VatType = ((GridEXRow)frm.Tag).Cells[22].Text;
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						_VatValue = 0.0;
						_VatType = "Value";
						ProjectData.ClearProjectError();
					}
					_IsLoyaltyClubItem = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[24].Text);
					try
					{
						_IsOneLoadLineItem = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[25].Text);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ProjectData.ClearProjectError();
					}
					_IsNestedBarcode = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[27].Text);
					_NestedBarcodeID = Conversions.ToLong(((GridEXRow)frm.Tag).Cells[28].Text);
					try
					{
						_NestedBarcodePackQty = Conversions.ToDouble(((GridEXRow)frm.Tag).Cells["Pack Qty"].Value);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						_NestedBarcodePackQty = 0.0;
						ProjectData.ClearProjectError();
					}
					_ConFactor = Conversions.ToDouble(((GridEXRow)frm.Tag).Cells[33].Value);
					ProductControl productControl = new ProductControl();
					productControl.Unit = ((GridEXRow)frm.Tag).Cells[26].Text;
					productControl.Text = txtProductCode.Text;
					productControl.LineItemID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[0].Text));
					productControl.ProductItemID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[1].Text));
					productControl.ProductID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[2].Text));
					productControl.SizeID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[3].Text));
					productControl.CombinitionID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[4].Text));
					productControl.ProductCombinitionID = (int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[5].Text));
					productControl.ProductCode = txtProductCode.Text;
					productControl.ProductName = ((GridEXRow)frm.Tag).Cells[7].Text;
					productControl.LineItemName = ((GridEXRow)frm.Tag).Cells[8].Text;
					productControl.SizeCode = ((GridEXRow)frm.Tag).Cells[9].Text;
					productControl.SizeName = ((GridEXRow)frm.Tag).Cells[10].Text;
					productControl.CombinitionCode = ((GridEXRow)frm.Tag).Cells[11].Text;
					productControl.CombinitionName = ((GridEXRow)frm.Tag).Cells[12].Text;
					productControl.Price = _Price;
					productControl.CostPrice = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[14].Text, ",", ""));
					productControl.Stock = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[15].Text, ",", ""));
					productControl.VAT = Conversion.Val(Strings.Replace("" + ((GridEXRow)frm.Tag).Cells[16].Text, ",", ""));
					productControl.OtherCode = ((GridEXRow)frm.Tag).Cells[17].Text;
					productControl.IsUserDefine = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString("" + ((GridEXRow)frm.Tag).Cells[18].Text, "", TextCompare: false) == 0, false, ((GridEXRow)frm.Tag).Cells[18].Text));
					productControl.Qty = frm.Qty;
					productControl.LastSelectedSKUID = frm.LastSelectedSKUID;
					try
					{
						productControl.VatValue = Conversions.ToDouble(((GridEXRow)frm.Tag).Cells[21].Text);
						productControl.VatType = ((GridEXRow)frm.Tag).Cells[22].Text;
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						productControl.VatValue = 0.0;
						productControl.VatType = "Value";
						ProjectData.ClearProjectError();
					}
					productControl.IsLoyaltyClubItem = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[24].Text);
					productControl.IsOneLoadLineItem = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[25].Text);
					productControl.IsNestedBarcode = _IsNestedBarcode;
					productControl.NestedBarcodeID = _NestedBarcodeID;
					productControl.NestedBarcodePackQty = _NestedBarcodePackQty;
					productControl.ConFactor = _ConFactor;
					ProdControl = productControl;
					try
					{
						productControl.RFIDProduct = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells[35].Text);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						productControl.RFIDProduct = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.HSCode = ((GridEXRow)frm.Tag).Cells[36].Text;
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						productControl.HSCode = "";
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.Tax_at_Retail_Price = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells["Tax_at_Retail_Price"].Text);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						ModUtlGlobalFunctions.ShowErrorMessage("Error While Fetching Tax_at_Retail_Price : 5");
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.NotForDiscount = Conversions.ToBoolean(((GridEXRow)frm.Tag).Cells["NotForDiscount"].Text);
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						productControl.NotForDiscount = false;
						ProjectData.ClearProjectError();
					}
					try
					{
						productControl.RRP = Conversions.ToDouble(((GridEXRow)frm.Tag).Cells[37].Text);
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						productControl.RRP = 0.0;
						ProjectData.ClearProjectError();
					}
					GetProduct?.Invoke(this);
					if (ClearAfterSelection)
					{
						txtProductCode.Mask = "";
						txtProductCode.Text = "";
					}
					bool flag = false;
					if (ProductHelpKey != Keys.None)
					{
						txtProductCode.Text = txtProductCode.Text.Replace(" ", "").Trim();
						if (!Information.IsNothing(_FilterByLineItemCombo))
						{
							DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue)));
							flag = Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size color"]);
							filterDataFromDataTable = null;
							if (CompleteLengthWhenEmpty)
							{
								if (flag)
								{
									txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
								}
								else if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
								{
									txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
								}
							}
						}
					}
					if (ProductHelpKey != Keys.None)
					{
						txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(flag);
					}
					else if ((SKUHelpKey != Keys.None) | (SKUShopWiseHelpKey != Keys.None))
					{
						txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(flag);
					}
					frm.Tag = null;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "1", TextCompare: false) == 0)
					{
						frm.txtProductCode.Focus();
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Help_Option"), "2", TextCompare: false) == 0)
					{
						frm.txtProductName.Focus();
					}
					else
					{
						frm.txtProductCode.Focus();
					}
					frm.txtQty.Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("1", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "." + new string('0', global::Utility.Utility.gintQtyRound))));
					if (!_AllowHold)
					{
						frm.Close();
					}
					return;
				}
				if (ClearAfterSelection)
				{
					txtProductCode.Mask = "";
					txtProductCode.Text = "";
				}
				bool flag2 = false;
				if (ProductHelpKey != Keys.None)
				{
					txtProductCode.Text = txtProductCode.Text.Replace(" ", "").Trim();
					if (!Information.IsNothing(_FilterByLineItemCombo))
					{
						DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item ID] = ", _FilterByLineItemCombo.SelectedValue)));
						flag2 = Conversions.ToBoolean(filterDataFromDataTable2.ToTable().Rows[0]["With Size color"]);
						filterDataFromDataTable2 = null;
						if (CompleteLengthWhenEmpty)
						{
							if (flag2)
							{
								txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
							}
							else if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
							{
								txtProductCode.Text = new string('0', Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length")) - txtProductCode.Text.Trim().Length) + txtProductCode.Text;
							}
						}
					}
				}
				if (ProductHelpKey != Keys.None)
				{
					txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(flag2);
				}
				else if ((SKUHelpKey != Keys.None) | (SKUShopWiseHelpKey != Keys.None))
				{
					txtProductCode.Mask = ModUtlGlobalFunctions.GetProductCodeMask(flag2);
				}
				frm.Close();
			}
			catch (Exception ex29)
			{
				ProjectData.SetProjectError(ex29);
				Exception ex30 = ex29;
				ProjectData.ClearProjectError();
			}
		}
	}

	private void MissedSaleProductSelected(object sender, EventArgs e)
	{
		try
		{
			_ProductItemID = checked((int)Math.Round(Conversion.Val("" + ((GridEXRow)frm.Tag).Cells[1].Text)));
			_Qty = frm.Qty;
			_Remarks = frm.Remarks;
			GetMissedSaleProduct?.Invoke(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  Overwrite IsUserDefined
	///  </summary>
	/// <param name="value"></param>
	/// <remarks>CR # 6774</remarks>
	public void SetUserDefined(bool value)
	{
		_IsUserDefine = value;
		ProdControl.IsUserDefine = value;
	}

	private void ProductCodeSecurityTimer_Tick(object sender, EventArgs e)
	{
		try
		{
			if (_ProductCodeSecurityTimeSpanned.ElapsedMilliseconds > _ProductCodeSecurityTimeOut)
			{
				ProductCodeSecurityTimer.Enabled = false;
				txtProductCode.Text = "";
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtProductCode_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
	{
		try
		{
			if (_EnableProductCodeSecurity)
			{
				bool flag = false;
				_ProductCodeSecurityFlag = true;
				if (ProductCodeSecurityTimer.Enabled)
				{
					ProductCodeSecurityTimer.Enabled = false;
				}
				ProductCodeSecurityTimer.Enabled = true;
				if (((e.Control && e.KeyCode == Keys.V) || (e.Control && e.KeyCode == Keys.C)) ? true : false)
				{
					_ProductCodeSecurityFlag = false;
				}
				if (e.KeyCode == Keys.Return)
				{
					ProductCodeSecurityTimer.Enabled = false;
					_ProductCodeSecurityTimeSpanned.Stop();
					_ProductCodeSecurityTimeSpanned.Reset();
					flag = true;
					txtProductCode.Focus();
					_keyNo = 1;
				}
				if ((_keyNo == 2 && !flag) ? true : false)
				{
					_ProductCodeSecurityTimeSpanned.Stop();
					_ProductCodeSecurityTimeSpanned.Reset();
					_keyNo = 1;
				}
				if ((_keyNo == 1 && !flag) ? true : false)
				{
					_ProductCodeSecurityTimeSpanned.Start();
					_keyNo = 2;
				}
			}
			else
			{
				_ProductCodeSecurityFlag = true;
				ProductCodeSecurityTimer.Enabled = false;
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
