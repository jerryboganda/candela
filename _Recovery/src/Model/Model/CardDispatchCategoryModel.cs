namespace Model;

public class CardDispatchCategoryModel
{
	private int _CardDispatchID;

	private string _Name;

	private string _Remarks;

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

	public int CardDispatchID
	{
		get
		{
			return _CardDispatchID;
		}
		set
		{
			_CardDispatchID = value;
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

	public string Remarks
	{
		get
		{
			return _Remarks;
		}
		set
		{
			_Remarks = value;
		}
	}

	public CardDispatchCategoryModel()
	{
		_ActivityLog = new ActivityLog();
	}
}
