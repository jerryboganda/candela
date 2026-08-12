using System;
using System.Runtime.CompilerServices;

namespace Model;

public class SupplierLedger
{
	private object _SupplierAccountID;

	private Shop _Shop;

	private Supplier _Supplier;

	private double _Amount;

	private int _TransactionID;

	private string _TransactionType;

	private DateTime _TransactionDate;

	private bool _ChequeBounce;

	private ActivityLog _ActivityLog;

	private double _ExchangeRate;

	private double _CashAmount;

	private string _Source;

	public string Source
	{
		get
		{
			return _Source;
		}
		set
		{
			_Source = value;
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

	public bool ChequeBounce
	{
		get
		{
			return _ChequeBounce;
		}
		set
		{
			_ChequeBounce = value;
		}
	}

	public DateTime TransactionDate
	{
		get
		{
			return _TransactionDate;
		}
		set
		{
			_TransactionDate = value;
		}
	}

	public string TransactionType
	{
		get
		{
			return _TransactionType;
		}
		set
		{
			_TransactionType = value;
		}
	}

	public int TransactionID
	{
		get
		{
			return _TransactionID;
		}
		set
		{
			_TransactionID = value;
		}
	}

	public double Amount
	{
		get
		{
			return _Amount;
		}
		set
		{
			_Amount = value;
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

	public object SupplierAccountID
	{
		get
		{
			return _SupplierAccountID;
		}
		set
		{
			_SupplierAccountID = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public double CashAmount
	{
		get
		{
			return _CashAmount;
		}
		set
		{
			_CashAmount = value;
		}
	}

	public SupplierLedger()
	{
		_Amount = 0.0;
		_TransactionID = 0;
		_ChequeBounce = false;
		_CashAmount = 0.0;
	}
}
