namespace Model;

public class ChangeProductNo
{
	private string _OldProductIdFrom;

	private string _OldProductIdTo;

	private string _NewProductIdFrom;

	private string _NewProductIdTo;

	private string _ChangeType;

	private int _CodeLength;

	private ActivityLog _ActivityLog;

	private int _ProductID;

	public int CodeLength
	{
		get
		{
			return _CodeLength;
		}
		set
		{
			_CodeLength = value;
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

	public string ChangeType
	{
		get
		{
			return _ChangeType;
		}
		set
		{
			_ChangeType = value;
		}
	}

	public string OldProductIdFrom
	{
		get
		{
			return _OldProductIdFrom;
		}
		set
		{
			_OldProductIdFrom = value;
		}
	}

	public string OldProductIdTo
	{
		get
		{
			return _OldProductIdTo;
		}
		set
		{
			_OldProductIdTo = value;
		}
	}

	public string NewProductIdFrom
	{
		get
		{
			return _NewProductIdFrom;
		}
		set
		{
			_NewProductIdFrom = value;
		}
	}

	public string NewProductIdTo
	{
		get
		{
			return _NewProductIdTo;
		}
		set
		{
			_NewProductIdTo = value;
		}
	}

	public int ProductID
	{
		get
		{
			return _ProductID;
		}
		set
		{
			_ProductID = value;
		}
	}

	public ChangeProductNo()
	{
		_ActivityLog = new ActivityLog();
	}
}
