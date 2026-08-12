using System;

namespace Model;

[Serializable]
public class Area
{
	private int _CityAreaID;

	private int _CityID;

	private string _AreaName;

	private string _AreaCode;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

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

	public int CityAreaID
	{
		get
		{
			return _CityAreaID;
		}
		set
		{
			_CityAreaID = value;
		}
	}

	public int CityID
	{
		get
		{
			return _CityID;
		}
		set
		{
			_CityID = value;
		}
	}

	public string AreaName
	{
		get
		{
			return _AreaName;
		}
		set
		{
			_AreaName = value;
		}
	}

	public string AreaCode
	{
		get
		{
			return _AreaCode;
		}
		set
		{
			_AreaCode = value;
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

	public int EnteredBy
	{
		get
		{
			return _EnteredBy;
		}
		set
		{
			_EnteredBy = value;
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

	public int EditedBy
	{
		get
		{
			return _EditedBy;
		}
		set
		{
			_EditedBy = value;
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

	public Area()
	{
		_ActivityLog = new ActivityLog();
	}
}
