using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class Shop
{
	private int _shopID;

	private string _shopName;

	private string _shopCode;

	private string _shopMembershipCode;

	private ShopPriority _shopPriority;

	private ShopGroup _shopGroup;

	private ShopType _shopType;

	private City _City;

	private DateTime? _shopOpeningDate;

	private DateTime? _shopClosingDate;

	private string _shopAddress;

	private string _shopPhone1;

	private string _shopPhone2;

	private string _shopEmail;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReplicatedShop;

	private string _shopSTNNo;

	private string _shopNTNNo;

	private bool _PrintSTNNo;

	private bool _PrintNTNNo;

	private double _STPercentage;

	private bool _IsSTApplicable;

	private double _IncomeTaxPercentage;

	private int _settingType;

	private string _IndustryCode;

	private bool _IncludeSourceQty;

	private string _STRMode;

	private string _shopOwnerShip;

	private bool _IsDisableDataSync;

	private ShopConfiguration _ShopConfigItem;

	private List<ShopConfiguration> _ShopConfigurationItems;

	private ActivityLog _ActivityLog;

	private LineItemShopBasedInventoryConfiguration _LineItemShopConfig;

	private List<LineItemShopBasedInventoryConfiguration> _LineItemsShopConfiguration;

	private string _TaxInfo;

	private int _DiscountMaxLimit;

	private int _DiscountPercentage;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private bool _RFIDShop;

	public LineItemShopBasedInventoryConfiguration LineItemShopConfig
	{
		get
		{
			return _LineItemShopConfig;
		}
		set
		{
			_LineItemShopConfig = value;
		}
	}

	public List<LineItemShopBasedInventoryConfiguration> LineItemsShopConfiguration
	{
		get
		{
			return _LineItemsShopConfiguration;
		}
		set
		{
			_LineItemsShopConfiguration = value;
		}
	}

	public int DiscountMaxLimit
	{
		get
		{
			return _DiscountMaxLimit;
		}
		set
		{
			_DiscountMaxLimit = value;
		}
	}

	public int DiscountPercentage
	{
		get
		{
			return _DiscountPercentage;
		}
		set
		{
			_DiscountPercentage = value;
		}
	}

	public bool IsDisableDataSync
	{
		get
		{
			return _IsDisableDataSync;
		}
		set
		{
			_IsDisableDataSync = value;
		}
	}

	public string IndustryCode
	{
		get
		{
			return _IndustryCode;
		}
		set
		{
			_IndustryCode = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _shopID;
		}
		set
		{
			_shopID = value;
		}
	}

	public string ShopName
	{
		get
		{
			return _shopName;
		}
		set
		{
			_shopName = value;
		}
	}

	public string ShopCode
	{
		get
		{
			return _shopCode;
		}
		set
		{
			_shopCode = value;
		}
	}

	public string shopMembershipCode
	{
		get
		{
			return _shopMembershipCode;
		}
		set
		{
			_shopMembershipCode = value;
		}
	}

	public ShopPriority shopPriority
	{
		get
		{
			return _shopPriority;
		}
		set
		{
			_shopPriority = value;
		}
	}

	public ShopGroup shopGroup
	{
		get
		{
			return _shopGroup;
		}
		set
		{
			_shopGroup = value;
		}
	}

	public ShopType shopType
	{
		get
		{
			return _shopType;
		}
		set
		{
			_shopType = value;
		}
	}

	public int settingType
	{
		get
		{
			return _settingType;
		}
		set
		{
			_settingType = value;
		}
	}

	public City City
	{
		get
		{
			return _City;
		}
		set
		{
			_City = value;
		}
	}

	public DateTime shopOpeningDate
	{
		get
		{
			return (DateTime)_shopOpeningDate;
		}
		set
		{
			_shopOpeningDate = value;
		}
	}

	public DateTime shopClosingDate
	{
		get
		{
			return (DateTime)_shopClosingDate;
		}
		set
		{
			_shopClosingDate = value;
		}
	}

	public string shopAddress
	{
		get
		{
			return _shopAddress;
		}
		set
		{
			_shopAddress = value;
		}
	}

	public string shopPhone1
	{
		get
		{
			return _shopPhone1;
		}
		set
		{
			_shopPhone1 = value;
		}
	}

	public string shopPhone2
	{
		get
		{
			return _shopPhone2;
		}
		set
		{
			_shopPhone2 = value;
		}
	}

	public string shopEmail
	{
		get
		{
			return _shopEmail;
		}
		set
		{
			_shopEmail = value;
		}
	}

	public int shopOwnerShip
	{
		get
		{
			return Conversions.ToInteger(_shopOwnerShip);
		}
		set
		{
			_shopOwnerShip = Conversions.ToString(value);
		}
	}

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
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

	public bool IsReplicatedShop
	{
		get
		{
			return _IsReplicatedShop;
		}
		set
		{
			_IsReplicatedShop = value;
		}
	}

	public string shopSTNNo
	{
		get
		{
			return _shopSTNNo;
		}
		set
		{
			_shopSTNNo = value;
		}
	}

	public string shopNTNNo
	{
		get
		{
			return _shopNTNNo;
		}
		set
		{
			_shopNTNNo = value;
		}
	}

	public bool PrintSTNNo
	{
		get
		{
			return _PrintSTNNo;
		}
		set
		{
			_PrintSTNNo = value;
		}
	}

	public bool PrintNTNNo
	{
		get
		{
			return _PrintNTNNo;
		}
		set
		{
			_PrintNTNNo = value;
		}
	}

	public double STPercentage
	{
		get
		{
			return _STPercentage;
		}
		set
		{
			_STPercentage = value;
		}
	}

	public bool IsSTApplicable
	{
		get
		{
			return _IsSTApplicable;
		}
		set
		{
			_IsSTApplicable = value;
		}
	}

	public double IncomeTaxPercentage
	{
		get
		{
			return _IncomeTaxPercentage;
		}
		set
		{
			_IncomeTaxPercentage = value;
		}
	}

	public ShopConfiguration ShopConfigItem
	{
		get
		{
			return _ShopConfigItem;
		}
		set
		{
			_ShopConfigItem = value;
		}
	}

	public List<ShopConfiguration> ShopConfigurationItems
	{
		get
		{
			return _ShopConfigurationItems;
		}
		set
		{
			_ShopConfigurationItems = value;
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

	public bool IncludeSourceQty
	{
		get
		{
			return _IncludeSourceQty;
		}
		set
		{
			_IncludeSourceQty = value;
		}
	}

	public string STRMode
	{
		get
		{
			return _STRMode;
		}
		set
		{
			_STRMode = value;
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

	public bool RFIDShop
	{
		get
		{
			return _RFIDShop;
		}
		set
		{
			_RFIDShop = value;
		}
	}

	public string TaxInfo
	{
		get
		{
			return _TaxInfo;
		}
		set
		{
			_TaxInfo = value;
		}
	}

	public Shop()
	{
		_shopID = 0;
		_shopName = string.Empty;
		_shopCode = string.Empty;
		_shopMembershipCode = string.Empty;
		_shopAddress = string.Empty;
		_shopPhone1 = string.Empty;
		_shopPhone2 = string.Empty;
		_shopEmail = string.Empty;
		_SortOrder = 0;
		_Comments = string.Empty;
		_IsReplicatedShop = false;
		_shopSTNNo = string.Empty;
		_shopNTNNo = string.Empty;
		_PrintSTNNo = false;
		_PrintNTNNo = false;
		_STPercentage = 0.0;
		_IsSTApplicable = false;
		_IncomeTaxPercentage = 0.0;
		_settingType = 0;
		_IndustryCode = string.Empty;
		_shopOwnerShip = string.Empty;
		_IsDisableDataSync = false;
		_RFIDShop = false;
		_ActivityLog = new ActivityLog();
		_shopPriority = new ShopPriority();
		_shopGroup = new ShopGroup();
		_shopType = new ShopType();
		_City = new City();
		_ShopConfigurationItems = new List<ShopConfiguration>();
		_LineItemsShopConfiguration = new List<LineItemShopBasedInventoryConfiguration>();
	}
}
