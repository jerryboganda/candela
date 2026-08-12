using System;
using System.Collections.Generic;

namespace Model;

public class UserRights
{
	private int _GroupID;

	private int _UserID;

	private List<Department> _DepartmentID;

	private int _EditedUserID;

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

	public List<Department> DepartmentID
	{
		get
		{
			return _DepartmentID;
		}
		set
		{
			_DepartmentID = value;
		}
	}

	public int EditedUserID
	{
		get
		{
			return _EditedUserID;
		}
		set
		{
			_EditedUserID = value;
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

	public UserRights()
	{
		_ActivityLog = new ActivityLog();
	}
}
