using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class SaleAndReturnItems
{
	private int _SaleDetailID;

	private int _ProductItemID;

	private double _RetailPrice;

	private double _TaggedPrice;

	private double _Qty;

	private double _VATValue;

	private double _AvgCost;

	private double _ProductUnitDiscount;

	private double _ProductDiscountID;

	private double _CustomerDiscountPerUnit;

	private double _MarketingDiscountOnProduct;

	private double _AdjustmentOnProduct;

	private string _ProductBatchNo;

	private double _Con_Factor;

	private double _AdditionalTaxpercent;

	private double _AdditionalTax;

	private double _ExchangeRate;

	private double _VatFactor;

	private bool _PriceIncludeVat;

	private bool _DiscountFromTagPrice;

	private double _VatOnRetailPrice;

	private double _PriceForDiscount;

	private double _PriceAfterDiscount;

	private double _VatChargedPerUnit;

	private bool _IsOneLoadItem;

	private string _CardCode;

	private double _LoyalityEarnedPoints;

	private double _LoyalityCashDiscount;

	private string _DiscCategory;

	private string _Con_Unit;

	private double _PackSize;

	private int _ReasonID;

	private string _ReasonDescription;

	private bool _IsCancelled;

	private double _CalculatedSPCommission;

	private double _RRP;

	private bool _IsRelatedItem;

	private double _CustomerDiscount;

	private bool _KitchenPrintStatus;

	private ShopEmployee _Employee;

	private int _VendorId;

	private string _VatType;

	private string _ProductCode;

	private string _HSCode;

	private string _ProductName;

	private bool _Tax_at_Retail_Price;

	private int _NestedItemId;

	private string _BarcodeType;

	private double _Total;

	private decimal _CouponDisc;

	public object SetSaleDetailID
	{
		set
		{
			_SaleDetailID = Conversions.ToInteger(value);
		}
	}

	public object SetSaleQty
	{
		set
		{
			_Qty = Conversions.ToDouble(value);
		}
	}

	public double ExchangeRate
	{
		get
		{
			return _ExchangeRate;
		}
		set
		{
			_ExchangeRate = value;
		}
	}

	public int SaleDetailID => _SaleDetailID;

	public int ProductItemID => _ProductItemID;

	public double RetailPrice => _RetailPrice;

	public double TaggedPrice => _TaggedPrice;

	public double Qty => _Qty;

	public double VATValue
	{
		get
		{
			return _VATValue;
		}
		set
		{
			_VATValue = value;
		}
	}

	public double AvgCost
	{
		get
		{
			return _AvgCost;
		}
		set
		{
			_AvgCost = value;
		}
	}

	public double ProductUnitDiscount
	{
		get
		{
			return _ProductUnitDiscount;
		}
		set
		{
			_ProductUnitDiscount = value;
		}
	}

	public double ProductDiscountID
	{
		get
		{
			return _ProductDiscountID;
		}
		set
		{
			_ProductDiscountID = value;
		}
	}

	public double CustomerDiscountPerUnit
	{
		get
		{
			return _CustomerDiscountPerUnit;
		}
		set
		{
			_CustomerDiscountPerUnit = value;
		}
	}

	public double CustomerDiscount
	{
		get
		{
			return _CustomerDiscount;
		}
		set
		{
			_CustomerDiscount = value;
		}
	}

	public double MarketingDiscountOnProduct
	{
		get
		{
			return _MarketingDiscountOnProduct;
		}
		set
		{
			_MarketingDiscountOnProduct = value;
		}
	}

	public double AdjustmentOnProduct
	{
		get
		{
			return _AdjustmentOnProduct;
		}
		set
		{
			_AdjustmentOnProduct = value;
		}
	}

	public string ProductBatchNo
	{
		get
		{
			return _ProductBatchNo;
		}
		set
		{
			_ProductBatchNo = value;
		}
	}

	public double Con_Factor
	{
		get
		{
			return _Con_Factor;
		}
		set
		{
			_Con_Factor = value;
		}
	}

	public double AdditionalTax
	{
		get
		{
			return _AdditionalTax;
		}
		set
		{
			_AdditionalTax = value;
		}
	}

	public double AdditionalTaxpercent
	{
		get
		{
			return _AdditionalTaxpercent;
		}
		set
		{
			_AdditionalTaxpercent = value;
		}
	}

	public double VatFactor
	{
		get
		{
			return _VatFactor;
		}
		set
		{
			_VatFactor = value;
		}
	}

	public bool PriceIncludeVat
	{
		get
		{
			return _PriceIncludeVat;
		}
		set
		{
			_PriceIncludeVat = value;
		}
	}

	public bool DiscountFromTagPrice
	{
		get
		{
			return _DiscountFromTagPrice;
		}
		set
		{
			_DiscountFromTagPrice = value;
		}
	}

	public double VatOnRetailPrice
	{
		get
		{
			return _VatOnRetailPrice;
		}
		set
		{
			_VatOnRetailPrice = value;
		}
	}

	public double PriceForDiscount
	{
		get
		{
			return _PriceForDiscount;
		}
		set
		{
			_PriceForDiscount = value;
		}
	}

	public double PriceAfterDiscount
	{
		get
		{
			return _PriceAfterDiscount;
		}
		set
		{
			_PriceAfterDiscount = value;
		}
	}

	public double VatChargedPerUnit
	{
		get
		{
			return _VatChargedPerUnit;
		}
		set
		{
			_VatChargedPerUnit = value;
		}
	}

	public double CalculatedSPCommission
	{
		get
		{
			return _CalculatedSPCommission;
		}
		set
		{
			_CalculatedSPCommission = value;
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

	public bool KitchenPrintStatus
	{
		get
		{
			return _KitchenPrintStatus;
		}
		set
		{
			_KitchenPrintStatus = value;
		}
	}

	public ShopEmployee Employee
	{
		get
		{
			return _Employee;
		}
		set
		{
			_Employee = value;
		}
	}

	public int VendorId
	{
		get
		{
			return _VendorId;
		}
		set
		{
			_VendorId = value;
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

	public bool IsOneLoadItem
	{
		get
		{
			return _IsOneLoadItem;
		}
		set
		{
			_IsOneLoadItem = value;
		}
	}

	public string CardCode
	{
		get
		{
			return _CardCode;
		}
		set
		{
			_CardCode = value;
		}
	}

	public double LoyalityCashDiscount
	{
		get
		{
			return _LoyalityCashDiscount;
		}
		set
		{
			_LoyalityCashDiscount = value;
		}
	}

	public double LoyalityEarnedPoints
	{
		get
		{
			return _LoyalityEarnedPoints;
		}
		set
		{
			_LoyalityEarnedPoints = value;
		}
	}

	public string DiscCategory
	{
		get
		{
			return _DiscCategory;
		}
		set
		{
			_DiscCategory = value;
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

	public int NestedItemId
	{
		get
		{
			return _NestedItemId;
		}
		set
		{
			_NestedItemId = value;
		}
	}

	public string Con_Unit
	{
		get
		{
			return _Con_Unit;
		}
		set
		{
			_Con_Unit = value;
		}
	}

	public double PackSize
	{
		get
		{
			return _PackSize;
		}
		set
		{
			_PackSize = value;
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

	public double Total
	{
		get
		{
			return _Total;
		}
		set
		{
			_Total = value;
		}
	}

	public decimal CouponDisc
	{
		get
		{
			return _CouponDisc;
		}
		set
		{
			_CouponDisc = value;
		}
	}

	public int ReasonID
	{
		get
		{
			return _ReasonID;
		}
		set
		{
			_ReasonID = value;
		}
	}

	public string ReasonDescription
	{
		get
		{
			return _ReasonDescription;
		}
		set
		{
			_ReasonDescription = value;
		}
	}

	public bool IsCancelled
	{
		get
		{
			return _IsCancelled;
		}
		set
		{
			_IsCancelled = value;
		}
	}

	public bool IsRelatedItem
	{
		get
		{
			return _IsRelatedItem;
		}
		set
		{
			_IsRelatedItem = value;
		}
	}

	public SaleAndReturnItems(int intSaleDetailID, int SKUID, double Qty, double UnitPrice = 0.0, double TagedPrice = 0.0, string PCode = "")
	{
		_ExchangeRate = 1.0;
		_Con_Unit = "";
		_ReasonID = 0;
		_ReasonDescription = string.Empty;
		_IsCancelled = false;
		_IsRelatedItem = false;
		_Tax_at_Retail_Price = false;
		_BarcodeType = string.Empty;
		_CouponDisc = 0m;
		_VatType = "";
		_DiscCategory = "";
		_HSCode = "";
		_ProductCode = "";
		_ProductName = "";
		_Con_Unit = "";
		_Tax_at_Retail_Price = false;
		_SaleDetailID = intSaleDetailID;
		_ProductItemID = SKUID;
		_Qty = Qty;
		if (UnitPrice >= 0.0)
		{
			_RetailPrice = UnitPrice;
			_TaggedPrice = TagedPrice;
			_Employee = new ShopEmployee();
			return;
		}
		throw new Exception("System does not allow -ve prices.");
	}

	public void ResetDetailID()
	{
		_SaleDetailID = 0;
	}
}
