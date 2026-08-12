using System;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class Discount
{
	private int _DiscountID;

	private string _DiscountName;

	private string _DiscountCode;

	private double _DiscountDuration;

	private DateTime _Discountstartdate;

	private DateTime _DiscountEndDate;

	private int _SortOrder;

	private double _Discount;

	private string _DiscountType;

	private string _WhichProducts;

	private string _Comments;

	private string _DiscountCategory;

	private string _WhichShops;

	private int _ReadOnly;

	private string _MktApplicableFor;

	private DateTime _DiscountStartTime;

	private DateTime _DiscountEndTime;

	private bool _IsAllTime;

	private bool _IsAllDays;

	private string _DaysofWeeks;

	private string _ChargeTo;

	private string _SelectedDaysIDs;

	private string _ListOfSelectedShopId;

	private string _ListOfSelectedProductIDs;

	private string _ListOfSelectedDiscIDs;

	private string _ListOfSelectedpDisTypeIDs;

	private string _ListOfSelectedProductDisc;

	private string _ListOfSelectedProductDiscType;

	private long _SelectedDiscID;

	private int _DiscCase;

	private ActivityLog _ActivityLog;

	private Shop _Shop;

	private DataTable _DtProducts;

	private DataTable _DtShops;

	private bool _ClearGridPressed;

	private int _MembershipType;

	private bool _IsCampaign;

	private double _ExchangeRate;

	private DataTable _DtProductsOfXCategory;

	private DataTable _DtProductsOfYCategory;

	private ReportTemplate _ReportTemplateOfX;

	private ReportTemplate _ReportTemplateOfY;

	private bool _IsShopBasedPrice;

	private string _QtyDiscountConfiguration;

	private DataTable _DtCustomerType;

	private string _WhichCustomerTYpe;

	private string _ListOfSelectedCustomerTypeID;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private DataTable _DtProductsTier;

	public bool IsShopBasedPrice
	{
		get
		{
			return _IsShopBasedPrice;
		}
		set
		{
			_IsShopBasedPrice = value;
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

	public int DiscountID
	{
		get
		{
			return _DiscountID;
		}
		set
		{
			_DiscountID = value;
		}
	}

	public int MembershipType
	{
		get
		{
			return _MembershipType;
		}
		set
		{
			_MembershipType = value;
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

	public double DiscountValue
	{
		get
		{
			return _Discount;
		}
		set
		{
			_Discount = value;
		}
	}

	public string DiscountName
	{
		get
		{
			return _DiscountName;
		}
		set
		{
			_DiscountName = value;
		}
	}

	public string DiscountCode
	{
		get
		{
			return _DiscountCode;
		}
		set
		{
			_DiscountCode = value;
		}
	}

	public double DiscountDuration
	{
		get
		{
			return _DiscountDuration;
		}
		set
		{
			_DiscountDuration = value;
		}
	}

	public DateTime Discountstartdate
	{
		get
		{
			return _Discountstartdate;
		}
		set
		{
			_Discountstartdate = value;
		}
	}

	public DateTime DiscountEndDate
	{
		get
		{
			return _DiscountEndDate;
		}
		set
		{
			_DiscountEndDate = value;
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

	public string DiscountType
	{
		get
		{
			return _DiscountType;
		}
		set
		{
			_DiscountType = value;
		}
	}

	public string ChargedTo
	{
		get
		{
			return _ChargeTo;
		}
		set
		{
			_ChargeTo = value;
		}
	}

	public string WhichProducts
	{
		get
		{
			return _WhichProducts;
		}
		set
		{
			_WhichProducts = value;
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

	public string DiscountCategory
	{
		get
		{
			return _DiscountCategory;
		}
		set
		{
			_DiscountCategory = value;
		}
	}

	public string WhichShops
	{
		get
		{
			return _WhichShops;
		}
		set
		{
			_WhichShops = value;
		}
	}

	public string IsReadOnly
	{
		get
		{
			return Conversions.ToString(_ReadOnly);
		}
		set
		{
			_ReadOnly = Conversions.ToInteger(value);
		}
	}

	public string MktApplicableFor
	{
		get
		{
			return _MktApplicableFor;
		}
		set
		{
			_MktApplicableFor = value;
		}
	}

	public DateTime DiscountStartTime
	{
		get
		{
			return _DiscountStartTime;
		}
		set
		{
			_DiscountStartTime = value;
		}
	}

	public DateTime DiscountEndTime
	{
		get
		{
			return _DiscountEndTime;
		}
		set
		{
			_DiscountEndTime = value;
		}
	}

	public bool IsAllTime
	{
		get
		{
			return _IsAllTime;
		}
		set
		{
			_IsAllTime = value;
		}
	}

	public bool ClearGridPressed
	{
		get
		{
			return _ClearGridPressed;
		}
		set
		{
			_ClearGridPressed = value;
		}
	}

	public bool IsAllDays
	{
		get
		{
			return _IsAllDays;
		}
		set
		{
			_IsAllDays = value;
		}
	}

	public string DaysofWeeks
	{
		get
		{
			return _DaysofWeeks;
		}
		set
		{
			_DaysofWeeks = value;
		}
	}

	public long SelectedDiscID
	{
		get
		{
			return _SelectedDiscID;
		}
		set
		{
			_SelectedDiscID = value;
		}
	}

	public Shop Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public string ListOfSelectedShopId
	{
		get
		{
			return _ListOfSelectedShopId;
		}
		set
		{
			_ListOfSelectedShopId = value;
		}
	}

	public string ListOfSelectedProductIDs
	{
		get
		{
			return _ListOfSelectedProductIDs;
		}
		set
		{
			_ListOfSelectedProductIDs = value;
		}
	}

	public string ListOfSelectedDiscIDs
	{
		get
		{
			return _ListOfSelectedDiscIDs;
		}
		set
		{
			_ListOfSelectedDiscIDs = value;
		}
	}

	public string ListOfSelectedpDisTypeIDs
	{
		get
		{
			return _ListOfSelectedpDisTypeIDs;
		}
		set
		{
			_ListOfSelectedpDisTypeIDs = value;
		}
	}

	public string ListOfSelectedProductDisc
	{
		get
		{
			return _ListOfSelectedProductDisc;
		}
		set
		{
			_ListOfSelectedProductDisc = value;
		}
	}

	public string ListOfSelectedProductDiscType
	{
		get
		{
			return _ListOfSelectedProductDiscType;
		}
		set
		{
			_ListOfSelectedProductDiscType = value;
		}
	}

	public int DiscCase
	{
		get
		{
			return _DiscCase;
		}
		set
		{
			_DiscCase = value;
		}
	}

	public string SelectedDaysIDs
	{
		get
		{
			return _SelectedDaysIDs;
		}
		set
		{
			_SelectedDaysIDs = value;
		}
	}

	public string QtyDiscountConfiguration
	{
		get
		{
			return _QtyDiscountConfiguration;
		}
		set
		{
			_QtyDiscountConfiguration = value;
		}
	}

	public DataTable DtProducts
	{
		get
		{
			return _DtProducts;
		}
		set
		{
			_DtProducts = value;
		}
	}

	public DataTable DtShops
	{
		get
		{
			return _DtShops;
		}
		set
		{
			_DtShops = value;
		}
	}

	public ReportTemplate ReportTemplateOfX
	{
		get
		{
			return _ReportTemplateOfX;
		}
		set
		{
			_ReportTemplateOfX = value;
		}
	}

	public ReportTemplate ReportTemplateOfY
	{
		get
		{
			return _ReportTemplateOfY;
		}
		set
		{
			_ReportTemplateOfY = value;
		}
	}

	public bool IsCampaign
	{
		get
		{
			return _IsCampaign;
		}
		set
		{
			_IsCampaign = value;
		}
	}

	public DataTable DtCustomerType
	{
		get
		{
			return _DtCustomerType;
		}
		set
		{
			_DtCustomerType = value;
		}
	}

	public string WhichCustomerTYpe
	{
		get
		{
			return _WhichCustomerTYpe;
		}
		set
		{
			_WhichCustomerTYpe = value;
		}
	}

	public string ListOfSelectedCustomerTypeID
	{
		get
		{
			return _ListOfSelectedCustomerTypeID;
		}
		set
		{
			_ListOfSelectedCustomerTypeID = value;
		}
	}

	public DataTable DtProductsOfXCategory
	{
		get
		{
			return _DtProductsOfXCategory;
		}
		set
		{
			_DtProductsOfXCategory = value;
		}
	}

	public DataTable DtProductsOfYCategory
	{
		get
		{
			return _DtProductsOfYCategory;
		}
		set
		{
			_DtProductsOfYCategory = value;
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

	public DataTable DtProductsTier
	{
		get
		{
			return _DtProductsTier;
		}
		set
		{
			_DtProductsTier = value;
		}
	}

	public Discount()
	{
		_ExchangeRate = 1.0;
		_ActivityLog = new ActivityLog();
		_Shop = new Shop();
	}
}
