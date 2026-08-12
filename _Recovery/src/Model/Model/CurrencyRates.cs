using System;

namespace Model;

[Serializable]
public class CurrencyRates
{
	private int _CurrencyRateID;

	private int _CurrencyID;

	private string __CurrencyName;

	private double _ExchangeRate;

	private double _BaseToCurrency;

	private DateTime _StartDate;

	private DateTime _EndDate;

	private DateTime _lastUpdated;

	private bool _ShowHistory;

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

	public int CurrencyRateID
	{
		get
		{
			return _CurrencyRateID;
		}
		set
		{
			_CurrencyRateID = value;
		}
	}

	public int CurrencyID
	{
		get
		{
			return _CurrencyID;
		}
		set
		{
			_CurrencyID = value;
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

	public string CurrencyName
	{
		get
		{
			return __CurrencyName;
		}
		set
		{
			__CurrencyName = value;
		}
	}

	public double BaseToCurrency
	{
		get
		{
			return _BaseToCurrency;
		}
		set
		{
			_BaseToCurrency = value;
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

	public DateTime lastUpdated
	{
		get
		{
			return _lastUpdated;
		}
		set
		{
			_lastUpdated = value;
		}
	}

	public bool ShowHistory
	{
		get
		{
			return _ShowHistory;
		}
		set
		{
			_ShowHistory = value;
		}
	}

	public CurrencyRates()
	{
		__CurrencyName = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
