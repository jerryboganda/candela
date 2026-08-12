using System;

namespace Model;

public class LogisticPartner
{
	private int _LogisticPartnerID;

	private string _CompanyName;

	private string _Code;

	private string _Phone;

	private string _ContactPerson;

	private string _Mobile;

	private string _EMail;

	private string _Address;

	private ActivityLog _ActivityLog;

	private DateTime? _EndDate;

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

	public string ContactPerson
	{
		get
		{
			return _ContactPerson;
		}
		set
		{
			_ContactPerson = value;
		}
	}

	public string Address
	{
		get
		{
			return _Address;
		}
		set
		{
			_Address = value;
		}
	}

	public string Mobile
	{
		get
		{
			return _Mobile;
		}
		set
		{
			_Mobile = value;
		}
	}

	public string EMail
	{
		get
		{
			return _EMail;
		}
		set
		{
			_EMail = value;
		}
	}

	public string Phone
	{
		get
		{
			return _Phone;
		}
		set
		{
			_Phone = value;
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

	public string CompanyName
	{
		get
		{
			return _CompanyName;
		}
		set
		{
			_CompanyName = value;
		}
	}

	public int LogisticPartnerID
	{
		get
		{
			return _LogisticPartnerID;
		}
		set
		{
			_LogisticPartnerID = value;
		}
	}

	public DateTime? EndDate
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

	public LogisticPartner()
	{
		_ActivityLog = new ActivityLog();
	}
}
