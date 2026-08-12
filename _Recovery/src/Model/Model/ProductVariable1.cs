namespace Model;

public class ProductVariable1
{
	private int _ProductVariable1ID;

	private int _LineItemID;

	private string _ProductVariable1Name;

	private string _ProductVariable1Code;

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

	public int ProductVariable1ID
	{
		get
		{
			return _ProductVariable1ID;
		}
		set
		{
			_ProductVariable1ID = value;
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

	public string ProductVariable1Name
	{
		get
		{
			return _ProductVariable1Name;
		}
		set
		{
			_ProductVariable1Name = value;
		}
	}

	public string ProductVariable1Code
	{
		get
		{
			return _ProductVariable1Code;
		}
		set
		{
			_ProductVariable1Code = value;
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

	public ProductVariable1()
	{
		_ActivityLog = new ActivityLog();
	}
}
