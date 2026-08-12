using System;

namespace Model;

public class CustomerBasedNestedProductPrice
{
	private int _ShopBasedNestedPriceID;

	private int _CustomerID;

	private int _ProductItemID;

	private int _NestedItemID;

	private string _ParentProductCode;

	private string _ParentProductName;

	private double _ParentRetailPrice;

	private string _NestedCode;

	private string _NestedName;

	private double _NestedPrice;

	private double _NestedFactor;

	private double _Price;

	private DateTime _Lastupdate;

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

	public DateTime Lastupdate
	{
		get
		{
			return _Lastupdate;
		}
		set
		{
			_Lastupdate = value;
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

	public double NestedFactor
	{
		get
		{
			return _NestedFactor;
		}
		set
		{
			_NestedFactor = value;
		}
	}

	public double NestedPrice
	{
		get
		{
			return _NestedPrice;
		}
		set
		{
			_NestedPrice = value;
		}
	}

	public string NestedName
	{
		get
		{
			return _NestedName;
		}
		set
		{
			_NestedName = value;
		}
	}

	public string NestedCode
	{
		get
		{
			return _NestedCode;
		}
		set
		{
			_NestedCode = value;
		}
	}

	public double ParentRetailPrice
	{
		get
		{
			return _ParentRetailPrice;
		}
		set
		{
			_ParentRetailPrice = value;
		}
	}

	public int ShopBasedNestedPriceID
	{
		get
		{
			return _ShopBasedNestedPriceID;
		}
		set
		{
			_ShopBasedNestedPriceID = value;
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

	public int NestedItemID
	{
		get
		{
			return _NestedItemID;
		}
		set
		{
			_NestedItemID = value;
		}
	}

	public string ParentProductCode
	{
		get
		{
			return _ParentProductCode;
		}
		set
		{
			_ParentProductCode = value;
		}
	}

	public string ParentProductName
	{
		get
		{
			return _ParentProductName;
		}
		set
		{
			_ParentProductName = value;
		}
	}

	public CustomerBasedNestedProductPrice()
	{
		_ActivityLog = new ActivityLog();
	}
}
