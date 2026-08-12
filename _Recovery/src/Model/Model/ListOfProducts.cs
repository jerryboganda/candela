using System;

namespace Model;

public class ListOfProducts
{
	private int _ProductItemID;

	private DateTime _BlockedTime;

	private int _UserID;

	private string _BlockedState;

	private ActivityLog _ActivityLog;

	public ActivityLog ActivitiyLog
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

	public int ProductItemID
	{
		get
		{
			return _ProductItemID;
		}
		set
		{
			_ProductItemID = value;
		}
	}

	public DateTime BlockedTime
	{
		get
		{
			return _BlockedTime;
		}
		set
		{
			_BlockedTime = value;
		}
	}

	public int UserID
	{
		get
		{
			return _UserID;
		}
		set
		{
			_UserID = value;
		}
	}

	public string BlockedState
	{
		get
		{
			return _BlockedState;
		}
		set
		{
			_BlockedState = value;
		}
	}

	public ListOfProducts()
	{
		_ActivityLog = new ActivityLog();
	}
}
