using System;
using System.Collections.Generic;

namespace Model;

public class ProductPrice
{
	private int _productPriceID;

	private double _productPrice;

	private DateTime _startDate;

	private DateTime _endDate;

	private string _ISReadonly;

	private int _productItemID;

	private int _productID;

	private List<ProductItem> _productItems;

	private string _Action;

	private double _RRP;

	private ActivityLog _ActivityLog;

	private string _productCode;

	public int ProductPriceID
	{
		get
		{
			return _productPriceID;
		}
		set
		{
			_productPriceID = value;
		}
	}

	public double Price
	{
		get
		{
			return _productPrice;
		}
		set
		{
			_productPrice = value;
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

	public DateTime StartDate
	{
		get
		{
			return _startDate;
		}
		set
		{
			_startDate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return _endDate;
		}
		set
		{
			_endDate = value;
		}
	}

	public string IsReadonly
	{
		get
		{
			return _ISReadonly;
		}
		set
		{
			_ISReadonly = value;
		}
	}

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

	public string Action
	{
		get
		{
			return _Action;
		}
		set
		{
			_Action = value;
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

	public ProductPrice()
	{
		_ActivityLog = new ActivityLog();
	}
}
