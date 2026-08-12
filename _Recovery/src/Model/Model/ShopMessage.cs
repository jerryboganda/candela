using System;

namespace Model;

public class ShopMessage
{
	private DateTime _MessageDate;

	private int _MessageID;

	private int _MessageStatus;

	private string _MessageContext;

	private string _MessageTo;

	private string _MessageFrom;

	private ActivityLog _ActivityLog;

	private string _ShopIDs;

	private DateTime _FromDate;

	private DateTime _ToDate;

	public int MessageID
	{
		get
		{
			return _MessageID;
		}
		set
		{
			_MessageID = value;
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

	public string ShopIDs
	{
		get
		{
			return _ShopIDs;
		}
		set
		{
			_ShopIDs = value;
		}
	}

	public DateTime FromDate
	{
		get
		{
			return _FromDate;
		}
		set
		{
			_FromDate = value;
		}
	}

	public DateTime ToDate
	{
		get
		{
			return _ToDate;
		}
		set
		{
			_ToDate = value;
		}
	}

	public string MessageFrom
	{
		get
		{
			return _MessageFrom;
		}
		set
		{
			_MessageFrom = value;
		}
	}

	public string MessageTo
	{
		get
		{
			return _MessageTo;
		}
		set
		{
			_MessageTo = value;
		}
	}

	public string MessageContext
	{
		get
		{
			return _MessageContext;
		}
		set
		{
			_MessageContext = value;
		}
	}

	public int MessageStatus
	{
		get
		{
			return _MessageStatus;
		}
		set
		{
			_MessageStatus = value;
		}
	}

	public DateTime MessageDate
	{
		get
		{
			return _MessageDate;
		}
		set
		{
			_MessageDate = value;
		}
	}

	public ShopMessage()
	{
		_ActivityLog = new ActivityLog();
	}
}
