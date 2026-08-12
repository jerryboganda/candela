namespace Model;

public class ProductVariable2
{
	private int _ProductVariable2ID;

	private int _LineItemID;

	private string _ProductVariable2Name;

	private string _ProductVariable2Code;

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

	public int ProductVariable2ID
	{
		get
		{
			return _ProductVariable2ID;
		}
		set
		{
			_ProductVariable2ID = value;
		}
	}

	public int LineItemID
	{
		get
		{
			return _LineItemID;
		}
		set
		{
			_LineItemID = value;
		}
	}

	public string ProductVariable2Name
	{
		get
		{
			return _ProductVariable2Name;
		}
		set
		{
			_ProductVariable2Name = value;
		}
	}

	public string ProductVariable2Code
	{
		get
		{
			return _ProductVariable2Code;
		}
		set
		{
			_ProductVariable2Code = value;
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

	public ProductVariable2()
	{
		_ActivityLog = new ActivityLog();
	}
}
