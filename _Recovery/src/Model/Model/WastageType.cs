using System;

namespace Model;

public class WastageType
{
	private int _WastageTypeId;

	private int _LineItemId;

	private string _WastageType;

	private string _WastageCode;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReadOnly;

	private int _EnteredUserId;

	private DateTime _EnteredDate;

	private int _EditedUserId;

	private DateTime _EditedDate;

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

	public int WastageTypeId
	{
		get
		{
			return _WastageTypeId;
		}
		set
		{
			_WastageTypeId = value;
		}
	}

	public int LineItemId
	{
		get
		{
			return _LineItemId;
		}
		set
		{
			_LineItemId = value;
		}
	}

	public string WastageTypeName
	{
		get
		{
			return _WastageType;
		}
		set
		{
			_WastageType = value;
		}
	}

	public string WastageCode
	{
		get
		{
			return _WastageCode;
		}
		set
		{
			_WastageCode = value;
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

	public int EnteredUserId
	{
		get
		{
			return _EnteredUserId;
		}
		set
		{
			_EnteredUserId = value;
		}
	}

	public DateTime EnteredDate
	{
		get
		{
			return _EnteredDate;
		}
		set
		{
			_EnteredDate = value;
		}
	}

	public int EditedUserId
	{
		get
		{
			return _EditedUserId;
		}
		set
		{
			_EditedUserId = value;
		}
	}

	public DateTime EditedDate
	{
		get
		{
			return _EditedDate;
		}
		set
		{
			_EditedDate = value;
		}
	}

	public WastageType()
	{
		_ActivityLog = new ActivityLog();
	}
}
