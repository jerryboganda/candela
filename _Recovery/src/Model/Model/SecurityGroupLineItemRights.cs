using System.Collections.Generic;

namespace Model;

public class SecurityGroupLineItemRights
{
	private int _GroupID;

	private List<LineItem> _LineItemID;

	private ActivityLog _ActivityLog;

	public int GroupID
	{
		get
		{
			return _GroupID;
		}
		set
		{
			_GroupID = value;
		}
	}

	public List<LineItem> LineItemID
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

	public SecurityGroupLineItemRights()
	{
		_ActivityLog = new ActivityLog();
		_LineItemID = new List<LineItem>();
	}
}
