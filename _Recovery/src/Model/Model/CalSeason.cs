using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

public class CalSeason
{
	private int _CalSeasonID;

	private string _CalSeasonName;

	private string _CalSeasonCode;

	private DateTime _StartSeason;

	private DateTime _EndSeason;

	private int _SortOrder;

	private string _Comments;

	private bool _IsReadOnly;

	private ActivityLog _ActivityLog;

	private int _EnteredBy;

	private DateTime _EnteredDate;

	private int _EditedBy;

	private DateTime _EditedDate;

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

	public DateTime EndSeason
	{
		get
		{
			return _EndSeason;
		}
		set
		{
			_EndSeason = value;
		}
	}

	public DateTime StartSeason
	{
		get
		{
			return _StartSeason;
		}
		set
		{
			_StartSeason = value;
		}
	}

	public string CalSeasonCode
	{
		get
		{
			return _CalSeasonCode;
		}
		set
		{
			_CalSeasonCode = value;
		}
	}

	public string CalSeasonName
	{
		get
		{
			return _CalSeasonName;
		}
		set
		{
			_CalSeasonName = value;
		}
	}

	public string CalSeasonID
	{
		get
		{
			return Conversions.ToString(_CalSeasonID);
		}
		set
		{
			_CalSeasonID = Conversions.ToInteger(value);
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

	public CalSeason()
	{
		_ActivityLog = new ActivityLog();
	}
}
