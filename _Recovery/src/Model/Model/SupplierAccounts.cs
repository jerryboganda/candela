using System;

namespace Model;

public class SupplierAccounts
{
	private int _supp_account_id;

	private int _shop_id;

	private int _supplier_id;

	private double _amount;

	private int _transaction_id;

	private string _transaction_type;

	private DateTime _tranaction_date;

	private bool _cheque_bounce_status;

	private Guid _rowguid;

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

	public int supp_account_id
	{
		get
		{
			return _supp_account_id;
		}
		set
		{
			_supp_account_id = value;
		}
	}

	public int shop_id
	{
		get
		{
			return _shop_id;
		}
		set
		{
			_shop_id = value;
		}
	}

	public int supplier_id
	{
		get
		{
			return _supplier_id;
		}
		set
		{
			_supplier_id = value;
		}
	}

	public double amount
	{
		get
		{
			return _amount;
		}
		set
		{
			_amount = value;
		}
	}

	public int transaction_id
	{
		get
		{
			return _transaction_id;
		}
		set
		{
			_transaction_id = value;
		}
	}

	public string transaction_type
	{
		get
		{
			return _transaction_type;
		}
		set
		{
			_transaction_type = value;
		}
	}

	public DateTime tranaction_date
	{
		get
		{
			return _tranaction_date;
		}
		set
		{
			_tranaction_date = value;
		}
	}

	public bool cheque_bounce_status
	{
		get
		{
			return _cheque_bounce_status;
		}
		set
		{
			_cheque_bounce_status = value;
		}
	}

	public Guid rowguid
	{
		get
		{
			return _rowguid;
		}
		set
		{
			_rowguid = value;
		}
	}

	public SupplierAccounts()
	{
		_ActivityLog = new ActivityLog();
	}
}
