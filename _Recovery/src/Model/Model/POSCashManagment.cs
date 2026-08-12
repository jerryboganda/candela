using System;

namespace Model;

public class POSCashManagment
{
	private int _POsCashMAnagementID;

	private int _ShopID;

	private int _ShopClosingID;

	private DateTime _POSDate;

	private double _CashCounted;

	private double _CashSubmitted;

	private double _ClosingCash;

	private string _Notes;

	private bool _IsClosed;

	private POSCashManagmentDetail _Detail;

	private ActivityLog _ActivityLog;

	private string _POSCode;

	private double _Opening;

	private double _NetSales;

	private DateTime _OpeningTime;

	private double _CashReceived;

	private double _CashSkimmed;

	private int _UserID;

	private double _ExchangeRate;

	public double CashDifference => _CashCounted - (_Opening + _CashReceived + _NetSales - _CashSkimmed);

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

	public double CashReceived
	{
		get
		{
			return _CashReceived;
		}
		set
		{
			_CashReceived = value;
		}
	}

	public double CashSkimmed
	{
		get
		{
			return _CashSkimmed;
		}
		set
		{
			_CashSkimmed = value;
		}
	}

	public DateTime OpeningTime
	{
		get
		{
			return _OpeningTime;
		}
		set
		{
			_OpeningTime = value;
		}
	}

	public double NetSales
	{
		get
		{
			return _NetSales;
		}
		set
		{
			_NetSales = value;
		}
	}

	public double Opening
	{
		get
		{
			return _Opening;
		}
		set
		{
			_Opening = value;
		}
	}

	public string POSCode
	{
		get
		{
			return _POSCode;
		}
		set
		{
			_POSCode = value;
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

	public POSCashManagmentDetail Detail
	{
		get
		{
			return _Detail;
		}
		set
		{
			_Detail = value;
		}
	}

	public int PosCashManagementID
	{
		get
		{
			return _POsCashMAnagementID;
		}
		set
		{
			_POsCashMAnagementID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public int ShopClosingID
	{
		get
		{
			return _ShopClosingID;
		}
		set
		{
			_ShopClosingID = value;
		}
	}

	public DateTime POSDate
	{
		get
		{
			return _POSDate;
		}
		set
		{
			_POSDate = value;
		}
	}

	public double CashCounted
	{
		get
		{
			return _CashCounted;
		}
		set
		{
			_CashCounted = value;
		}
	}

	public double CashSubmitted
	{
		get
		{
			return _CashSubmitted;
		}
		set
		{
			_CashSubmitted = value;
		}
	}

	public double ClosingCash
	{
		get
		{
			return _ClosingCash;
		}
		set
		{
			_ClosingCash = value;
		}
	}

	public string Notes
	{
		get
		{
			return _Notes;
		}
		set
		{
			_Notes = value;
		}
	}

	public bool IsClosed
	{
		get
		{
			return _IsClosed;
		}
		set
		{
			_IsClosed = value;
		}
	}

	public int UserID
	{
		get
		{
			return _UserID;
		}
		set
		{
			_UserID = value;
		}
	}

	public POSCashManagment()
	{
		_ExchangeRate = 1.0;
	}
}
