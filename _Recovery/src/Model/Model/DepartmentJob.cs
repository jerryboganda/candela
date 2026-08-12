using System;

namespace Model;

public class DepartmentJob
{
	private int _DeptJobId;

	private int _LineItemId;

	private int _DeptId;

	private string _DeptJobName;

	private string _DeptJobCode;

	private double _JobCost;

	private int _SortOrder;

	private string _Comments;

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

	public int DeptJobId
	{
		get
		{
			return _DeptJobId;
		}
		set
		{
			_DeptJobId = value;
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

	public int DeptId
	{
		get
		{
			return _DeptId;
		}
		set
		{
			_DeptId = value;
		}
	}

	public string DeptJobName
	{
		get
		{
			return _DeptJobName;
		}
		set
		{
			_DeptJobName = value;
		}
	}

	public string DeptJobCode
	{
		get
		{
			return _DeptJobCode;
		}
		set
		{
			_DeptJobCode = value;
		}
	}

	public double JobCost
	{
		get
		{
			return _JobCost;
		}
		set
		{
			_JobCost = value;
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

	public DepartmentJob()
	{
		_ActivityLog = new ActivityLog();
	}
}
