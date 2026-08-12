using System;

namespace Model;

public class AlternateBarcodePrice
{
	private int _AlternateBarcodePriceID;

	private DateTime _startDate;

	private DateTime _endDate;

	private double _Price;

	private ActivityLog _ActivityLog;

	public int AlternateBarcodePriceID
	{
		get
		{
			return _AlternateBarcodePriceID;
		}
		set
		{
			_AlternateBarcodePriceID = value;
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

	public AlternateBarcodePrice()
	{
		_ActivityLog = new ActivityLog();
	}
}
