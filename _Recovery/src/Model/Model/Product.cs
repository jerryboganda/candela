using System;
using System.Collections.Generic;

namespace Model;

public class Product
{
	private int _productID;

	private int _lineItemID;

	private string _itemName;

	private int _sortOrder;

	private int _categoryID;

	private int _gender;

	private double _averageCost;

	private int _productLifeType;

	private string _productCode;

	private string _productNumber;

	private int _calendarSeasonID;

	private string _technicalDetails;

	private int _supplierID;

	private int _BasicDesigned;

	private int _valueAdditionByID;

	private int _productGroupID;

	private int _acquireType;

	private int _manufactureType;

	private int _purchaseType;

	private int _packagingCodeID;

	private int _ageGroupsID;

	private int _status;

	private int _IsDefault;

	private string _memberDiscountCriteria;

	private int _customDiscount;

	private double _numberOfPieces;

	private DateTime _creationDate;

	private string _productThumbnail;

	private string _productPic;

	private int _subcategoryID;

	private int _costType;

	private bool _IsUserDefine;

	private string _otherCode;

	private int _purConUnit;

	private double _purConFactor;

	private bool _taxAtRetailPrice;

	private double _saleTax;

	private bool _barcodePrint;

	private double _VAT;

	private string _VATType;

	private string _Comments;

	private double _Price;

	private DateTime _OpeningDate;

	private int _ProductItemId;

	private bool _AllowBelowCost;

	private bool _AllowPriceChange;

	private bool _ItemNotForDiscount;

	private int _Attribute1ID;

	private int _Attribute2ID;

	private int _Attribute3ID;

	private int _Attribute4ID;

	private int _Attribute5ID;

	private int _Attribute6ID;

	private int _Attribute7ID;

	private int _Attribute8ID;

	private int _Attribute9ID;

	private int _Attribute10ID;

	private int _Attribute11ID;

	private int _Attribute12ID;

	private int _Attribute13ID;

	private int _Attribute14ID;

	private int _Attribute15ID;

	private int _Attribute16ID;

	private int _Attribute17ID;

	private int _Attribute18ID;

	private int _Attribute19ID;

	private int _Attribute20ID;

	private int _Attribute21ID;

	private int _Attribute22ID;

	private int _Attribute23ID;

	private int _Attribute24ID;

	private int _Attribute25ID;

	private int _Attribute26ID;

	private int _Attribute27ID;

	private int _Attribute28ID;

	private int _Attribute29ID;

	private int _Attribute30ID;

	private string _CompnayName;

	private string _Cetegory;

	private string _Generic;

	private Product _product;

	private ActivityLog _ActivityLog;

	private List<Size> _sizes;

	private List<Combinations> _combinations;

	private List<ProductItem> _productItems;

	private string _deleteSizeIDs;

	private string _deleteCombinationIDs;

	private bool _AllowUpdateAvgCost;

	private string _HSCode;

	private bool _RFIDEnabled;

	private int _EnteredBy;

	private string _InternalComments;

	private bool _AutoInsert;

	private bool _isWebItem;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private ProductInventoryLevelAndBlock _ReOrderLevel;

	private int _SalesTaxCodeID;

	private bool _FloatingPrice;

	private int _CurrencyID;

	private double _WholeSalePrice;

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

	public bool RFIDEnabled
	{
		get
		{
			return _RFIDEnabled;
		}
		set
		{
			_RFIDEnabled = value;
		}
	}

	public bool isWebItem
	{
		get
		{
			return _isWebItem;
		}
		set
		{
			_isWebItem = value;
		}
	}

	public int EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
		}
	}

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public int SaleTaxCodeID
	{
		get
		{
			return _SalesTaxCodeID;
		}
		set
		{
			_SalesTaxCodeID = value;
		}
	}

	public bool FloatingPrice
	{
		get
		{
			return _FloatingPrice;
		}
		set
		{
			_FloatingPrice = value;
		}
	}

	public int CurrencyID
	{
		get
		{
			return _CurrencyID;
		}
		set
		{
			_CurrencyID = value;
		}
	}

	public int ProductID
	{
		get
		{
			return _productID;
		}
		set
		{
			_productID = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _lineItemID;
		}
		set
		{
			_lineItemID = value;
		}
	}

	public string Comments
	{
		get
		{
			return _Comments;
		}
		set
		{
			_Comments = value;
		}
	}

	public string ItemName
	{
		get
		{
			return _itemName;
		}
		set
		{
			_itemName = value;
		}
	}

	public int SortOrder
	{
		get
		{
			return _sortOrder;
		}
		set
		{
			_sortOrder = value;
		}
	}

	public int CategoryID
	{
		get
		{
			return _categoryID;
		}
		set
		{
			_categoryID = value;
		}
	}

	public int Gender
	{
		get
		{
			return _gender;
		}
		set
		{
			_gender = value;
		}
	}

	public double AverageCost
	{
		get
		{
			return _averageCost;
		}
		set
		{
			_averageCost = value;
		}
	}

	public int ProductLifeType
	{
		get
		{
			return _productLifeType;
		}
		set
		{
			_productLifeType = value;
		}
	}

	public string ProductCode
	{
		get
		{
			return _productCode;
		}
		set
		{
			_productCode = value;
		}
	}

	public string ProductNumber
	{
		get
		{
			return _productNumber;
		}
		set
		{
			_productNumber = value;
		}
	}

	public int CalendarSeasonID
	{
		get
		{
			return _calendarSeasonID;
		}
		set
		{
			_calendarSeasonID = value;
		}
	}

	public string TechnicalDetails
	{
		get
		{
			return _technicalDetails;
		}
		set
		{
			_technicalDetails = value;
		}
	}

	public int SupplierID
	{
		get
		{
			return _supplierID;
		}
		set
		{
			_supplierID = value;
		}
	}

	public int BasicDesigned
	{
		get
		{
			return _BasicDesigned;
		}
		set
		{
			_BasicDesigned = value;
		}
	}

	public int ValueAdditionByID
	{
		get
		{
			return _valueAdditionByID;
		}
		set
		{
			_valueAdditionByID = value;
		}
	}

	public int ProductGroupID
	{
		get
		{
			return _productGroupID;
		}
		set
		{
			_productGroupID = value;
		}
	}

	public int AcquireType
	{
		get
		{
			return _acquireType;
		}
		set
		{
			_acquireType = value;
		}
	}

	public int ManufactureType
	{
		get
		{
			return _manufactureType;
		}
		set
		{
			_manufactureType = value;
		}
	}

	public int PurchaseType
	{
		get
		{
			return _purchaseType;
		}
		set
		{
			_purchaseType = value;
		}
	}

	public int PackagingCodeId
	{
		get
		{
			return _packagingCodeID;
		}
		set
		{
			_packagingCodeID = value;
		}
	}

	public int AgeGroupsID
	{
		get
		{
			return _ageGroupsID;
		}
		set
		{
			_ageGroupsID = value;
		}
	}

	public int Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
		}
	}

	public int IsDefault
	{
		get
		{
			return _IsDefault;
		}
		set
		{
			_IsDefault = value;
		}
	}

	public string MemberDiscountCriteria
	{
		get
		{
			return _memberDiscountCriteria;
		}
		set
		{
			_memberDiscountCriteria = value;
		}
	}

	public int CustomDiscount
	{
		get
		{
			return _customDiscount;
		}
		set
		{
			_customDiscount = value;
		}
	}

	public double NumberOfPieces
	{
		get
		{
			return _numberOfPieces;
		}
		set
		{
			_numberOfPieces = value;
		}
	}

	public DateTime CreationDate
	{
		get
		{
			return _creationDate;
		}
		set
		{
			_creationDate = value;
		}
	}

	public string ProductThumbnail
	{
		get
		{
			return _productThumbnail;
		}
		set
		{
			_productThumbnail = value;
		}
	}

	public string ProductPic
	{
		get
		{
			return _productPic;
		}
		set
		{
			_productPic = value;
		}
	}

	public int SubCategoryID
	{
		get
		{
			return _subcategoryID;
		}
		set
		{
			_subcategoryID = value;
		}
	}

	public int CostType
	{
		get
		{
			return _costType;
		}
		set
		{
			_costType = value;
		}
	}

	public DateTime OpeningDate
	{
		get
		{
			return _OpeningDate;
		}
		set
		{
			_OpeningDate = value;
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

	public string OtherCode
	{
		get
		{
			return _otherCode;
		}
		set
		{
			_otherCode = value;
		}
	}

	public int PurConUnit
	{
		get
		{
			return _purConUnit;
		}
		set
		{
			_purConUnit = value;
		}
	}

	public double PurConFactor
	{
		get
		{
			return _purConFactor;
		}
		set
		{
			_purConFactor = value;
		}
	}

	public bool TaxAtRetailPrice
	{
		get
		{
			return _taxAtRetailPrice;
		}
		set
		{
			_taxAtRetailPrice = value;
		}
	}

	public double SaleTax
	{
		get
		{
			return _saleTax;
		}
		set
		{
			_saleTax = value;
		}
	}

	public bool BarcodePrint
	{
		get
		{
			return _barcodePrint;
		}
		set
		{
			_barcodePrint = value;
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

	public string VATType
	{
		get
		{
			return _VATType;
		}
		set
		{
			_VATType = value;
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

	public int ProductItemId
	{
		get
		{
			return _ProductItemId;
		}
		set
		{
			_ProductItemId = value;
		}
	}

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	public Product ProductObj
	{
		get
		{
			return _product;
		}
		set
		{
			_product = value;
		}
	}

	public List<Size> Sizes
	{
		get
		{
			return _sizes;
		}
		set
		{
			_sizes = value;
		}
	}

	public List<Combinations> Combinations
	{
		get
		{
			return _combinations;
		}
		set
		{
			_combinations = value;
		}
	}

	public List<ProductItem> ProductItems
	{
		get
		{
			return _productItems;
		}
		set
		{
			_productItems = value;
		}
	}

	public string DeleteSizeIDs
	{
		get
		{
			return _deleteSizeIDs;
		}
		set
		{
			_deleteSizeIDs = value;
		}
	}

	public string DeleteCombinationIDs
	{
		get
		{
			return _deleteCombinationIDs;
		}
		set
		{
			_deleteCombinationIDs = value;
		}
	}

	public bool AllowUpdateAvgCost
	{
		get
		{
			return _AllowUpdateAvgCost;
		}
		set
		{
			_AllowUpdateAvgCost = value;
		}
	}

	public ProductInventoryLevelAndBlock ReOrderLevel
	{
		get
		{
			return _ReOrderLevel;
		}
		set
		{
			_ReOrderLevel = value;
		}
	}

	public string InternalComments
	{
		get
		{
			return _InternalComments;
		}
		set
		{
			_InternalComments = value;
		}
	}

	public bool AllowBelowCost
	{
		get
		{
			return _AllowBelowCost;
		}
		set
		{
			_AllowBelowCost = value;
		}
	}

	public bool AllowPriceChange
	{
		get
		{
			return _AllowPriceChange;
		}
		set
		{
			_AllowPriceChange = value;
		}
	}

	public bool AutoInsert
	{
		get
		{
			return _AutoInsert;
		}
		set
		{
			_AutoInsert = value;
		}
	}

	public bool ItemNotForDiscount
	{
		get
		{
			return _ItemNotForDiscount;
		}
		set
		{
			_ItemNotForDiscount = value;
		}
	}

	public double WholeSalePrice
	{
		get
		{
			return _WholeSalePrice;
		}
		set
		{
			_WholeSalePrice = value;
		}
	}

	public int Attribute1ID
	{
		get
		{
			return _Attribute1ID;
		}
		set
		{
			_Attribute1ID = value;
		}
	}

	public int Attribute2ID
	{
		get
		{
			return _Attribute2ID;
		}
		set
		{
			_Attribute2ID = value;
		}
	}

	public int Attribute3ID
	{
		get
		{
			return _Attribute3ID;
		}
		set
		{
			_Attribute3ID = value;
		}
	}

	public int Attribute4ID
	{
		get
		{
			return _Attribute4ID;
		}
		set
		{
			_Attribute4ID = value;
		}
	}

	public int Attribute5ID
	{
		get
		{
			return _Attribute5ID;
		}
		set
		{
			_Attribute5ID = value;
		}
	}

	public int Attribute6ID
	{
		get
		{
			return _Attribute6ID;
		}
		set
		{
			_Attribute6ID = value;
		}
	}

	public int Attribute7ID
	{
		get
		{
			return _Attribute7ID;
		}
		set
		{
			_Attribute7ID = value;
		}
	}

	public int Attribute8ID
	{
		get
		{
			return _Attribute8ID;
		}
		set
		{
			_Attribute8ID = value;
		}
	}

	public int Attribute9ID
	{
		get
		{
			return _Attribute9ID;
		}
		set
		{
			_Attribute9ID = value;
		}
	}

	public int Attribute10ID
	{
		get
		{
			return _Attribute10ID;
		}
		set
		{
			_Attribute10ID = value;
		}
	}

	public int Attribute11ID
	{
		get
		{
			return _Attribute11ID;
		}
		set
		{
			_Attribute11ID = value;
		}
	}

	public int Attribute12ID
	{
		get
		{
			return _Attribute12ID;
		}
		set
		{
			_Attribute12ID = value;
		}
	}

	public int Attribute13ID
	{
		get
		{
			return _Attribute13ID;
		}
		set
		{
			_Attribute13ID = value;
		}
	}

	public int Attribute14ID
	{
		get
		{
			return _Attribute14ID;
		}
		set
		{
			_Attribute14ID = value;
		}
	}

	public int Attribute15ID
	{
		get
		{
			return _Attribute15ID;
		}
		set
		{
			_Attribute15ID = value;
		}
	}

	public int Attribute16ID
	{
		get
		{
			return _Attribute16ID;
		}
		set
		{
			_Attribute16ID = value;
		}
	}

	public int Attribute17ID
	{
		get
		{
			return _Attribute17ID;
		}
		set
		{
			_Attribute17ID = value;
		}
	}

	public int Attribute18ID
	{
		get
		{
			return _Attribute18ID;
		}
		set
		{
			_Attribute18ID = value;
		}
	}

	public int Attribute19ID
	{
		get
		{
			return _Attribute19ID;
		}
		set
		{
			_Attribute19ID = value;
		}
	}

	public int Attribute20ID
	{
		get
		{
			return _Attribute20ID;
		}
		set
		{
			_Attribute20ID = value;
		}
	}

	public int Attribute21ID
	{
		get
		{
			return _Attribute21ID;
		}
		set
		{
			_Attribute21ID = value;
		}
	}

	public int Attribute22ID
	{
		get
		{
			return _Attribute22ID;
		}
		set
		{
			_Attribute22ID = value;
		}
	}

	public int Attribute23ID
	{
		get
		{
			return _Attribute23ID;
		}
		set
		{
			_Attribute23ID = value;
		}
	}

	public int Attribute24ID
	{
		get
		{
			return _Attribute24ID;
		}
		set
		{
			_Attribute24ID = value;
		}
	}

	public int Attribute25ID
	{
		get
		{
			return _Attribute25ID;
		}
		set
		{
			_Attribute25ID = value;
		}
	}

	public int Attribute26ID
	{
		get
		{
			return _Attribute26ID;
		}
		set
		{
			_Attribute26ID = value;
		}
	}

	public int Attribute27ID
	{
		get
		{
			return _Attribute27ID;
		}
		set
		{
			_Attribute27ID = value;
		}
	}

	public int Attribute28ID
	{
		get
		{
			return _Attribute28ID;
		}
		set
		{
			_Attribute28ID = value;
		}
	}

	public int Attribute29ID
	{
		get
		{
			return _Attribute29ID;
		}
		set
		{
			_Attribute29ID = value;
		}
	}

	public int Attribute30ID
	{
		get
		{
			return _Attribute30ID;
		}
		set
		{
			_Attribute30ID = value;
		}
	}

	public string Generic
	{
		get
		{
			return _Generic;
		}
		set
		{
			_Generic = value;
		}
	}

	public string CompnayName
	{
		get
		{
			return _CompnayName;
		}
		set
		{
			_CompnayName = value;
		}
	}

	public string Cetegory
	{
		get
		{
			return _Cetegory;
		}
		set
		{
			_Cetegory = value;
		}
	}

	public Product()
	{
		_RFIDEnabled = false;
		_AutoInsert = false;
		_isWebItem = false;
		_ActivityLog = new ActivityLog();
	}
}
