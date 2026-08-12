namespace Model;

public class ProductVariable5
{
	private int _Value_Addition_By_ID;

	private string _Name;

	private string _Code;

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

	public int Value_Addition_By_ID
	{
		get
		{
			return _Value_Addition_By_ID;
		}
		set
		{
			_Value_Addition_By_ID = value;
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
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

	public ProductVariable5()
	{
		_ActivityLog = new ActivityLog();
	}
}
