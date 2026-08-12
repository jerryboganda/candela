using System;
using System.Diagnostics;

namespace Model;

public class EmployeeAttendence
{
	private int _ID;

	private Shop _Shop;

	private ShopEmployee _Employee;

	private DateTime _AttendenceDate;

	private DateTime? _TimeIn;

	private DateTime? _TimeOut;

	private string _Status;

	private string _Comments;

	private ActivityLog _ActivityLog;

	private string _Type;

	public string Type
	{
		get
		{
			return _Type;
		}
		set
		{
			_Type = value;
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

	public string Status
	{
		get
		{
			return _Status;
		}
		set
		{
			_Status = value;
		}
	}

	public DateTime? TimeOut
	{
		get
		{
			return _TimeOut;
		}
		set
		{
			_TimeOut = value;
		}
	}

	public DateTime? TimeIn
	{
		get
		{
			return _TimeIn;
		}
		set
		{
			_TimeIn = value;
		}
	}

	public DateTime AttendenceDate
	{
		get
		{
			return _AttendenceDate;
		}
		set
		{
			_AttendenceDate = value;
		}
	}

	public ShopEmployee Employee
	{
		get
		{
			return _Employee;
		}
		set
		{
			_Employee = value;
		}
	}

	public Shop Shop
	{
		get
		{
			return _Shop;
		}
		set
		{
			_Shop = value;
		}
	}

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
		}
	}

	[DebuggerNonUserCode]
	public EmployeeAttendence()
	{
	}
}
