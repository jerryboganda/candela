using System;

namespace Model;

public class CustomerBasedProductPrice
{
	private int _CustomerBasedProdPriceID;

	private int _CustomerID;

	private int _SKUItemID;

	private string _SKUItemCode;

	private string _ProductName;

	private string _StrSelectdShopsID;

	private string _StrDeletedShopsID;

	private double _Price;

	private DateTime _LastUpdate;

	private ActivityLog _ActivityLog;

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

	public int CustomerBasedProdPriceID
	{
		get
		{
			return _CustomerBasedProdPriceID;
		}
		set
		{
			_CustomerBasedProdPriceID = value;
		}
	}

	public int CustomerID
	{
		get
		{
			return _CustomerID;
		}
		set
		{
			_CustomerID = value;
		}
	}

	public int SKUItemID
	{
		get
		{
			return _SKUItemID;
		}
		set
		{
			_SKUItemID = value;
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

	public string StrSelectdShopsID
	{
		get
		{
			return _StrSelectdShopsID;
		}
		set
		{
			_StrSelectdShopsID = value;
		}
	}

	public string StrDeletedShopsID
	{
		get
		{
			return _StrDeletedShopsID;
		}
		set
		{
			_StrDeletedShopsID = value;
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

	public DateTime LastUpdate
	{
		get
		{
			return _LastUpdate;
		}
		set
		{
			_LastUpdate = value;
		}
	}

	public CustomerBasedProductPrice()
	{
		_ActivityLog = new ActivityLog();
	}
}
