using System;
using System.Diagnostics;

namespace Model;

public class Transport
{
	private int _ID;

	private int _Mode;

	private string _Name;

	private string _VehiceNumber;

	private int _Commission;

	private DateTime _EnteredDate;

	private int _EnteredBy;

	private DateTime _EditedDate;

	private int _EditedBy;

	private ActivityLog _ActivityLog;

	private string _IDNumber;

	public string VehiceNumber
	{
		get
		{
			return _VehiceNumber;
		}
		set
		{
			_VehiceNumber = value;
		}
	}

	public string IDNumber
	{
		get
		{
			return _IDNumber;
		}
		set
		{
			_IDNumber = value;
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

	public int Mode
	{
		get
		{
			return _Mode;
		}
		set
		{
			_Mode = value;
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

	public int Commission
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
	public Transport()
	{
	}
}
