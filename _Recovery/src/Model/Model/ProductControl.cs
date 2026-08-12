using System.Windows.Forms;

namespace Model;

public class ProductControl
{
	public enum BarCodeStyles
	{
		StandardBarCode,
		WeightBarCode
	}

	private Keys _WhichKeyPressed;

	private Keys _SKUShopWiseHelpKeyWithQty;

	private Keys _SKUHelpKeyWithPackQty;

	private BarCodeStyles _ScanningMode;

	private bool _AllowiWeightBarCodeScanning;

	private bool _ApplyLineItemFilter;

	private string _Unit;

	private string _Text;

	private string _EditMask;

	private string _Tag;

	private double _Stock;

	private double _CostPrice;

	private double _Price;

	private string _CombinitionName;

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

	private string _LastSelectedLineItem;

	private double _SessionQty;

	private bool _UsingForSessions;

	private double _VatValue;

	private string _VatType;

	private bool _IsLoyaltyClubItem;

	private bool _IsOneLoadLineItem;

	private bool _IsWeightedBarcode;

	private string _SupplierID;

	private string _BatchNo;

	private Keys _SKUHelpKeyWithNestedBarcodes;

	private long _NestedBarcodeID;

	private bool _IsNestedBarcode;

	private double _NestedBarcodePackQty;

	private double _ConFactor;

	private string _BarcodeType;

	private string _Remarks;

	private bool _RFIDProduct;

	private string _HSCode;

	private bool _Tax_at_Retail_Price;

	private bool _NotForDiscount;

	private double _RRP;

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

	public Keys SKUShopWiseHelpKeyWithQty
	{
		get
		{
			return _SKUShopWiseHelpKeyWithQty;
		}
		set
		{
			_SKUShopWiseHelpKeyWithQty = value;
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

	public bool ApplyLineItemFilter
	{
		get
		{
			return _ApplyLineItemFilter;
		}
		set
		{
			_ApplyLineItemFilter = value;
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

	public string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			_Text = value;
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
		}
	}

	public string Tag
	{
		get
		{
			return _Tag;
		}
		set
		{
			_Tag = value;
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

	public string ProductName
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

	public string OtherCode
	{
		get
		{
			return _OtherCode;
		}
		set
		{
			_OtherCode = value;
		}
	}

	public bool IsUserDefine
	{
		get
		{
			return _IsUserDefine;
		}
		set
		{
			_IsUserDefine = value;
		}
	}

	public double Qty
	{
		get
		{
			return _Qty;
		}
		set
		{
			_Qty = value;
		}
	}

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

	public long LastSelectedSKUID
	{
		get
		{
			return _LastSelectedSKUID;
		}
		set
		{
			_LastSelectedSKUID = value;
		}
	}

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

	public Keys SKUHelpKeyWithNestedBarcodes
	{
		get
		{
			return _SKUHelpKeyWithNestedBarcodes;
		}
		set
		{
			_SKUHelpKeyWithNestedBarcodes = value;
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

	public ProductControl()
	{
		_ScanningMode = BarCodeStyles.StandardBarCode;
		_AllowiWeightBarCodeScanning = false;
		_ApplyLineItemFilter = false;
		_Unit = string.Empty;
		_Text = string.Empty;
		_EditMask = string.Empty;
		_Tag = string.Empty;
		_Stock = 0.0;
		_CostPrice = 0.0;
		_Price = 0.0;
		_CombinitionName = string.Empty;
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
		_IsWeightedBarcode = false;
		_SupplierID = string.Empty;
		_BatchNo = string.Empty;
		_SKUHelpKeyWithNestedBarcodes = Keys.None;
		_NestedBarcodeID = 0L;
		_IsNestedBarcode = false;
		_NestedBarcodePackQty = 0.0;
		_ConFactor = 0.0;
		_BarcodeType = string.Empty;
		_Remarks = string.Empty;
		_RFIDProduct = false;
		_HSCode = "";
		_Tax_at_Retail_Price = false;
		_NotForDiscount = false;
		_RRP = 0.0;
	}
}
