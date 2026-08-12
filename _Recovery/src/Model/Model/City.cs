using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Model;

[Serializable]
public class City
{
	private int _CityID;

	private string _CityName;

	private string _CityCode;

	private int _CityPerference;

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

	public string CityName
	{
		get
		{
			return _CityName;
		}
		set
		{
			_CityName = value;
		}
	}

	public string CityCode
	{
		get
		{
			return _CityCode;
		}
		set
		{
			_CityCode = value;
		}
	}

	public int CityPerference
	{
		get
		{
			return _CityPerference;
		}
		set
		{
			_CityPerference = value;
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

	public City()
	{
		_CityName = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(string.Empty, string.Empty, TextCompare: false) == 0);
		_CityCode = string.Empty;
		_Comments = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
