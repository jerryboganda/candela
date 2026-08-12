using System;

namespace Model;

public class SupplierAccountClosing
{
	private int _ID;

	private Supplier _Supplier;

	private double _ExchangeRate;

	private DateTime _ClosingDate;

	private double _ClosingBalance;

	private string _Comments;

	private SecurityUser _User;

	private ActivityLog _ActivityLog;

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	public Supplier Supplier
	{
		get
		{
			return _Supplier;
		}
		set
		{
			_Supplier = value;
		}
	}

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

	public SecurityUser User
	{
		get
		{
			return _User;
		}
		set
		{
			_User = value;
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

	public SupplierAccountClosing()
	{
		_ID = 0;
		_ClosingBalance = 0.0;
		_Comments = string.Empty;
	}
}
