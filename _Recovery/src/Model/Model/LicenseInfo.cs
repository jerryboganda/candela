using System;

namespace Model;

public class LicenseInfo
{
	private int _ID;

	private int _ShopID;

	private int _EmployeeID;

	private string _LicenseNo;

	private DateTime _StartDate;

	private DateTime _EndDate;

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

	public int EmployeeID
	{
		get
		{
			return _EmployeeID;
		}
		set
		{
			_EmployeeID = value;
		}
	}

	public int ShopID
	{
		get
		{
			return _ShopID;
		}
		set
		{
			_ShopID = value;
		}
	}

	public string LicenseNo
	{
		get
		{
			return _LicenseNo;
		}
		set
		{
			_LicenseNo = value;
		}
	}

	public DateTime StartDate
	{
		get
		{
			return _StartDate;
		}
		set
		{
			_StartDate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			return _EndDate;
		}
		set
		{
			_EndDate = value;
		}
	}

	public LicenseInfo()
	{
		_LicenseNo = string.Empty;
		_ActivityLog = new ActivityLog();
	}
}
