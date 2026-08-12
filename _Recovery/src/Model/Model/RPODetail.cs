namespace Model;

public class RPODetail
{
	private int _rpo_detail_id;

	private int _rpo_id;

	private int _product_item_id;

	private double _rpo_qty;

	private double _shop_qty;

	private double _final_qty;

	private string _Comments;

	private double _Product_Unit_Price;

	private string _Purchase_Unit;

	private double _Purchase_factor;

	private double _Net_Unit_Rate;

	private double _SaleTax;

	private double _Product_Retail_Price;

	private string _Supplier_Article_code;

	private int _shop_id;

	private string _UserType;

	private double _ExchangeRate;

	private ActivityLog _ActivityLog;

	private double _Sampling;

	private double _Scheme;

	private double _TotalSaleTax;

	private bool _TaxAtRetailPrice;

	private double _SaleTaxPercent;

	private double _DiscPerc;

	private double _DiscValue;

	private double _DiscTotal;

	private double _StoreInv;

	private double _STRIntransit;

	private double _InvLevel;

	private double _POIntransit;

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

	public string UserType
	{
		get
		{
			return _UserType;
		}
		set
		{
			_UserType = value;
		}
	}

	public int rpo_detail_id
	{
		get
		{
			return _rpo_detail_id;
		}
		set
		{
			_rpo_detail_id = value;
		}
	}

	public int rpo_id
	{
		get
		{
			return _rpo_id;
		}
		set
		{
			_rpo_id = value;
		}
	}

	public int product_item_id
	{
		get
		{
			return _product_item_id;
		}
		set
		{
			_product_item_id = value;
		}
	}

	public double rpo_qty
	{
		get
		{
			return _rpo_qty;
		}
		set
		{
			_rpo_qty = value;
		}
	}

	public double shop_qty
	{
		get
		{
			return _shop_qty;
		}
		set
		{
			_shop_qty = value;
		}
	}

	public double final_qty
	{
		get
		{
			return _final_qty;
		}
		set
		{
			_final_qty = value;
		}
	}

	public double Sampling
	{
		get
		{
			return _Sampling;
		}
		set
		{
			_Sampling = value;
		}
	}

	public double Scheme
	{
		get
		{
			return _Scheme;
		}
		set
		{
			_Scheme = value;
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

	public double Product_Unit_Price
	{
		get
		{
			return _Product_Unit_Price;
		}
		set
		{
			_Product_Unit_Price = value;
		}
	}

	public string Purchase_Unit
	{
		get
		{
			return _Purchase_Unit;
		}
		set
		{
			_Purchase_Unit = value;
		}
	}

	public double Purchase_factor
	{
		get
		{
			return _Purchase_factor;
		}
		set
		{
			_Purchase_factor = value;
		}
	}

	public double Net_Unit_Rate
	{
		get
		{
			return _Net_Unit_Rate;
		}
		set
		{
			_Net_Unit_Rate = value;
		}
	}

	public double SaleTax
	{
		get
		{
			return _SaleTax;
		}
		set
		{
			_SaleTax = value;
		}
	}

	public double SaleTaxPercent
	{
		get
		{
			return _SaleTaxPercent;
		}
		set
		{
			_SaleTaxPercent = value;
		}
	}

	public double Product_Retail_Price
	{
		get
		{
			return _Product_Retail_Price;
		}
		set
		{
			_Product_Retail_Price = value;
		}
	}

	public string Supplier_Article_code
	{
		get
		{
			return _Supplier_Article_code;
		}
		set
		{
			_Supplier_Article_code = value;
		}
	}

	public int shop_id
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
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

	public double TotalSaleTax
	{
		get
		{
			return _TotalSaleTax;
		}
		set
		{
			_TotalSaleTax = value;
		}
	}

	public bool TaxAtRetailPrice
	{
		get
		{
			return _TaxAtRetailPrice;
		}
		set
		{
			_TaxAtRetailPrice = value;
		}
	}

	public double DiscPerc
	{
		get
		{
			return _DiscPerc;
		}
		set
		{
			_DiscPerc = value;
		}
	}

	public double DiscValue
	{
		get
		{
			return _DiscValue;
		}
		set
		{
			_DiscValue = value;
		}
	}

	public double DiscTotal
	{
		get
		{
			return _DiscTotal;
		}
		set
		{
			_DiscTotal = value;
		}
	}

	public double StoreInv
	{
		get
		{
			return _StoreInv;
		}
		set
		{
			_StoreInv = value;
		}
	}

	public double STRIntransit
	{
		get
		{
			return _STRIntransit;
		}
		set
		{
			_STRIntransit = value;
		}
	}

	public double InvLevel
	{
		get
		{
			return _InvLevel;
		}
		set
		{
			_InvLevel = value;
		}
	}

	public double POIntransit
	{
		get
		{
			return _POIntransit;
		}
		set
		{
			_POIntransit = value;
		}
	}

	public RPODetail()
	{
		_ExchangeRate = 1.0;
		_TaxAtRetailPrice = false;
		_ActivityLog = new ActivityLog();
	}
}
