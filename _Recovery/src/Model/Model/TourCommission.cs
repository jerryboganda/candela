using System;
using System.Diagnostics;

namespace Model;

public class TourCommission
{
	private int _ID;

	private string _Code;

	private string _Name;

	private double _Commission;

	private DateTime _EnteredDate;

	private int _EnteredBy;

	private DateTime _EditedDate;

	private int _EditedBy;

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

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	public double Commission
	{
		get
		{
			return _Commission;
		}
		set
		{
			_Commission = value;
		}
	}

	[DebuggerNonUserCode]
	public TourCommission()
	{
	}
}
