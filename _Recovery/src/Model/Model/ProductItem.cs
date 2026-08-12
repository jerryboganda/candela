namespace Model;

public class ProductItem
{
	private int _productItemID;

	private int _productID;

	private int _sizeID;

	private int _productCombinitionID;

	private double _avgCostPrice;

	private int _combinitionID;

	private string _CustomerSKUCode;

	private string _CustomerSKUCode2;

	private string _CustomerSKUCode3;

	private string _CustomerSKUCode4;

	private string _CustomerSKUCode5;

	private ActivityLog _ActivityLog;

	private string _productCode;

	public int ProductItemID
	{
		get
		{
			return _productItemID;
		}
		set
		{
			_productItemID = value;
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

	public int SizeID
	{
		get
		{
			return _sizeID;
		}
		set
		{
			_sizeID = value;
		}
	}

	public int ProductCombinitionID
	{
		get
		{
			return _productCombinitionID;
		}
		set
		{
			_productCombinitionID = value;
		}
	}

	public double AvgCostPrice
	{
		get
		{
			return _avgCostPrice;
		}
		set
		{
			_avgCostPrice = value;
		}
	}

	public int CombinitionID
	{
		get
		{
			return _combinitionID;
		}
		set
		{
			_combinitionID = value;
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

	public string CustomerSKUCode
	{
		get
		{
			return _CustomerSKUCode;
		}
		set
		{
			_CustomerSKUCode = value;
		}
	}

	public string CustomerSKUCode2
	{
		get
		{
			return _CustomerSKUCode2;
		}
		set
		{
			_CustomerSKUCode2 = value;
		}
	}

	public string CustomerSKUCode3
	{
		get
		{
			return _CustomerSKUCode3;
		}
		set
		{
			_CustomerSKUCode3 = value;
		}
	}

	public string CustomerSKUCode4
	{
		get
		{
			return _CustomerSKUCode4;
		}
		set
		{
			_CustomerSKUCode4 = value;
		}
	}

	public string CustomerSKUCode5
	{
		get
		{
			return _CustomerSKUCode5;
		}
		set
		{
			_CustomerSKUCode5 = value;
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

	public ProductItem()
	{
		_ActivityLog = new ActivityLog();
	}
}
