using System;

namespace Model;

[Serializable]
public class EmployeeType
{
	private int _EmployeeTypeID;

	private string _EmployeeTypeName;

	private string _EmployeeTypeCode;

	private int _SortOrder;

	private string _Comments;

	private bool _Isreadonly;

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

	public int EmployeeTypeID
	{
		get
		{
			return _EmployeeTypeID;
		}
		set
		{
			_EmployeeTypeID = value;
		}
	}

	public string EmployeeTypeName
	{
		get
		{
			return _EmployeeTypeName;
		}
		set
		{
			_EmployeeTypeName = value;
		}
	}

	public string EmployeeTypeCode
	{
		get
		{
			return _EmployeeTypeCode;
		}
		set
		{
			_EmployeeTypeCode = value;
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

	public bool Isreadonly
	{
		get
		{
			return _Isreadonly;
		}
		set
		{
			_Isreadonly = value;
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

	public EmployeeType()
	{
		_ActivityLog = new ActivityLog();
	}
}
