using System;

namespace Model;

public class SetProductRetailPrice
{
	private int _PriceID;

	private double _Price;

	private DateTime _StartDate;

	private DateTime _EndDate;

	private int _ProductItemID;

	private ActivityLog _ActivityLog;

	private string _productCode;

	private double _RRP;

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

	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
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

	public int PriceID
	{
		get
		{
			return _PriceID;
		}
		set
		{
			_PriceID = value;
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

	public SetProductRetailPrice()
	{
		_PriceID = 0;
		_Price = 0.0;
		_ProductItemID = 0;
		_RRP = 0.0;
	}
}
