using System;

namespace Model;

[Serializable]
public class ShopPriority
{
	private int _ShopPriorityID;

	private string _ShopPriorityName;

	private string _ShopPriorityCode;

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

	public int ShopPriorityID
	{
		get
		{
			return _ShopPriorityID;
		}
		set
		{
			_ShopPriorityID = value;
		}
	}

	public string ShopPriorityName
	{
		get
		{
			return _ShopPriorityName;
		}
		set
		{
			_ShopPriorityName = value;
		}
	}

	public string ShopPriorityCode
	{
		get
		{
			return _ShopPriorityCode;
		}
		set
		{
			_ShopPriorityCode = value;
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

	public ShopPriority()
	{
		_ShopPriorityID = 0;
		_ShopPriorityName = string.Empty;
		_ShopPriorityCode = string.Empty;
		_SortOrder = 0;
		_Comments = string.Empty;
		_IsReadOnly = false;
		_ActivityLog = new ActivityLog();
	}
}
