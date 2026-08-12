using System;

namespace Model;

public class CustomerType
{
	private int _customer_type_id;

	private string _customer_type_name;

	private string _customer_type_code;

	private double _discount_percentage;

	private string _percentage_code;

	private bool _IsVisibleOnAllShops;

	private string _comments;

	private string _readonly;

	private int _sort_order;

	private int _default_type;

	private ActivityLog _ActivityLog;

	private int _EarningPointsPercentage;

	private bool _IsActive;

	private int _TypeCategoryID;

	private bool _IsSecurityOn;

	private bool _IsRedCardType;

	private bool _IsAutoActivate;

	private bool _IsWholeSale;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

	private int _DiscountDuration;

	private bool _IsEmployeeDisc;

	private decimal _PurchaseLimit;

	private decimal _QtyLimit;

	private int _DurationMonths;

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

	public int customer_type_id
	{
		get
		{
			return _customer_type_id;
		}
		set
		{
			_customer_type_id = value;
		}
	}

	public int TypeCategoryID
	{
		get
		{
			return _TypeCategoryID;
		}
		set
		{
			_TypeCategoryID = value;
		}
	}

	public bool IsVisibleONAllShops
	{
		get
		{
			return _IsVisibleOnAllShops;
		}
		set
		{
			_IsVisibleOnAllShops = value;
		}
	}

	public bool IsActive
	{
		get
		{
			return _IsActive;
		}
		set
		{
			_IsActive = value;
		}
	}

	public bool IsWholeSale
	{
		get
		{
			return _IsWholeSale;
		}
		set
		{
			_IsWholeSale = value;
		}
	}

	public string customer_type_name
	{
		get
		{
			return _customer_type_name;
		}
		set
		{
			_customer_type_name = value;
		}
	}

	public string customer_type_code
	{
		get
		{
			return _customer_type_code;
		}
		set
		{
			_customer_type_code = value;
		}
	}

	public double discount_percentage
	{
		get
		{
			return _discount_percentage;
		}
		set
		{
			_discount_percentage = value;
		}
	}

	public string percentage_code
	{
		get
		{
			return _percentage_code;
		}
		set
		{
			_percentage_code = value;
		}
	}

	public string comments
	{
		get
		{
			return _comments;
		}
		set
		{
			_comments = value;
		}
	}

	public string isReadonly
	{
		get
		{
			return _readonly;
		}
		set
		{
			_readonly = value;
		}
	}

	public int sort_order
	{
		get
		{
			return _sort_order;
		}
		set
		{
			_sort_order = value;
		}
	}

	public int default_type
	{
		get
		{
			return _default_type;
		}
		set
		{
			_default_type = value;
		}
	}

	public int EarningPointsPercentage
	{
		get
		{
			return _EarningPointsPercentage;
		}
		set
		{
			_EarningPointsPercentage = value;
		}
	}

	public int IsSecurityOn
	{
		get
		{
			return 0 - (_IsSecurityOn ? 1 : 0);
		}
		set
		{
			_IsSecurityOn = value != 0;
		}
	}

	public bool IsRedCardType
	{
		get
		{
			return _IsRedCardType;
		}
		set
		{
			_IsRedCardType = value;
		}
	}

	public bool IsAutoActivate
	{
		get
		{
			return _IsAutoActivate;
		}
		set
		{
			_IsAutoActivate = value;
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

	public int DiscountDuration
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

	public bool IsEmployeeDisc
	{
		get
		{
			return _IsEmployeeDisc;
		}
		set
		{
			_IsEmployeeDisc = value;
		}
	}

	public decimal PurchaseLimit
	{
		get
		{
			return _PurchaseLimit;
		}
		set
		{
			_PurchaseLimit = value;
		}
	}

	public decimal QtyLimit
	{
		get
		{
			return _QtyLimit;
		}
		set
		{
			_QtyLimit = value;
		}
	}

	public int DurationMonths
	{
		get
		{
			return _DurationMonths;
		}
		set
		{
			_DurationMonths = value;
		}
	}

	public CustomerType()
	{
		_ActivityLog = new ActivityLog();
	}
}
