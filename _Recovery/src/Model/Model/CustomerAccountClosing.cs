using System;

namespace Model;

public class CustomerAccountClosing
{
	private int _MemberClosingID;

	private Customer _Customer;

	private Shop _Shop;

	private DateTime _ClosingDate;

	private double _ClosingBalance;

	private string _Comments;

	private DateTime _TransactionTime;

	private ActivityLog _ActivityLog;

	private DateTime _LastClosingDate;

	private double _LastClosingBalance;

	private double _TotalSalesAmount;

	private double _ReceiptAmount;

	private double _PayAmount;

	private double _ExchangeRate;

	public double ExchanageRate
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

	public double PayAmount
	{
		get
		{
			return _PayAmount;
		}
		set
		{
			_PayAmount = value;
		}
	}

	public double ReceiptAmount
	{
		get
		{
			return _ReceiptAmount;
		}
		set
		{
			_ReceiptAmount = value;
		}
	}

	public double TotalSalesAmount
	{
		get
		{
			return _TotalSalesAmount;
		}
		set
		{
			_TotalSalesAmount = value;
		}
	}

	public double LastClosingBalance
	{
		get
		{
			return _LastClosingBalance;
		}
		set
		{
			_LastClosingBalance = value;
		}
	}

	public DateTime LastClosingDate
	{
		get
		{
			return _LastClosingDate;
		}
		set
		{
			_LastClosingDate = value;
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

	public DateTime TransactionTime
	{
		get
		{
			return _TransactionTime;
		}
		set
		{
			_TransactionTime = value;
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

	public double ClosingBalance
	{
		get
		{
			return _ClosingBalance;
		}
		set
		{
			_ClosingBalance = value;
		}
	}

	public DateTime ClosingDate
	{
		get
		{
			return _ClosingDate;
		}
		set
		{
			_ClosingDate = value;
		}
	}

	public Shop Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public Customer Customer
	{
		get
		{
			return _Customer;
		}
		set
		{
			_Customer = value;
		}
	}

	public int MemberClosingID
	{
		get
		{
			return _MemberClosingID;
		}
		set
		{
			_MemberClosingID = value;
		}
	}

	public double CalCulateClosingBalance => _LastClosingBalance + _TotalSalesAmount + _PayAmount - _ReceiptAmount;

	public CustomerAccountClosing()
	{
		_LastClosingDate = DateTime.MinValue;
		_LastClosingBalance = -1.0;
		_TotalSalesAmount = 0.0;
		_ReceiptAmount = 0.0;
		_PayAmount = 0.0;
		_ExchangeRate = 1.0;
	}
}
