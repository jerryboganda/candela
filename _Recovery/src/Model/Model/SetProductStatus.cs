namespace Model;

public class SetProductStatus
{
	private ActivityLog _ActivityLog;

	private int _Status;

	private string _ProductList;

	public string ProductList
	{
		get
		{
			return _ProductList;
		}
		set
		{
			_ProductList = value;
		}
	}

	public int Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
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

	public SetProductStatus()
	{
		_ActivityLog = new ActivityLog();
	}
}
