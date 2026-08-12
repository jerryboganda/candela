using System;

namespace Model;

public class ShopOpeningBalance
{
	private int _ShopOpenBalanceID;

	private DateTime _Dated;

	private double _OpeningBalance;

	private int _DailyTransactionClosed;

	private int _ShopID;

	private double _CashDifference;

	private double _ClosingBalance;

	private string _Comments;

	private int _FranchiseClosingPayableToHO;

	private DateTime _TransactionTime;

	private int _SDRRefID;

	private bool _IsValidToCloseAccount;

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

	public int ShopOpenBalanceID
	{
		get
		{
			return _ShopOpenBalanceID;
		}
		set
		{
			_ShopOpenBalanceID = value;
		}
	}

	public DateTime Dated
	{
		get
		{
			return _Dated;
		}
		set
		{
			_Dated = value;
		}
	}

	public double OpeningBalance
	{
		get
		{
			return _OpeningBalance;
		}
		set
		{
			_OpeningBalance = value;
		}
	}

	public int DailyTransactionClosed
	{
		get
		{
			return _DailyTransactionClosed;
		}
		set
		{
			_DailyTransactionClosed = value;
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

	public double CashDifference
	{
		get
		{
			return _CashDifference;
		}
		set
		{
			_CashDifference = value;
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

	public int FranchiseClosingPayableToHO
	{
		get
		{
			return _FranchiseClosingPayableToHO;
		}
		set
		{
			_FranchiseClosingPayableToHO = value;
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

	public int SDRRefID
	{
		get
		{
			return _SDRRefID;
		}
		set
		{
			_SDRRefID = value;
		}
	}

	public bool IsValidToCloseAccount
	{
		get
		{
			return _IsValidToCloseAccount;
		}
		set
		{
			_IsValidToCloseAccount = value;
		}
	}

	public ShopOpeningBalance()
	{
		_ActivityLog = new ActivityLog();
	}
}
