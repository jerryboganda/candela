namespace Model;

public class Unit
{
	private int _UnitID;

	private string _UnitName;

	private string _UnitCode;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReadOnly;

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

	public int UnitID
	{
		get
		{
			return _UnitID;
		}
		set
		{
			_UnitID = value;
		}
	}

	public string UnitName
	{
		get
		{
			return _UnitName;
		}
		set
		{
			_UnitName = value;
		}
	}

	public string UnitCode
	{
		get
		{
			return _UnitCode;
		}
		set
		{
			_UnitCode = value;
		}
	}

	public int SortOrder
	{
		get
		{
			return _SortOrder;
		}
		set
		{
			_SortOrder = value;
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

	public bool IsReadOnly
	{
		get
		{
			return _IsReadOnly;
		}
		set
		{
			_IsReadOnly = value;
		}
	}

	public Unit()
	{
		_ActivityLog = new ActivityLog();
	}
}
