using System;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace DAL;
public class CustomerANDVendorAccounts
{
	private int _EntitiyTransactionID;

	private Shop _Shop;

	private double _NetTotal;

	private DateTime _TransactionDate;

	private string _TransactionComments;

	private int _Action;

	private int _AccountId;

	private string _TransactionEntity;

	private int _TransactionMode;

	private SecurityUser _User;

	private ActivityLog _ActivityLog;

	private bool _IsEntityDeleting;

	public int AccountId
	{
		get
		{
			return _AccountId;
		}
		set
		{
			_AccountId = value;
		}
	}

	public bool IsEntityDeleting
	{
		get
		{
			return _IsEntityDeleting;
		}
		set
		{
			_IsEntityDeleting = value;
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

	public int TransactionMode
	{
		get
		{
			return _TransactionMode;
		}
		set
		{
			_TransactionMode = value;
		}
	}

	public string TransactionEntity
	{
		get
		{
			return _TransactionEntity;
		}
		set
		{
			_TransactionEntity = value;
		}
	}

	public int Action
	{
		get
		{
			return _Action;
		}
		set
		{
			_Action = value;
		}
	}

	public string TransactionComments
	{
		get
		{
			return _TransactionComments;
		}
		set
		{
			_TransactionComments = value;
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

	public double NetTotal
	{
		get
		{
			return _NetTotal;
		}
		set
		{
			_NetTotal = value;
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

	public int EntityTransactionID
	{
		get
		{
			return _EntitiyTransactionID;
		}
		set
		{
			_EntitiyTransactionID = value;
		}
	}

	public CustomerANDVendorAccounts()
	{
		_EntitiyTransactionID = 0;
		_NetTotal = 0.0;
		_TransactionComments = string.Empty;
		_Action = 1;
		_AccountId = 0;
		_TransactionEntity = string.Empty;
		_TransactionMode = 1;
		_IsEntityDeleting = false;
	}
}
